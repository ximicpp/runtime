// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

#nullable enable
using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

// The interpreter reports reference slots for the entire frame. Exercise the point
// where a dead copy must disappear, and references that must survive the same call.
public class InterpreterGcLifetime
{
    private const MethodImplOptions Separate = MethodImplOptions.NoInlining;
    private const MethodImplOptions Inline = MethodImplOptions.AggressiveInlining;

    private sealed class Payload
    {
        internal Watch? Observer;
        internal readonly int Tag;

        [MethodImpl(Inline)]
        internal Payload() { }

        [MethodImpl(Separate)]
        internal Payload(int tag) { Tag = tag; }

        ~Payload()
        {
            Watch? observer = Observer;
            if (observer != null)
                Interlocked.Increment(ref observer.Finalized);
        }
    }

    private sealed class Owner
    {
        internal Payload? Value;

        [MethodImpl(Inline)]
        internal Owner() { Value = new Payload(); }

        [MethodImpl(Inline)]
        internal Owner(int tag) { Value = new Payload(tag); }
    }

    // The observer only holds a short weak reference back to the payload.
    private sealed class Watch
    {
        internal readonly WeakReference<Payload> Weak;
        internal int Finalized;
        internal Watch(Payload value) { Weak = new WeakReference<Payload>(value); }

        [MethodImpl(Separate)]
        internal bool Alive() => Weak.TryGetTarget(out _);
    }

    [MethodImpl(Separate)]
    private static Watch Detach(Owner owner)
    {
        Payload value = owner.Value ?? throw new InvalidOperationException("Already detached");
        var watch = new Watch(value);
        value.Observer = watch;
        owner.Value = null;
        return watch;
    }

