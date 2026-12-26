// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

#ifndef _INTERPLOOKAHEAD_H_
#define _INTERPLOOKAHEAD_H_

#if defined(FEATURE_INTERPRETER) && !defined(DACCESS_COMPILE)

struct InterpByteCodeStart;
class CEEInfo;

// Compiles interpreted methods on background threads before the application calls them for the first time.
//
// When a method is compiled because the application calls it, the methods that it calls and the virtual methods of the
// objects that it creates are queued. The background threads compile them, and then the callees of those. Each step adds
// a cost that is higher the less likely the call is, and methods that cost more than DOTNET_InterpLookaheadMaxCost are
// left out. The effect on a method is that of RuntimeHelpers.PrepareMethod.
// Methods in collectible assemblies and methods with IL that the runtime generates are not compiled ahead.
//
// The application must not notice the background threads. They run no managed code, load no assemblies, and don't wait
// for a type that another thread loads. If a method needs one of these, its compilation ends with E_ABORT and the
// application compiles the method when it calls it. The same happens if a method uses a very large struct or a very long chain
// of base classes, because the stack of these threads can be smaller than that of the main thread. If a type can't be loaded
// on a background thread, the threads that wait for it load it again, see PendingTypeLoadTable::Entry::SetException.
class InterpreterLookahead
{
public:
    // The methods that a method calls, collected while it is compiled
    class CalleeList
    {
    public:
        CalleeList() : m_count(0), m_capacity(InlineCapacity), m_pCallees(m_inlineCallees) { LIMITED_METHOD_CONTRACT; }
        ~CalleeList() { LIMITED_METHOD_CONTRACT; if (m_pCallees != m_inlineCallees) delete[] m_pCallees; }
        void Add(MethodDesc* pMD, mdToken token);
        void AddClassConstructor(MethodTable* pMT, mdToken token);

        struct Callee
        {
            MethodDesc* pMD;
            mdToken token; // in the IL
            int cost;
            bool isVirtual; // not called, but a virtual method of an object that is created
        };

    private:
        friend class InterpreterLookahead;
        static const int InlineCapacity = 32;
        void Append(MethodDesc* pMD, mdToken token, bool isVirtual = false);
        // Estimates from the places of the calls in the IL how likely the callees are called, and removes the unlikely ones
        void ComputeCosts(CEEInfo* pJitInfo, const CORINFO_METHOD_INFO* pMethodInfo);
        void AddVirtualMethods(MethodTable* pMT, mdToken token);

        int m_count;
        int m_capacity;
        Callee* m_pCallees;
        Callee m_inlineCallees[InlineCapacity];
    };

    static void StaticInitialize();

    static bool IsEnabled()
    {
        LIMITED_METHOD_CONTRACT;
        return s_maxWorkers != 0;
    }

    // Whether the current thread is one of the background threads
    static bool IsWorker()
    {
        LIMITED_METHOD_CONTRACT;
        return t_isWorker;
    }

    // The compiler needs stack space in proportion to the size of the structs that a method uses
    static const unsigned MaxStructSize = 16 * 1024;

    // Called where a background thread would have to run managed code, load an assembly or wait for another thread,
    // and for all exceptions that the compiler or its caller would see
    static void AbortIfWorker()
    {
        STATIC_CONTRACT_THROWS;
        if (t_isWorker)
        {
            ThrowHR(E_ABORT);
        }
    }

    // Limits a recursion whose depth depends on the application. The exception that ends it is caught and thrown again on
    // each level. On Windows, the stack that a throw needs is released only at the end of the catch block, so all levels add up.
    class RecursionHolder
    {
    public:
        RecursionHolder();
        ~RecursionHolder()
        {
            LIMITED_METHOD_CONTRACT;
            if (t_isWorker)
            {
                t_recursionDepth--;
            }
        }
    };

    // The method was compiled for its first call, or by a background thread
    static void OnCompiled(MethodDesc* pMD, CalleeList& callees, CEEInfo* pJitInfo, const CORINFO_METHOD_INFO* pMethodInfo);

    // The application calls the method for the first time
    static void OnFirstCall(MethodDesc* pMD);

    // Returns the bytecode of a method that a background thread has compiled, or NULL
    static InterpByteCodeStart* PublishCode(MethodDesc* pMD);

    static void Log();

private:
    static void QueueCallees(MethodDesc* pMD, const CalleeList& callees);
    static void StartWorker();
    static DWORD WINAPI WorkerStart(LPVOID args);
    static void WorkerMain(LPVOID args);

    static int s_maxWorkers;
    static thread_local bool t_isWorker;
    static thread_local unsigned t_recursionDepth;
};

#endif // FEATURE_INTERPRETER && !DACCESS_COMPILE

#endif // _INTERPLOOKAHEAD_H_
