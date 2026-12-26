// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

#include "common.h"

#if defined(FEATURE_INTERPRETER) && !defined(DACCESS_COMPILE)

#include "interpexec.h"
#include "interplookahead.h"
#include "opinfo.h"

int InterpreterLookahead::s_maxWorkers = 0;
thread_local bool InterpreterLookahead::t_isWorker = false;
thread_local unsigned InterpreterLookahead::t_recursionDepth = 0;

// A background thread exits when it has had nothing to do for this long
static const DWORD WorkerTimeoutMs = 4000;

namespace
{
    const int MaxCost = 30;
    // From the share of callees that were called later in a run of the C# compiler: 97 % if the method always calls them, about 70 %
    // if the call is in a loop or after an early return, about 50 % if it is conditional
    const int CostAlways = 1;
    const int CostAfterReturn = 6;
    const int CostConditional = 14;
    // Added for a virtual method of a type that the method creates an object of: something else calls it, if at all
    const int CostVirtual = 13;
    // A smaller improvement of the cost of a compiled method is not passed on to its callees
    const int MinImprovement = 4;
    // A generic method can call itself with a new type each time, for example F<T> calls F<Box<T>>. The application stops at some
    // depth, but the background threads would go on.
    const int MaxGenericNesting = 4;

    // A method that was not called yet
    struct LookaheadMethod
    {
        MethodDesc* pMD;
        LookaheadMethod* pPrevious;    // in the queue
        LookaheadMethod* pNext;
        InterpreterLookahead::CalleeList::Callee* pCallees; // if the method is compiled
        int calleeCount;
        int cost;             // the smallest known sum of the costs of the calls from a method that the application has called
        enum : uint8_t
        {
            Queued,
            Compiling,
            Compiled, // or compiling it failed, or it doesn't have to be compiled
        } state;
        bool isCalled;        // while a background thread compiled it
    };

    CrstStatic s_lock;
    CLREventStatic s_workAvailableEvent;
    MapSHashWithRemove<MethodDesc*, LookaheadMethod*>* s_pMethods = NULL;
    LookaheadMethod s_queues[MaxCost + 1]; // heads of circular lists, one for each cost
    int s_queued = 0;
    int s_maxCost = 0;
    int s_workers = 0;
    int s_idleWorkers = 0;

    // For DOTNET_InterpLookaheadLog
    LONG s_compiled = 0, s_skipped = 0, s_aborted = 0, s_used = 0, s_overtaken = 0;

    void Unlink(LookaheadMethod* pMethod)
    {
        LIMITED_METHOD_CONTRACT;
        pMethod->pPrevious->pNext = pMethod->pNext;
        pMethod->pNext->pPrevious = pMethod->pPrevious;
        s_queued--;
    }

    void Enqueue(LookaheadMethod* pMethod)
    {
        LIMITED_METHOD_CONTRACT;
        LookaheadMethod* pHead = &s_queues[pMethod->cost];
        pMethod->pPrevious = pHead->pPrevious;
        pMethod->pNext = pHead;
        pMethod->pPrevious->pNext = pMethod;
        pHead->pPrevious = pMethod;
        s_queued++;
    }

    void Delete(LookaheadMethod* pMethod)
    {
        LIMITED_METHOD_CONTRACT;
        s_pMethods->Remove(pMethod->pMD);
        delete[] pMethod->pCallees;
        delete pMethod;
    }