    [MethodImpl(Separate)]
    private static void Check(Watch watch, bool expectAlive)
    {
        GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true, compacting: true);
        GC.WaitForPendingFinalizers();
        GC.Collect();
        bool alive = watch.Alive();
        int count = Volatile.Read(ref watch.Finalized);
        if (expectAlive && (!alive || count != 0))
        {
            Console.WriteLine("COLLECTED WHILE IN USE");
            throw new InvalidOperationException("Unexpected lifetime");
        }
        if (!expectAlive && alive)
            s_longer++;
    }

    // Observe while the constructor's caller is still suspended.
    [MethodImpl(Separate)]
    private static void DropAndCollect(Owner owner)
    {
        Watch watch = Detach(owner);
        Check(watch, false);
        GC.KeepAlive(owner.Value); // Already null.
    }

    [MethodImpl(Separate)]
    private static void Temporary()
    {
        var owner = new Owner();
        DropAndCollect(owner);
        GC.KeepAlive(owner);
    }

    [MethodImpl(Separate)]
    private static void Local()
    {
        var owner = new Owner(17);
        DropAndCollect(owner);
        GC.KeepAlive(owner);
    }

    // Keep construction out of the remaining cases to isolate field-load aliases.
    [MethodImpl(Separate)]
    private static Owner MakeOwner() => new Owner(17);

    [MethodImpl(Separate)]
    private static Payload Read(Owner owner) => owner.Value!;

    private static int s_touches, s_longer;

    [MethodImpl(Separate)]
    private static void Touch(Payload value)
    {
        if (value.Tag != 17)
            throw new InvalidOperationException("Wrong payload");
        s_touches++;
    }

    [MethodImpl(Separate)]
    private static void Join(bool take)
    {
        Owner owner = MakeOwner();
        Payload alias = Read(owner);
        if (take)
            Touch(alias);
        DropAndCollect(owner);
        if (s_touches != (take ? 1 : 0))
            throw new InvalidOperationException("Wrong edge");
        GC.KeepAlive(owner);
    }

    [MethodImpl(Separate)]
    private static Watch KeepAliveScope()
    {
        Owner owner = MakeOwner();
        Payload live = Read(owner);
        Watch watch = Detach(owner);
        Check(watch, true);
        GC.KeepAlive(live);
        return watch;
    }

    [MethodImpl(Separate)]
    private static Watch Reuse()
    {
        Owner first = MakeOwner();
        Owner second = MakeOwner();
        Payload value = Read(first);
        Touch(value);
        Watch dead = Detach(first);
        value = Read(second);
        Watch live = Detach(second);
        Check(dead, false);
        Check(live, true);
        GC.KeepAlive(value);
        return live;
    }

    private sealed class Signal : Exception { }

    [MethodImpl(Separate)]
    private static void CollectAndThrow(Watch watch)
    {
        Check(watch, true);
        throw new Signal();
    }

    [MethodImpl(Separate)]
    private static Watch CatchScope()
    {
        Owner owner = MakeOwner();
        Payload live = Read(owner);
        Watch watch = Detach(owner);
        try
        {
            CollectAndThrow(watch);
        }
        catch (Signal)
        {
            // The only remaining use is on the exceptional edge.
            Touch(live);
            return watch;
        }
        throw new InvalidOperationException("Expected the handler");
    }

    [MethodImpl(Separate)]
    private static GCHandle Strong(Owner owner) => GCHandle.Alloc(owner.Value, GCHandleType.Normal);

    [MethodImpl(Separate)]
    private static Watch HandleScope()
    {
        Owner owner = MakeOwner();
        GCHandle handle = Strong(owner);
        try
        {
            Watch watch = Detach(owner);
            Check(watch, true);
            return watch;
        }
        finally
        {
            handle.Free();
        }
    }

    [MethodImpl(Separate)]
    private static Watch DetachAndCollect(Owner owner)
    {
        Watch watch = Detach(owner);
        Check(watch, true);
        return watch;
    }

    [MethodImpl(Separate)]
    private static Watch Consume(Payload value, Watch watch)
    {
        if (value.Tag != 17 || !ReferenceEquals(value.Observer, watch))
            throw new InvalidOperationException("Lost first argument");
        return watch;
    }

    [MethodImpl(Separate)]
    private static Watch ArgumentScope()
    {
        Owner owner = MakeOwner();
        // The result of Read must survive the call evaluating argument two.
        return Consume(Read(owner), DetachAndCollect(owner));
    }

    [MethodImpl(Separate)]
    private static Watch LoopScope(int count)
    {
        Owner owner = MakeOwner();
        Payload live = Read(owner);
        Watch watch = Detach(owner);
        while (true)
        {
            Consume(live, watch);
            if (--count == 0)
                return watch;
            // The next use of live is reached only through the backedge.
            Check(watch, true);
        }
    }

    // Only Watch instances escape the observed frames. Each holds a short weak
    // reference and a per-object finalizer count. No Payload is held in this state.
    private static int s_failures, s_observations, s_consumed, s_splits, s_returned;
    private static int s_caught, s_heads, s_barriers, s_produced;
    private static Watch?[]? s_rounds;

    [MethodImpl(Separate)]
    private static void Probe(Watch watch, bool live, string phase, int sample)
    {
        Console.WriteLine($"PROBE phase={phase} sample={sample}");
        s_observations++;
        try
        {
            Check(watch, live);
        }
        catch (InvalidOperationException ex) when (ex.Message == "Unexpected lifetime")
        {
            // Preserve the failure, but still exercise the return write or the catch
            // path and the next iteration. The process cannot pass after a mismatch.
            s_failures++;
            Console.WriteLine($"MISMATCH phase={phase} sample={sample}");
        }
    }

    [MethodImpl(Separate)]
    private static Payload NewA() => new Payload(17);

    [MethodImpl(Separate)]
    private static Watch Attach(Payload value)
    {
        var watch = new Watch(value);
        value.Observer = watch;
        return watch;
    }

    [MethodImpl(Separate)]
    private static void ConsumeA(Payload value)
    {
        if (value.Tag != 17 || value.Observer == null)
            throw new InvalidOperationException("Wrong first object");
        s_consumed++;
    }

    [MethodImpl(Separate)]
    private static void Split(Watch watch)
    {
        s_splits++;
        GC.KeepAlive(watch);
    }

    [MethodImpl(Separate)]
    private static Payload CheckDeadAndReturn(Watch watch)
    {
        Probe(watch, false, "return", 1);
        return new Payload(23);
    }

    [MethodImpl(Separate)]
    private static void CheckB(Payload value)
    {
        Console.WriteLine($"RETURN tag={value.Tag}");
        if (value.Tag != 23 || value.Observer != null)
            throw new InvalidOperationException("Wrong second object");
        s_returned++;
    }

    [MethodImpl(Separate)]
    private static Payload ProbeAndThrow(Watch watch)
    {
        Probe(watch, true, "throw", 1);
        throw new Signal();
    }

    [MethodImpl(Separate)]
    private static Watch ResultLive()
    {
        Payload a = NewA();
        Watch watch = Attach(a);
        ConsumeA(a);
        try
        {
            a = ProbeAndThrow(watch);
        }
        catch (Signal)
        {
            Touch(a);
            if (!ReferenceEquals(a.Observer, watch))
                throw new InvalidOperationException("Lost assignment input");
            s_caught++;
            Console.WriteLine($"CATCH tag={a.Tag}");
            return watch;
        }
        CheckB(a);
        throw new InvalidOperationException("Missing exception");
    }

    [MethodImpl(Separate)]
    private static void ResultDead()
    {
        Payload a = NewA();
        Watch watch = Attach(a);
        ConsumeA(a);
        Payload b = CheckDeadAndReturn(watch);
        CheckB(b);
        GC.KeepAlive(b);
    }

    [MethodImpl(Separate)]
    private static void ResultGap()
    {
        Payload a = NewA();
        Watch watch = Attach(a);
        ConsumeA(a);
        Split(watch);
        Payload b = CheckDeadAndReturn(watch);
        CheckB(b);
        GC.KeepAlive(b);
    }

    [MethodImpl(Separate)]
    private static int Barrier()
    {
        s_barriers++;
        return 17;
    }

    [MethodImpl(Separate)]
    private static Watch ConsumeDetach(Payload value, int token, Owner owner)
    {
        if (token != 17 || value.Tag != token || !ReferenceEquals(owner.Value, value))
            throw new InvalidOperationException("Lost argument or wrong owner");
        Watch watch = Detach(owner);
        s_rounds![s_produced++] = watch;
        GC.KeepAlive(value);
        return watch;
    }

    [MethodImpl(Separate)]
    private static void Head(Watch? previous, int round, bool live)
    {
        if (round != s_heads++ || round != s_produced)
            throw new InvalidOperationException("Wrong iteration");
        Console.WriteLine($"HEAD iteration={round + 1} sample={round}");
        if (round == 0)
        {
            if (previous != null)
                throw new InvalidOperationException("Unexpected previous object");
            return;
        }
        if (previous == null || !ReferenceEquals(previous, s_rounds![round - 1]))
            throw new InvalidOperationException("Lost observation");
        Probe(previous, live, "head", round);
    }

    // Give the head a second successor before the exit test. Do not add
    // any call between ConsumeDetach and the next Head in the no-gap cases.
    [MethodImpl(Separate)]
    private static void ConfirmHead(int round)
    {
        if (s_heads != round + 1 || s_produced != round)
            throw new InvalidOperationException("Wrong body entry");
    }

    [MethodImpl(Separate)]
    private static void BackLocal(int limit)
    {
        Watch? previous = null;
        for (int round = 0; ; round++)
        {
            Head(previous, round, false);
            if (round != 0)
                ConfirmHead(round);
            if (round == limit)
                return;
            Owner owner = MakeOwner();
            Payload value = Read(owner);
            Touch(value);
            previous = ConsumeDetach(value, Barrier(), owner);
        }
    }

    [MethodImpl(Separate)]
    private static void BackLocalGap(int limit)
    {
        Watch? previous = null;
        for (int round = 0; ; round++)
        {
            Head(previous, round, false);
            if (round != 0)
                ConfirmHead(round);
            if (round == limit)
                return;
            Owner owner = MakeOwner();
            Payload value = Read(owner);
            Touch(value);
            previous = ConsumeDetach(value, Barrier(), owner);
            Split(previous);
        }
    }

    [MethodImpl(Separate)]
    private static void BackTemp(int limit)
    {
        Watch? previous = null;
        for (int round = 0; ; round++)
        {
            Head(previous, round, false);
            if (round != 0)
                ConfirmHead(round);
            if (round == limit)
                return;
            Owner owner = MakeOwner();
            previous = ConsumeDetach(Read(owner), Barrier(), owner);
        }
    }

    [MethodImpl(Separate)]
    private static void BackTempGap(int limit)
    {
        Watch? previous = null;
        for (int round = 0; ; round++)
        {
            Head(previous, round, false);
            if (round != 0)
                ConfirmHead(round);
            if (round == limit)
                return;
            Owner owner = MakeOwner();
            previous = ConsumeDetach(Read(owner), Barrier(), owner);
            Split(previous);
        }
    }

    // A conditional branch back to the start of the loop
    [MethodImpl(Separate)]
    private static void BackCondition(int limit)
    {
        Watch? previous = null;
        int round = 0;
        do
        {
            Head(previous, round, false);
            Owner owner = MakeOwner();
            previous = ConsumeDetach(Read(owner), Barrier(), owner);
        }
        while (++round < limit);
        Head(previous, round, false);
    }

    [MethodImpl(Separate)]
    private static void BackLocalCondition(int limit)
    {
        Watch? previous = null;
        int round = 0;
        do
        {
            Head(previous, round, false);
            Owner owner = MakeOwner();
            Payload value = Read(owner);
            Touch(value);
            previous = ConsumeDetach(value, Barrier(), owner);
        }
        while (++round < limit);
        Head(previous, round, false);
    }

    [MethodImpl(Separate)]
    private static void BackLive(int limit)
    {
        Watch? previous = null;
        Payload? alive = null;
        for (int round = 0; ; round++)
        {
            Head(previous, round, true);
            if (round != 0)
            {
                Touch(alive!);
                if (!ReferenceEquals(alive!.Observer, previous))
                    throw new InvalidOperationException("Lost backedge value");
            }
            if (round == limit)
                return;
            Owner owner = MakeOwner();
            alive = Read(owner);
            previous = ConsumeDetach(alive, Barrier(), owner);
        }
    }

    private static object? s_strong;
    private static GCHandle s_weak;

    [MethodImpl(Separate)]
    private static void MakeWeak()
    {
        s_strong = new object();
        s_weak = GCHandle.Alloc(s_strong, GCHandleType.Weak);
    }

    // The object is alive in round 0. The loop has read it when round 1 starts.
    [MethodImpl(Separate)]
    private static void CollectRound(int round)
    {
        if (round == 1)
            s_strong = null;
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
    }

    // The branch back to the start of the loop reads the object itself, after the last call.
    [MethodImpl(Separate)]
    private static int Poll()
    {
        MakeWeak();
        int round = 0;
        do
        {
            CollectRound(round);
        }
        while (++round < 5 && s_weak.Target != null);
        return round;
    }

    [MethodImpl(Separate)]
    private static bool IsAlive(WeakReference<object> weak) => weak.TryGetTarget(out _);

    // Only the constructor of the weak reference gets the object. The loop itself has no local for it: a call of
    // TryGetTarget that isn't inlined would keep the discarded result alive, because the local needs an address.
    [MethodImpl(Separate)]
    private static int PollFor()
    {
        MakeWeak();
        var weak = new WeakReference<object>(s_strong!);
        int round;
        for (round = 0; round < 5 && IsAlive(weak); round++)
        {
            CollectRound(round);
        }
        return round;
    }

    // Two references of the previous iteration are dead at the start of the loop
    [MethodImpl(Separate)]
    private static int PollTwoLocals()
    {
        MakeWeak();
        int round = 0;
        for (;;)
        {
            CollectRound(round);
            round++;
            object? first = s_weak.Target;
            object? second = s_weak.Target;
            if (first == null || second == null)
                break;
            if (round >= 5)
                break;
            if (first != second)
                round = 100;
        }
        return round;
    }

    [MethodImpl(Separate)]
    private static async Task<int> PollAsync()
    {
        MakeWeak();
        await Task.Yield();
        int round = 0;
        do
        {
            CollectRound(round);
        }
        while (++round < 5 && s_weak.Target != null);
        await Task.Yield();
        return round;
    }

    private sealed class Node
    {
        internal readonly int Value;
        internal readonly Node? Next;
        internal Node(int value, Node? next) { Value = value; Next = next; }
    }

    private static readonly Node s_node = new Node(5, new Node(6, null));

    [MethodImpl(Separate)]
    private static Node MakeNode(int value, Node? next) => new Node(value, next);

    [MethodImpl(Separate)]
    private static int Sum(Node a, Node? b) => a.Value * 3 + (b == null ? 1 : b.Value);

    [MethodImpl(Separate)]
    private static async Task<Node> MakeNodeAsync(int value, Node? next)
    {
        if ((value & 1) == 0)
            await Task.Yield();
        return new Node(value, next);
    }

    private static Node? s_shared;

    [MethodImpl(Separate)]
    private static void ReplaceShared()
    {
        s_shared = MakeNode(5, MakeNode(6, null));
        GC.Collect();
    }

    // `node` has a value before the loop and is dead at the start of a block, but not at its first call
    [MethodImpl(Separate)]
    private static int LiveAtFirstCall(int rounds)
    {
        ReplaceShared();
        Node node = MakeNode(1, null);
        int sum = 0;
        for (int i = 0; i < rounds; i++)
        {
            if (i == 0)
                sum = Sum(node, null);
            node = s_shared!;
            ReplaceShared();
            sum += Sum(node, node.Next);
        }
        return sum;
    }

    private static readonly int[] s_two = { 1, 2 };

    private static readonly Comparison<int> s_collectAndThrow = (a, b) =>
    {
        GC.Collect();
        throw new InvalidOperationException();
    };

    // The call that throws is the last code of the try block. The call behind it starts at its return address and doesn't
    // need `node`, but the handler does. The callee usually has machine code.
    [MethodImpl(Separate)]
    private static int LiveInCatch(int rounds)
    {
        int sum = 0;
        for (int i = 0; i < rounds; i++)
        {
            Node node = MakeNode(i, null);
            try
            {
                Array.Sort(s_two, s_collectAndThrow);
            }
            catch (InvalidOperationException)
            {
                sum += Sum(node, null);
            }
            ReplaceShared();
            node = MakeNode(i + 1, null);
            try
            {
                Array.Sort(s_two, s_collectAndThrow);
            }
            catch (InvalidOperationException)
            {
                sum += Sum(node, null);
            }
            ReplaceShared();
        }
        return sum;
    }

    // Values that live over a suspension in a loop, next to references that die in every round
    [MethodImpl(Separate)]
    private static async Task<int> LiveAsync(int rounds)
    {
        Node first = MakeNode(1, null);
        Node last = first;
        int sum = 0;
        for (int i = 0; i < rounds; i++)
        {
            Node field = s_node; // The slot is used for the first time in the loop, without a call before.
            sum += Sum(first, null);
            sum += field.Value;
            Node dead1 = MakeNode(i, first), dead2 = MakeNode(i + 1, last);
            sum += Sum(dead1, dead2);
            Node next = field.Next!;
            await Task.Yield();
            sum += Sum(first, last);
            sum += next.Value;
            last = await MakeNodeAsync(i, last);
            sum += Sum(last, MakeNode(i, last.Next)) + Sum(last.Next!, first);
            if (i == 1)
            {
                Node cold = last;
                sum += Sum(cold, first);
                await Task.Yield();
                sum += Sum(cold, last);
            }
        }
        return sum + Sum(last, first);
    }

    [MethodImpl(Separate)]
    private static async Task<int> LiveInTryAsync(int rounds)
    {
        Node keep = MakeNode(3, null);
        int sum = 0;
        for (int i = 0; i < rounds; i++)
        {
            Node inTry = s_node;
            try
            {
                sum += Sum(keep, inTry);
                await Task.Yield();
                if ((i & 1) == 1)
                    throw new InvalidOperationException();
                sum += Sum(inTry, keep);
            }
            catch (InvalidOperationException)
            {
                sum += Sum(inTry, keep);
                await Task.Yield();
                sum += Sum(inTry, keep) * 5;
            }
            keep = MakeNode(i, inTry);
        }
        return sum + Sum(keep, keep.Next);
    }

    private static void CheckPoll(int rounds)
    {
        s_weak.Free();
        s_longer += rounds == 2 ? 0 : 1;
    }

    private sealed class Pair
    {
        internal int First, Second;
        internal Pair() { s_pair = new WeakReference<Pair>(this); }
    }

    private static WeakReference<Pair>? s_pair;

    [MethodImpl(Inline)]
    private static int MakePair(int first, int second)
    {
        var pair = new Pair { First = first, Second = second };
        return 1;
    }

    [MethodImpl(Separate)]
    private static int IsPairAlive()
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        return s_pair!.TryGetTarget(out _) ? 1 : 0;
    }

    // The two stores become one instruction when the call is added, so the call starts earlier than the last store ended.
    [MethodImpl(Separate)]
    private static int StoresBeforeCall(int first, int second) => MakePair(first, second) + IsPairAlive();

    [MethodImpl(Separate)]
    private static void RunBoundary(string name)
    {
        const int Count = 2;
        bool loop = name.StartsWith("r2-", StringComparison.Ordinal);
        bool live = name.EndsWith("-live", StringComparison.Ordinal);
        bool split = name.EndsWith("-gap", StringComparison.Ordinal);
        // The strong roots under test must stay in the target frame. Reset only scalar
        // observations and the array of weak observers between independent invocations.
        s_failures = s_observations = s_consumed = s_splits = s_returned = 0;
        s_caught = s_heads = s_barriers = s_produced = s_touches = 0;
        s_rounds = new Watch?[Count];
        Console.WriteLine($"CASE {name}");
        switch (name)
        {
            case "r1-dead": ResultDead(); break;
            case "r1-gap": ResultGap(); break;
            case "r1-live": Probe(ResultLive(), false, "outer", 1); break;
            case "r2-local": BackLocal(Count); break;
            case "r2-local-gap": BackLocalGap(Count); break;
            case "r2-temp": BackTemp(Count); break;
            case "r2-temp-gap": BackTempGap(Count); break;
            case "r2-condition": BackCondition(Count); break;
            case "r2-local-condition": BackLocalCondition(Count); break;
            case "r2-live": BackLive(Count); break;
            default: throw new ArgumentException(name);
        }
        if (loop)
        {
            for (int i = 0; i < Count; i++)
                Probe(s_rounds[i]!, false, "outer", i + 1);
        }

        Console.WriteLine($"COUNTS probes={s_observations} failures={s_failures} consumed={s_consumed} " +
            $"splits={s_splits} returns={s_returned} catches={s_caught} heads={s_heads} " +
            $"barriers={s_barriers} produced={s_produced} touches={s_touches}");
        int rounds = loop ? Count : 0;
        int touches = loop ? (live || name.StartsWith("r2-local", StringComparison.Ordinal) ? Count : 0) :
            (live ? 1 : 0);
        if (s_observations != (loop ? 2 * Count : live ? 2 : 1) || s_consumed != (loop ? 0 : 1) ||
            s_splits != (split ? (loop ? Count : 1) : 0) || s_returned != (!loop && !live ? 1 : 0) ||
            s_caught != (!loop && live ? 1 : 0) || s_heads != (loop ? Count + 1 : 0) ||
            s_barriers != rounds || s_produced != rounds || s_touches != touches)
            throw new InvalidOperationException("Unexpected path counts");
        if (s_failures != 0)
            throw new InvalidOperationException("One or more lifetime checks failed");
    }

    [MethodImpl(Separate)]
    private static void Round()
    {
        Temporary();
        Local();
        s_touches = 0;
        Join(false);
        s_touches = 0;
        Join(true);
        Check(KeepAliveScope(), false);
        Check(Reuse(), false);
        Check(CatchScope(), false);
        Check(HandleScope(), false);
        Check(ArgumentScope(), false);
        Check(LoopScope(2), false);
        foreach (string name in new[] { "r1-dead", "r1-gap", "r1-live", "r2-local", "r2-local-gap", "r2-temp", "r2-temp-gap", "r2-condition", "r2-local-condition", "r2-live" })
            RunBoundary(name);
        s_longer += StoresBeforeCall(1, 2) - 1;
        CheckPoll(Poll());
        CheckPoll(PollFor());
        CheckPoll(PollTwoLocals());
        CheckPoll(PollAsync().GetAwaiter().GetResult());
        Console.WriteLine($"{LiveAtFirstCall(3)} {LiveInCatch(3)} {LiveAsync(4).GetAwaiter().GetResult()} {LiveInTryAsync(4).GetAwaiter().GetResult()}");
    }

    // A reference that is still needed must never be collected. That others live longer is allowed: machine code does it too,
    // and classes that aren't initialized yet when the bytecode is made add blocks at the end of a method, up to which the
    // references in front of them count as needed. The number goes to stderr, nothing compares it.
    public static int Main()
    {
        for (int i = 0; i < 3; i++)
            Round();
        Console.WriteLine("done");
        Console.Error.WriteLine($"{s_longer} references lived longer than necessary");
        return 100;
    }
}
