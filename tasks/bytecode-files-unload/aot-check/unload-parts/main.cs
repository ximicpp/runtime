// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using System.Diagnostics;
using System.Threading;

// The official test Runtime_100437, but it doesn't stop after 10 collections and says how many each of its four parts needed.
// Arguments: milliseconds to wait before the first collection (0). Exit code: 100 = the official test would pass, 101 = it would fail, 1 = an object is never collected.
public class Runtime_100437
{
    private struct Part { public string Name; public int Collections; public bool IsGone; public long Start, Loaded, Loop, Tenth, End; }
    private static readonly Part[] s_parts = new Part[4];
    private static int s_count, s_pause;

    public static int Main(string[] args)
    {
        s_pause = (args.Length > 0) ? int.Parse(args[0]) : 0;
        TestNonCollectibleType();
        TestNonCollectibleTypeInSharedGenericCode();
        TestNonCollectibleArrayTypeInSharedGenericCode();
        TestCollectibleEmptyArray();

        int result = 100;
        string text = "";
        foreach (Part p in s_parts)
        {
            result = !p.IsGone ? 1 : (p.Collections > 10) && (result == 100) ? 101 : result;
            text += $"{p.Name}: {(p.IsGone ? "" : "NOT COLLECTED ")}{p.Collections} collections, call {Us(p.Loaded - p.Start)} us, {(p.Tenth != 0 ? $"10 collections {Us(p.Tenth - p.Loop)} us, " : "")}gone after {Us(p.End - p.Loop)} us | ";
        }
        Console.WriteLine($"{result} {text}");
        if (args.Length > 1)
            foreach (Part p in s_parts)
                Console.WriteLine($"MARK {p.Name} {Us(p.Start)} {Us(p.Loaded)} {Us(p.Loop)} {Us(p.End)}");
        return result;
    }

    private static long Us(long ticks) => (long)(ticks * 1e6 / Stopwatch.Frequency);

    public static void TestNonCollectibleType() => TestCollectibleReadOnlyStatics(nameof(NonCollectibleType));

    public static void TestNonCollectibleTypeInSharedGenericCode() => TestCollectibleReadOnlyStatics(nameof(NonCollectibleTypeInSharedGenericCode));

    public static void TestNonCollectibleArrayTypeInSharedGenericCode() => TestCollectibleReadOnlyStatics(nameof(NonCollectibleArrayTypeInSharedGenericCode));

    public static void TestCollectibleEmptyArray() => TestCollectibleReadOnlyStatics(nameof(CollectibleEmptyArray));

    private static void TestCollectibleReadOnlyStatics(string methodName)
    {
        string assemblyPath = typeof(Runtime_100437).Assembly.Location;

        // Skip this test for single file
        if (string.IsNullOrEmpty(assemblyPath))
            return;

        long t0 = Stopwatch.GetTimestamp();
        WeakReference wr = CreateReadOnlyStaticWeakReference();
        long t1 = Stopwatch.GetTimestamp();
        if (s_pause != 0)
            Thread.Sleep(s_pause);
        long t2 = Stopwatch.GetTimestamp(), t10 = 0;
        int n = 0;

        for (int i = 0; i < 10; i++)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            n++;

            if (!IsTargetAlive(wr))
                goto Done;
        }

        // The official test fails here. Go on until the object is gone, 20 seconds at most.
        t10 = Stopwatch.GetTimestamp();
        while (IsTargetAlive(wr) && (Stopwatch.GetElapsedTime(t2).TotalSeconds < 20))
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            n++;
        }

    Done:
        long t3 = Stopwatch.GetTimestamp();
        s_parts[s_count++] = new Part { Name = methodName, Collections = n, IsGone = !IsTargetAlive(wr), Start = t0, Loaded = t1, Loop = t2, Tenth = t10, End = t3 };
        return;

        [MethodImpl(MethodImplOptions.NoInlining)]
        WeakReference CreateReadOnlyStaticWeakReference()
        {
            AssemblyLoadContext alc = new CollectibleAssemblyLoadContext();
            Assembly a = alc.LoadFromAssemblyPath(assemblyPath);
            return (WeakReference)a.GetType(nameof(Runtime_100437)).GetMethod(methodName).Invoke(null, new object[] { typeof(Runtime_100437).Assembly });
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        bool IsTargetAlive(WeakReference wr)
        {
            return wr.Target != null;
        }
    }

    public static WeakReference NonCollectibleType(Assembly assemblyInDefaultContext)
    {
        return new WeakReference(Holder.Singleton, trackResurrection: true);
    }

    public static WeakReference NonCollectibleTypeInSharedGenericCode(Assembly assemblyInDefaultContext)
    {
        // Create instance of a non-collectible generic type definition over a collectible type
        var type = assemblyInDefaultContext.GetType("Runtime_100437+GenericHolder`1", throwOnError: true).MakeGenericType(typeof(Runtime_100437));
        var field = type.GetField("Singleton", BindingFlags.Static | BindingFlags.Public);
        return new WeakReference(field.GetValue(null), trackResurrection: true);
    }

    public static WeakReference NonCollectibleArrayTypeInSharedGenericCode(Assembly assemblyInDefaultContext)
    {
        // Create instance of a non-collectible generic type definition over a collectible type
        var type = assemblyInDefaultContext.GetType("Runtime_100437+GenericArrayHolder`1", throwOnError: true).MakeGenericType(typeof(Runtime_100437));
        var field = type.GetField("Singleton", BindingFlags.Static | BindingFlags.Public);
        return new WeakReference(field.GetValue(null), trackResurrection: true);
    }

    public static WeakReference CollectibleEmptyArray(Assembly assemblyInDefaultContext)
    {
        return new WeakReference(Array.Empty<Runtime_100437>(), trackResurrection: true);
    }

    private class CollectibleAssemblyLoadContext : AssemblyLoadContext
    {
        public CollectibleAssemblyLoadContext()
            : base(isCollectible: true)
        {
        }
    }

    private class Holder
    {
        public static readonly object Singleton = new object();
    }

    private class GenericHolder<T>
    {
        public static readonly object Singleton = new object();
    }

    private class GenericArrayHolder<T>
    {
        public static readonly int[] Singleton = new int[0];
    }
}