    // The method can be reached with this cost from one that the application has called
    void SetCost(MethodDesc* pMD, int cost)
    {
        STANDARD_VM_CONTRACT;

        if (cost > s_maxCost)
        {
            return;
        }

        LookaheadMethod* pMethod;
        if (!s_pMethods->Lookup(pMD, &pMethod))
        {
            if (pMD->GetNativeCode() != (PCODE)NULL)
            {
                return; // called already
            }
            NewHolder<LookaheadMethod> newMethod{ new LookaheadMethod() };
            newMethod->pMD = pMD;
            newMethod->pCallees = NULL;
            newMethod->calleeCount = 0;
            newMethod->cost = cost;
            newMethod->state = LookaheadMethod::Queued;
            newMethod->isCalled = false;
            s_pMethods->Add(pMD, newMethod);
            Enqueue(newMethod.Extract());
            return;
        }

        if (cost >= pMethod->cost)
        {
            return;
        }
        if (pMethod->state == LookaheadMethod::Queued)
        {
            Unlink(pMethod);
            pMethod->cost = cost;
            Enqueue(pMethod);
            return;
        }
        if (cost + MinImprovement > pMethod->cost)
        {
            return;
        }
        pMethod->cost = cost;
        for (int i = 0; i < pMethod->calleeCount; i++)
        {
            SetCost(pMethod->pCallees[i].pMD, cost + pMethod->pCallees[i].cost);
        }
    }

    // Takes the last callee of the method that was compiled last. The application starts with the first one.
    LookaheadMethod* TakeMethod()
    {
        LIMITED_METHOD_CONTRACT;
        for (int i = 1; i <= s_maxCost; i++)
        {
            LookaheadMethod* pMethod = s_queues[i].pPrevious;
            if (pMethod != &s_queues[i])
            {
                Unlink(pMethod);
                pMethod->state = LookaheadMethod::Compiling;
                return pMethod;
            }
        }
        return NULL;
    }

    bool ShouldCompile(MethodDesc* pMD)
    {
        STANDARD_VM_CONTRACT;

        _ASSERTE(!pMD->GetLoaderAllocator()->IsCollectible());
        if ((pMD->GetNativeCode() != (PCODE)NULL) ||
            // The runtime generates its IL, which can call managed code, for example for UnsafeAccessorType
            !pMD->HasILHeader())
        {
            return false;
        }

        Module* pModule = pMD->GetModule();
#ifdef FEATURE_METADATA_UPDATER
        if (pModule->IsEditAndContinueEnabled())
        {
            return false;
        }
#endif
#ifdef FEATURE_READYTORUN
        if (pModule->IsReadyToRun())
        {
            PrepareCodeConfig config(NativeCodeVersion(pMD), TRUE, TRUE);
            if (pModule->GetReadyToRunInfo()->GetEntryPoint(pMD, &config, FALSE) != (PCODE)NULL)
            {
                return false;
            }
        }
#endif
        return true;
    }

    bool IsNestedDeeper(Instantiation inst, int depth)
    {
        STANDARD_VM_CONTRACT;

        for (DWORD i = 0; i < inst.GetNumArgs(); i++)
        {
            if (inst[i].HasInstantiation() && ((depth == 0) || IsNestedDeeper(inst[i].GetInstantiation(), depth - 1)))
            {
                return true;
            }
        }
        return false;
    }
}

void InterpreterLookahead::CalleeList::Append(MethodDesc* pMD, mdToken token, bool isVirtual)
{
    STANDARD_VM_CONTRACT;

    if (pMD->GetLoaderAllocator()->IsCollectible() || // it could be unloaded while it is in the queue
        IsNestedDeeper(pMD->GetClassInstantiation(), MaxGenericNesting) ||
        IsNestedDeeper(pMD->GetMethodInstantiation(), MaxGenericNesting))
    {
        return;
    }

    if (m_count == m_capacity)
    {
        Callee* pCallees = new Callee[m_capacity * 2];
        memcpy(pCallees, m_pCallees, m_count * sizeof(Callee));
        if (m_pCallees != m_inlineCallees)
        {
            delete[] m_pCallees;
        }
        m_pCallees = pCallees;
        m_capacity *= 2;
    }
    m_pCallees[m_count++] = { pMD, token, 0, isVirtual };
}

void InterpreterLookahead::CalleeList::Add(MethodDesc* pMD, mdToken token)
{
    STANDARD_VM_CONTRACT;

    if (pMD->IsWrapperStub())
    {
        pMD = pMD->GetWrappedMethodDesc();
    }
    if (!pMD->IsIL() || pMD->IsNoMetadata())
    {
        return;
    }
    if (pMD->IsStatic() || pMD->IsCtor())
    {
        AddClassConstructor(pMD->GetMethodTable(), token);
    }
    if (pMD->IsCtor())
    {
        AddVirtualMethods(pMD->GetMethodTable(), token);
    }
    if ((pMD->GetNativeCode() == (PCODE)NULL) && !pMD->IsAbstract() && !pMD->ContainsGenericVariables())
    {
        Append(pMD, token);
    }
}

// The virtual methods of a type are probably called some time after an object was created. The constructor of an abstract type
// is called for an object of a derived type, which inherits the methods that the abstract type implements.
void InterpreterLookahead::CalleeList::AddVirtualMethods(MethodTable* pMT, mdToken token)
{
    STANDARD_VM_CONTRACT;

    if (pMT->IsValueType() || pMT->ContainsGenericVariables() || IsException(pMT) || (CostAlways + CostVirtual > s_maxCost))
    {
        return;
    }
    MethodTable::IntroducedMethodIterator it(pMT->GetCanonicalMethodTable());
    for (; it.IsValid(); it.Next())
    {
        MethodDesc* pMD = it.GetMethodDesc();
        if (pMD->IsVirtual() && pMD->IsIL() && !pMD->IsAbstract() && !pMD->HasMethodInstantiation() && (pMD->GetNativeCode() == (PCODE)NULL))
        {
            Append(pMD, token, true);
        }
    }
}

void InterpreterLookahead::CalleeList::AddClassConstructor(MethodTable* pMT, mdToken token)
{
    STANDARD_VM_CONTRACT;

    if (pMT->HasClassConstructor() && !pMT->IsClassInited() && !pMT->ContainsGenericVariables())
    {
        MethodTable* pCanonicalMT = pMT->GetCanonicalMethodTable();
        MethodDesc* pMD = pCanonicalMT->GetMethodDescForSlot(pCanonicalMT->GetClassConstructorSlot());
        if (pMD->GetNativeCode() == (PCODE)NULL)
        {
            Append(pMD, token);
        }
    }
}

// Decodes an instruction and moves pNext behind it. The compiler has accepted the method, but it doesn't check code that is never
// reached, and OpInfo::fetch expects that the code is valid.
static bool TryFetch(const BYTE*& pNext, const BYTE* pEnd, OpInfo* pOp, OpArgsVal* pArgs)
{
    STANDARD_VM_CONTRACT;

    const BYTE PrefixTwoBytes = 0xFE;
    size_t available = pEnd - pNext;
    size_t size = (*pNext == PrefixTwoBytes) ? 2 : 1;
    if (available < size)
    {
        return false;
    }
    int opcode = (size == 2) ? 256 + pNext[1] : pNext[0];
    if ((opcode > CEE_READONLY) || ((size == 1) && (opcode >= CEE_PREFIX7)))
    {
        return false;
    }

    OPCODE_FORMAT format = OpInfo((OPCODE)opcode).getFormat();
    switch (format)
    {
        case InlineNone:
            break;
        case ShortInlineVar:
        case ShortInlineI:
        case ShortInlineBrTarget:
            size += 1;
            break;
        case InlineVar:
            size += 2;
            break;
        case InlineI8:
        case InlineR:
            size += 8;
            break;
        default:
            size += 4;
            break;
    }
    if ((available < size) || ((format == InlineSwitch) && ((available - size) / 4 < GET_UNALIGNED_VAL32(pNext + size - 4))))
    {
        return false;
    }
    pNext = pOp->fetch(pNext, pArgs);
    return true;
}

// The cost of a callee is low if it is probably called and soon compiled. It is added up along the chain of calls that starts
// at a method that the application has called.
void InterpreterLookahead::CalleeList::ComputeCosts(CEEInfo* pJitInfo, const CORINFO_METHOD_INFO* pMethodInfo)
{
    STANDARD_VM_CONTRACT;

    if (m_count == 0)
    {
        return;
    }

    MapSHash<mdToken, int> costs; // of the tokens
    for (int i = 0; i < m_count; i++)
    {
        costs.AddOrReplace(KeyValuePair<mdToken, int>(m_pCallees[i].token, INT_MAX));
    }

    const BYTE* const pStart = pMethodInfo->ILCode;
    const BYTE* const pEnd = pStart + pMethodInfo->ILCodeSize;

    // A loop is often entered with a jump over its body to the condition
    struct { int source, target; } backwardBranches[16];
    int backwardBranchCount = 0;
    for (const BYTE* pNext = pStart; pNext < pEnd;)
    {
        int offset = (int)(pNext - pStart);
        OpInfo op;
        OpArgsVal args;
        if (!TryFetch(pNext, pEnd, &op, &args))
        {
            m_count = 0;
            return;
        }
        int displacement = (op.getFormat() == ShortInlineBrTarget) ? (int8_t)args.i : (op.getFormat() == InlineBrTarget) ? args.i : 0;
        if ((displacement < 0) && (backwardBranchCount < (int)ARRAY_SIZE(backwardBranches)))
        {
            backwardBranches[backwardBranchCount++] = { offset, (int)(pNext - pStart) + displacement };
        }
    }

    // All instructions are valid
    int skippedTo = 0; // the code before this offset is skipped if a condition is met
    int loopTo = 0;    // the code before this offset is the body of a loop
    bool isAfterReturn = false;
    const BYTE* pThrowEnd = NULL; // the straight-line code before this address ends with a throw
    const BYTE* pBlockEnd = pStart;
    for (const BYTE* pNext = pStart; pNext < pEnd;)
    {
        int offset = (int)(pNext - pStart);
        OpInfo op;
        OpArgsVal args;
        if (pNext >= pBlockEnd)
        {
            OpFlow flow;
            pBlockEnd = pNext;
            do
            {
                pBlockEnd = op.fetch(pBlockEnd, &args);
                flow = op.getFlow();
            } while ((pBlockEnd < pEnd) && (flow != FLOW_THROW) && (flow != FLOW_BRANCH) && (flow != FLOW_COND_BRANCH) && (flow != FLOW_RETURN));
            pThrowEnd = (flow == FLOW_THROW) ? pBlockEnd : NULL;
        }

        pNext = op.fetch(pNext, &args);
        int next = (int)(pNext - pStart);
        switch (op.getFormat())
        {
            case InlineMethod:
            case InlineField:
            case InlineTok:
            {
                mdToken token = (mdToken)args.i;
                int lowestCost;
                if (!costs.Lookup(token, &lowestCost) || (pNext <= pThrowEnd))
                {
                    break;
                }
                bool isRare = false;
                for (unsigned i = 0; i < pMethodInfo->EHcount && !isRare; i++)
                {
                    CORINFO_EH_CLAUSE clause;
                    pJitInfo->getEHinfo(pMethodInfo->ftn, i, &clause);
                    isRare = ((clause.Flags & (CORINFO_EH_CLAUSE_FINALLY | CORINFO_EH_CLAUSE_FAULT)) == 0) &&
                             ((unsigned)offset >= clause.HandlerOffset) && ((unsigned)offset < clause.HandlerOffset + clause.HandlerLength);
                }
                if (!isRare)
                {
                    int cost = ((offset < skippedTo) || (op.getOpcode() == CEE_LDFTN)) ? CostConditional :
                               ((offset < loopTo) || isAfterReturn) ? CostAfterReturn : CostAlways;
                    costs.AddOrReplace(KeyValuePair<mdToken, int>(token, min(lowestCost, cost)));
                }
                break;
            }
            case ShortInlineBrTarget:
            case InlineBrTarget:
            {
                if ((op.getOpcode() == CEE_LEAVE) || (op.getOpcode() == CEE_LEAVE_S))
                {
                    break;
                }
                int target = next + ((op.getFormat() == ShortInlineBrTarget) ? (int8_t)args.i : args.i);
                bool isLoopEntry = false;
                for (int i = 0; i < backwardBranchCount && op.getFlow() == FLOW_BRANCH; i++)
                {
                    isLoopEntry |= (backwardBranches[i].target == next) && (backwardBranches[i].source >= target);
                }
                int& to = isLoopEntry ? loopTo : skippedTo;
                to = max(to, target);
                break;
            }
            case InlineSwitch:
                for (unsigned i = 0; i < args.switch_.count; i++)
                {
                    skippedTo = max(skippedTo, next + (int)GET_UNALIGNED_VAL32(&args.switch_.targets[i]));
                }
                break;
            default:
                isAfterReturn |= op.getFlow() == FLOW_RETURN;
                break;
        }
    }

    int kept = 0;
    for (int i = 0; i < m_count; i++)
    {
        Callee callee = m_pCallees[i];
        int cost = 0;
        costs.Lookup(callee.token, &cost);
        if (cost == INT_MAX)
        {
            continue;
        }
        if (callee.isVirtual)
        {
            cost += CostVirtual;
        }
        if ((cost != CostAlways) && callee.pMD->HasILHeader())
        {
            COR_ILMETHOD_DECODER decoder(callee.pMD->GetILHeader());
            cost += decoder.GetCodeSize() / 128;
        }
        if (cost <= s_maxCost)
        {
            callee.cost = cost;
            m_pCallees[kept++] = callee;
        }
    }
    m_count = kept;
}

void InterpreterLookahead::StaticInitialize()
{
    STANDARD_VM_CONTRACT;

#ifdef FEATURE_MULTITHREADING
    if (!g_pConfig->EnableInterpreter())
    {
        return;
    }

    int maxWorkers = (int)CLRConfig::GetConfigValue(CLRConfig::EXTERNAL_InterpLookahead);
    s_maxCost = min((int)CLRConfig::GetConfigValue(CLRConfig::EXTERNAL_InterpLookaheadMaxCost), MaxCost);
    if ((maxWorkers == 0) || (s_maxCost == 0))
    {
        return;
    }

    for (LookaheadMethod& head : s_queues)
    {
        head.pPrevious = head.pNext = &head;
    }
    s_lock.Init(CrstLeafLock);
    s_workAvailableEvent.CreateAutoEvent(false);
    s_pMethods = new MapSHashWithRemove<MethodDesc*, LookaheadMethod*>();
    s_maxWorkers = maxWorkers;
#endif // FEATURE_MULTITHREADING
}

InterpreterLookahead::RecursionHolder::RecursionHolder()
{
    STATIC_CONTRACT_THROWS;

    const unsigned MaxDepth = 32;
    const UINT_PTR StackPerLevel = sizeof(void*) * 4 * 1024; // for the exceptions on Windows, a generous estimate

    if (t_isWorker)
    {
        if ((t_recursionDepth >= MaxDepth) ||
            ((UINT_PTR)GetCurrentSP() < GetThread()->GetCachedStackSufficientExecutionLimit() + t_recursionDepth * StackPerLevel))
        {
            ThrowHR(E_ABORT);
        }
        t_recursionDepth++;
    }
}

void InterpreterLookahead::OnCompiled(MethodDesc* pMD, CalleeList& callees, CEEInfo* pJitInfo, const CORINFO_METHOD_INFO* pMethodInfo)
{
    STANDARD_VM_CONTRACT;

    if (!g_fEEStarted || CORProfilerPresent())
    {
        return;
    }
    if (pMD->IsILStub())
    {
        return; // its IL is freed when it was compiled, see CEEInfo::MethodCompileComplete
    }

    EX_TRY
    {
        callees.ComputeCosts(pJitInfo, pMethodInfo);
        QueueCallees(pMD, callees);
    }
    EX_CATCH
    {
        // The method itself was compiled. A callee can be damaged, for example, which matters only if it is called.
    }
    EX_END_CATCH
}

void InterpreterLookahead::QueueCallees(MethodDesc* pMD, const CalleeList& callees)
{
    STANDARD_VM_CONTRACT;

    bool wake;
    bool start = false;
    {
        CrstHolder lock(&s_lock);
        if (t_isWorker)
        {
            LookaheadMethod* pMethod;
            if (!s_pMethods->Lookup(pMD, &pMethod))
            {
                return;
            }
            _ASSERTE((pMethod->state == LookaheadMethod::Compiling) && (pMethod->pCallees == NULL));
            if (callees.m_count != 0)
            {
                pMethod->pCallees = new CalleeList::Callee[callees.m_count];
                memcpy(pMethod->pCallees, callees.m_pCallees, callees.m_count * sizeof(CalleeList::Callee));
                pMethod->calleeCount = callees.m_count;
            }
            for (int i = 0; i < callees.m_count; i++)
            {
                SetCost(callees.m_pCallees[i].pMD, pMethod->cost + callees.m_pCallees[i].cost);
            }
            return; // this thread goes on with the callees
        }

        for (int i = 0; i < callees.m_count; i++)
        {
            SetCost(callees.m_pCallees[i].pMD, callees.m_pCallees[i].cost);
        }
        wake = (s_queued != 0) && (s_idleWorkers != 0);
        if ((s_queued != 0) && (s_workers == 0))
        {
            s_workers++;
            start = true;
        }
    }

    if (start)
    {
        StartWorker();
    }
    else if (wake)
    {
        s_workAvailableEvent.Set();
    }
}

void InterpreterLookahead::OnFirstCall(MethodDesc* pMD)
{
    STANDARD_VM_CONTRACT;

    if (t_isWorker || pMD->IsNoMetadata())
    {
        return;
    }

    bool wake;
    {
        CrstHolder lock(&s_lock);
        LookaheadMethod* pMethod;
        if (!s_pMethods->Lookup(pMD, &pMethod) || pMethod->isCalled)
        {
            return;
        }
        if (pMethod->state == LookaheadMethod::Queued)
        {
            // This thread compiles it, which adds the callees
            Unlink(pMethod);
            Delete(pMethod);
            s_overtaken++;
            return;
        }

        for (int i = 0; i < pMethod->calleeCount; i++)
        {
            SetCost(pMethod->pCallees[i].pMD, pMethod->pCallees[i].cost);
        }
        if (pMethod->state == LookaheadMethod::Compiling)
        {
            pMethod->isCalled = true;
            pMethod->cost = 0;
        }
        else
        {
            Delete(pMethod);
        }
        s_used++;
        wake = (s_queued != 0) && (s_idleWorkers != 0);
    }
    if (wake)
    {
        s_workAvailableEvent.Set();
    }
}

InterpByteCodeStart* InterpreterLookahead::PublishCode(MethodDesc* pMD)
{
    CONTRACTL
    {
        THROWS;
        GC_TRIGGERS;
        MODE_COOPERATIVE;
    }
    CONTRACTL_END;

    if (pMD->IsWrapperStub())
    {
        return NULL; // a stub, the threads compile the method that it calls
    }

    PCODE pCode = pMD->GetNativeCode();
    if ((pCode == (PCODE)NULL) || (GetInterpreterCodeFromEntryPointIfPresent((TADDR)pCode) == (TADDR)pCode))
    {
        return NULL; // it was not compiled, or not by the interpreter
    }
    {
        GCX_PREEMP();
        pMD->SetInterpreterCodeFromEntryPoint(pCode);
    }
    return pMD->GetInterpreterCode();
}

// The caller has counted the thread in s_workers
void InterpreterLookahead::StartWorker()
{
    STANDARD_VM_CONTRACT;

    EX_TRY
    {
        Thread* pThread = SetupUnstartedThread();
#ifdef FEATURE_COMINTEROP
        pThread->SetApartmentOfUnstartedThread(Thread::AS_InMTA);
#endif
        pThread->SetBackground(true);
        if (!pThread->CreateNewThread(0, WorkerStart, pThread, W(".NET Interpreter Lookahead")))
        {
            pThread->DecExternalCount(false);
            ThrowOutOfMemory();
        }
        pThread->StartThread();
    }
    EX_CATCH
    {
        // The next method that is compiled tries again
        CrstHolder lock(&s_lock);
        s_workers--;
    }
    EX_END_CATCH
}

DWORD WINAPI InterpreterLookahead::WorkerStart(LPVOID args)
{
    STANDARD_VM_CONTRACT;

    Thread* pThread = (Thread*)args;
    if (!pThread->HasStarted())
    {
        CrstHolder lock(&s_lock);
        s_workers--;
        return 0;
    }

    t_isWorker = true;
    ManagedThreadBase::KickOff(WorkerMain, nullptr);
    t_isWorker = false;

    GCX_PREEMP_NO_DTOR();
    DestroyThread(pThread);
    return 0;
}

void InterpreterLookahead::WorkerMain(LPVOID)
{
    CONTRACTL
    {
        THROWS;
        GC_TRIGGERS;
        MODE_COOPERATIVE;
    }
    CONTRACTL_END;

    GCX_PREEMP();
    while (true)
    {
        LookaheadMethod* pMethod;
        bool start = false;
        bool wake = false;
        {
            CrstHolder lock(&s_lock);
            pMethod = TakeMethod();
            if (pMethod == NULL)
            {
                s_idleWorkers++;
            }
            else if (s_queued != 0)
            {
                wake = s_idleWorkers != 0;
                if (!wake && (s_workers < s_maxWorkers))
                {
                    s_workers++;
                    start = true;
                }
            }
        }

        if (pMethod == NULL)
        {
            DWORD result = s_workAvailableEvent.Wait(WorkerTimeoutMs, FALSE);
            CrstHolder lock(&s_lock);
            s_idleWorkers--;
            if ((result == WAIT_TIMEOUT) && (s_queued == 0))
            {
                s_workers--;
                return;
            }
            continue;
        }

        if (start)
        {
            StartWorker();
        }
        else if (wake)
        {
            s_workAvailableEvent.Set();
        }

        EX_TRY
        {
            if (ShouldCompile(pMethod->pMD))
            {
                pMethod->pMD->PrepareInitialCode(CallerGCMode::Preemptive);
                InterlockedIncrement(&s_compiled);
            }
            else
            {
                InterlockedIncrement(&s_skipped);
            }
        }
        EX_CATCH
        {
            // The application compiles the method when it calls it, and gets the exception if there still is a reason for it
            InterlockedIncrement(&s_aborted);
        }
        EX_END_CATCH
        _ASSERTE(t_recursionDepth == 0);

        CrstHolder lock(&s_lock);
        pMethod->state = LookaheadMethod::Compiled;
        if (pMethod->isCalled)
        {
            Delete(pMethod);
        }
    }
}

void InterpreterLookahead::Log()
{
    LIMITED_METHOD_CONTRACT;
    if (IsEnabled() && (CLRConfig::GetConfigValue(CLRConfig::EXTERNAL_InterpLookaheadLog) != 0))
    {
        fprintf(stderr, "lookahead: compiled %d used %d skipped %d aborted %d overtaken %d left %d\n", (int)s_compiled, (int)s_used, (int)s_skipped, (int)s_aborted, (int)s_overtaken, (int)s_pMethods->GetCount());
    }
}

#endif // FEATURE_INTERPRETER && !DACCESS_COMPILE
