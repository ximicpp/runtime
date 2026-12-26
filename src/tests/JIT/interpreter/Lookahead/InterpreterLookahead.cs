// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Buffers.Binary;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using System.Runtime;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Loader;
using System.Threading;
using Xunit;

// Background threads compile the callees of a method before it calls them (DOTNET_InterpLookahead). Apart from the
// time that the first call of a method takes, the program must not notice it.
public class InterpreterLookahead
{
    private static long CompiledByOtherThreads => JitInfo.GetCompiledMethodCount(currentThread: false) - JitInfo.GetCompiledMethodCount(currentThread: true);

    // Gives the background threads time to compile what they can
    private static void WaitForOtherThreads(long count = 1)
    {
        long expected = CompiledByOtherThreads + count;
        for (int i = 0; i < 200 && CompiledByOtherThreads < expected; i++)
        {
            Thread.Sleep(10);
        }
        Thread.Sleep(50);
    }

    [MethodImpl(MethodImplOptions.NoInlining)] private static int First0(int x) => Second0(x) + 1;
    [MethodImpl(MethodImplOptions.NoInlining)] private static int First1(int x) => Second1(x) + 1;
    [MethodImpl(MethodImplOptions.NoInlining)] private static int First2(int x) => x != 1 ? 100 : Second2(x) + 1;
    [MethodImpl(MethodImplOptions.NoInlining)] private static int Second0(int x) => x * 2;
    [MethodImpl(MethodImplOptions.NoInlining)] private static int Second1(int x) => x * 3;
    [MethodImpl(MethodImplOptions.NoInlining)] private static int Second2(int x) => x * 5;
    [MethodImpl(MethodImplOptions.NoInlining)] private static int Fourth3(int x) => x * 7;

    // The calls in the loops are likely enough. If they counted as conditional, Fourth3 would not be compiled in advance.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int First3(int x)
    {
        int sum = 1;
        for (int i = 0; i < x; i++)
        {
            sum += Second3(x);
        }
        return sum;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int Second3(int x)
    {
        int sum = 0;
        for (int i = 0; i < x; i++)
        {
            sum += Third3(x);
        }
        return sum;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int Third3(int x)
    {
        int sum = 0;
        for (int i = 0; i < x; i++)
        {
            sum += Fourth3(x);
        }
        return sum;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static long CallMethods(out int result)
    {
        WaitForOtherThreads(count: 10);
        long before = JitInfo.GetCompiledMethodCount(currentThread: true);
        result = First0(1) + First1(1) + First2(1) + First3(1);
        return JitInfo.GetCompiledMethodCount(currentThread: true) - before;
    }

    [Fact]
    public static void CalleesAreCompiledInAdvance()
    {
        long compiled = CallMethods(out int result);
        Assert.Equal(21, result);
        Assert.Equal(0, compiled);
    }

    private abstract class Shape
    {
        public abstract int Area();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual int Corners() => 4;
    }

    private sealed class Square : Shape
    {
        private readonly int _side;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Square(int side) => _side = side;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override int Area() => _side * _side;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static Shape CreateShape(int side) => new Square(side);

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static long CallVirtualMethods(out int result)
    {
        Shape shape = CreateShape(3);
        WaitForOtherThreads();
        long before = JitInfo.GetCompiledMethodCount(currentThread: true);
        result = shape.Area() + shape.Corners();
        return JitInfo.GetCompiledMethodCount(currentThread: true) - before;
    }

    // Nothing calls these methods directly. One is declared by the type of the object, the other one by its abstract base type.
    [Fact]
    public static void VirtualMethodsOfNewObjectsAreCompiledInAdvance()
    {
        long compiled = CallVirtualMethods(out int result);
        Assert.Equal(13, result);
        Assert.Equal(0, compiled);
    }

    private interface INamed<T>
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        string GetName() => typeof(T).Name;

        [MethodImpl(MethodImplOptions.NoInlining)]
        string GetNames<U>() => typeof(T).Name + typeof(U).Name;
    }

    private sealed class Named<T> : INamed<T>
    {
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static string CallDefaultMethods(INamed<string> named) => named.GetName() + named.GetNames<object>();

    // The calls go through stubs that pass the type arguments to the shared code
    [Fact]
    public static void SharedDefaultInterfaceMethodsWork()
    {
        Assert.Equal("StringStringObject", CallDefaultMethods(new Named<string>()));
    }

    // A method that can't be compiled matters only when it is called
    [Fact]
    public static void DamagedMethodsFailWhenTheyAreCalled()
    {
        byte[] image = File.ReadAllBytes(GetPath("InterpreterLookaheadLib.dll"));
        using (var pe = new PEReader(new MemoryStream(image)))
        {
            MetadataReader reader = pe.GetMetadataReader();
            MethodDefinitionHandle damaged = reader.MethodDefinitions.Single(m => reader.GetString(reader.GetMethodDefinition(m).Name) == "Damaged");
            int row = pe.PEHeaders.MetadataStartOffset + reader.GetTableMetadataOffset(TableIndex.MethodDef) +
                reader.GetTableRowSize(TableIndex.MethodDef) * (MetadataTokens.GetRowNumber(damaged) - 1);
            BinaryPrimitives.WriteInt32LittleEndian(image.AsSpan(row), 0x7FFFFFF0); // the RVA is the first column
        }
        var callIf = Assembly.Load(image).GetType("InterpreterLookaheadDamagedLib").GetMethod("CallIf").CreateDelegate<Func<bool, int>>();
        Assert.Equal(42, callIf(false));
        WaitForOtherThreads();
        Assert.Equal(42, callIf(false));
        Assert.Throws<BadImageFormatException>(() => callIf(true));
    }

    private sealed class PluginContext : AssemblyLoadContext
    {
        public bool IsLibAvailable;
        public int LibRequests;
        public int LibRequestThread;

        protected override Assembly Load(AssemblyName name)
        {
            if (name.Name != "InterpreterLookaheadLib")
            {
                return null;
            }
            LibRequests++;
            LibRequestThread = Environment.CurrentManagedThreadId;
            if (!IsLibAvailable)
            {
                throw new InvalidOperationException("The library was requested too early");
            }
            return LoadFromAssemblyPath(GetPath("InterpreterLookaheadLib.dll"));
        }
    }

    private static string GetPath(string file) => Path.Combine(AppContext.BaseDirectory, file);

    // An assembly is loaded when the method that uses it is called, by the thread that calls it
    [Fact]
    public static void AssembliesAreNotLoadedInAdvance()
    {
        var context = new PluginContext();
        Assembly plugin = context.LoadFromAssemblyPath(GetPath("InterpreterLookaheadPlugin.dll"));
        var run = plugin.GetType("InterpreterLookaheadPlugin").GetMethod("Run").CreateDelegate<Func<Action, int>>();
        int result = run(() =>
        {
            WaitForOtherThreads();
            Assert.Equal(0, context.LibRequests);
            context.IsLibAvailable = true;
        });
        Assert.Equal(42, result);
        Assert.Equal(1, context.LibRequests);
        Assert.Equal(Environment.CurrentManagedThreadId, context.LibRequestThread);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int UseLib() => InterpreterLookaheadLib.GetValue(6);

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int UseLibLater()
    {
        WaitForOtherThreads();
        FieldInfo thread = typeof(LibState).GetField("InitializerThread"); // loads the assembly, but doesn't initialize it
        WaitForOtherThreads();
        return UseLib();
    }

    [Fact]
    public static void ModuleInitializersRunOnTheCallingThread()
    {
        Assert.Equal(7, UseLibLater());
        Assert.Equal(Environment.CurrentManagedThreadId, LibState.InitializerThread);
    }

    private static int s_constructorThread;

    private static class InterpreterLookaheadConstructor
    {
        private static readonly int s_value;
        static InterpreterLookaheadConstructor()
        {
            s_constructorThread = Environment.CurrentManagedThreadId;
            s_value = 5;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static int GetValue() => s_value;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int UseClassConstructor()
    {
        WaitForOtherThreads();
        Assert.Equal(0, s_constructorThread);
        return InterpreterLookaheadConstructor.GetValue();
    }

    [Fact]
    public static void ClassConstructorsRunOnTheCallingThread()
    {
        Assert.Equal(5, UseClassConstructor());
        Assert.Equal(Environment.CurrentManagedThreadId, s_constructorThread);
    }

    [StructLayout(LayoutKind.Explicit)]
    private struct InvalidLayout
    {
        [FieldOffset(0)] public object Object;
        [FieldOffset(0)] public int Number;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int UseInvalidLayout(int value)
    {
        InvalidLayout s = default;
        s.Number = value;
        return s.Number;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int CatchLoadExceptions()
    {
        WaitForOtherThreads();
        int count = 0;
        for (int i = 0; i < 3; i++)
        {
            try
            {
                count += UseInvalidLayout(100);
            }
            catch (TypeLoadException)
            {
                count++;
            }
        }
        return count;
    }

    // The first call of a method throws what it would throw without the background threads
    [Fact]
    public static void LoadExceptionsAreThrownByTheCall()
    {
        Assert.Equal(3, CatchLoadExceptions());
    }

    private sealed class Account
    {
        private int _balance = 30;
        private int Add(int amount) => _balance += amount;
    }

    [UnsafeAccessor(UnsafeAccessorKind.Method)] private static extern int Add(Account account, int amount);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "Add")] private static extern int AddByTypeName([UnsafeAccessorType("InterpreterLookahead+Account")] object account, int amount);

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int UseAccessors()
    {
        WaitForOtherThreads();
        var account = new Account();
        return Add(account, 2) + AddByTypeName(account, 3);
    }

    // The runtime generates the IL of these methods and runs managed code to find the type
    [Fact]
    public static void AccessorsWork()
    {
        Assert.Equal(32 + 35, UseAccessors());
    }

    private struct Wrapper<T>
    {
        public T Value;
        public int Depth;
    }

    private static class Loader<T>
    {
        [MethodImpl(MethodImplOptions.NoInlining)] public static int Load0() => Loader<Wrapper<T>>.Load1() + new Wrapper<T> { Depth = 1 }.Depth;
        [MethodImpl(MethodImplOptions.NoInlining)] public static int Load1() => Loader<Wrapper<T>>.Load2() + new Wrapper<T> { Depth = 1 }.Depth;
        [MethodImpl(MethodImplOptions.NoInlining)] public static int Load2() => Loader<Wrapper<T>>.Load3() + new Wrapper<T> { Depth = 1 }.Depth;
        [MethodImpl(MethodImplOptions.NoInlining)] public static int Load3() => Loader<Wrapper<T>>.Load4() + new Wrapper<T> { Depth = 1 }.Depth;
        [MethodImpl(MethodImplOptions.NoInlining)] public static int Load4() => new Wrapper<T> { Depth = 1 }.Depth;
    }

    // Threads of the program and the background threads load the same types at the same time
    [Fact]
    public static void TypesCanBeLoadedByAnyThread()
    {
        var threads = new Thread[4];
        int sum = 0;
        using var start = new Barrier(threads.Length);
        for (int i = 0; i < threads.Length; i++)
        {
            int first = i;
            threads[i] = new Thread(() =>
            {
                start.SignalAndWait();
                for (int j = 0; j < 8; j++)
                {
                    Interlocked.Add(ref sum, ((first + j) % 8) switch
                    {
                        0 => Loader<byte>.Load0(),
                        1 => Loader<short>.Load0(),
                        2 => Loader<int>.Load0(),
                        3 => Loader<long>.Load0(),
                        4 => Loader<float>.Load0(),
                        5 => Loader<double>.Load0(),
                        6 => Loader<Guid>.Load0(),
                        _ => Loader<string>.Load0(),
                    });
                }
            });
            threads[i].Start();
        }
        foreach (Thread thread in threads)
        {
            thread.Join();
        }
        Assert.Equal(threads.Length * 8 * 5, sum);
    }

    private struct BoxA<T> { public T Value; }
    private struct BoxB<T> { public T Value; }
    private struct BoxC<T> { public T Value; }
    private struct BoxD<T> { public T Value; }

    // Keeps the background threads busy with 4 + 16 + 64 + 256 methods
    private static class Tree<T>
    {
        public static void Start()
        {
            if (Environment.TickCount64 != 0)
            {
                throw new InvalidOperationException();
            }
            Tree<BoxA<T>>.Call3(); Tree<BoxB<T>>.Call3(); Tree<BoxC<T>>.Call3(); Tree<BoxD<T>>.Call3();
        }

        private static void Call3() { Tree<BoxA<T>>.Call2(); Tree<BoxB<T>>.Call2(); Tree<BoxC<T>>.Call2(); Tree<BoxD<T>>.Call2(); }
        private static void Call2() { Tree<BoxA<T>>.Call1(); Tree<BoxB<T>>.Call1(); Tree<BoxC<T>>.Call1(); Tree<BoxD<T>>.Call1(); }
        private static void Call1() { Tree<BoxA<T>>.Call0(); Tree<BoxB<T>>.Call0(); Tree<BoxC<T>>.Call0(); Tree<BoxD<T>>.Call0(); }

        private static string Call0()
        {
            var values = new T[2];
            for (int i = 0; i < values.Length; i++)
            {
                values[i] = default;
            }
            return string.Join(",", values);
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference UseCollectibleAssembly(Action start)
    {
        var context = new AssemblyLoadContext(name: null, isCollectible: true);
        Assembly lib = context.LoadFromAssemblyPath(GetPath("InterpreterLookaheadLib.dll"));
        var callIf = lib.GetType("InterpreterLookaheadDamagedLib").GetMethod("CallIf").CreateDelegate<Func<bool, int>>();
        Assert.Throws<InvalidOperationException>(start);
        Assert.Equal(42, callIf(false));
        context.Unload();
        return new WeakReference(context);
    }

    // The assembly is unloaded before the background threads have time for the method that CallIf doesn't call
    [Fact]
    public static void AssembliesCanBeUnloaded()
    {
        // Found with reflection, so that the background threads don't start with these methods earlier
        foreach (Type type in new[] { typeof(byte), typeof(short), typeof(int), typeof(long), typeof(float), typeof(double) })
        {
            WeakReference context = UseCollectibleAssembly(typeof(Tree<>).MakeGenericType(type).GetMethod("Start").CreateDelegate<Action>());
            for (int i = 0; i < 5 || (i < 100 && context.IsAlive); i++) // the memory is freed after the managed object
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
            Assert.False(context.IsAlive);
        }
        WaitForOtherThreads();
    }

    private struct Quad<T>
    {
        public T First, Second, Third, Fourth;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int CallWithQuad<T>(T value, int depth)
    {
        if (depth == 0)
        {
            throw new InvalidOperationException();
        }
        Quad<T> quad = default;
        quad.First = value;
        return CallWithQuad(quad, depth - 1) + 1;
    }

    // The program stops at the second call. After 11 calls, the struct would have a size of 32 MB.
    [Fact]
    public static void GenericRecursionIsNotFollowed()
    {
        Assert.Throws<InvalidOperationException>(() => CallWithQuad("", 1));
        Thread.Sleep(500);
    }

    [InlineArray(1024)]
    private struct Row
    {
        public object Item;
    }

    [InlineArray(4096)]
    private struct Table
    {
        public Row Item;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool UseTable()
    {
        Table table = default;
        return table[1][2] == null;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool UseTableIf(bool condition) => condition && UseTable();

    // The compiler needs stack space in proportion to the size of the struct, here 32 MB
    [Fact]
    public static void LargeStructsAreLeftOut()
    {
        Assert.False(UseTableIf(false));
        WaitForOtherThreads();
    }

    // Loading a type loads its base classes first. If a background thread gives up, the exception is caught and thrown again for each
    // of them, and on Windows, none of these exceptions releases its stack space before the last one is handled.
    [Fact]
    public static void LongInheritanceChainsAreLeftOut()
    {
        var assembly = new PersistedAssemblyBuilder(new AssemblyName("LongInheritanceChain"), typeof(object).Assembly);
        ModuleBuilder module = assembly.DefineDynamicModule("LongInheritanceChain");
        Type type = typeof(object);
        ConstructorInfo constructor = typeof(object).GetConstructor(Type.EmptyTypes);
        for (int i = 0; i < 3000; i++)
        {
            TypeBuilder derived = module.DefineType("C" + i, TypeAttributes.Public, type);
            constructor = derived.DefineDefaultConstructor(MethodAttributes.Public);
            derived.CreateType();
            type = derived;
        }

        TypeBuilder program = module.DefineType("InterpreterLookaheadChain", TypeAttributes.Public);
        MethodBuilder create = program.DefineMethod("Create", MethodAttributes.Public | MethodAttributes.Static, typeof(object), Type.EmptyTypes);
        create.SetImplementationFlags(MethodImplAttributes.NoInlining);
        ILGenerator il = create.GetILGenerator();
        il.Emit(OpCodes.Newobj, constructor);
        il.Emit(OpCodes.Ret);

        MethodBuilder createIf = program.DefineMethod("CreateIf", MethodAttributes.Public | MethodAttributes.Static, typeof(object), new[] { typeof(bool) });
        il = createIf.GetILGenerator();
        Label skip = il.DefineLabel();
        il.Emit(OpCodes.Ldarg_0);
        il.Emit(OpCodes.Brfalse, skip);
        il.Emit(OpCodes.Call, create);
        il.Emit(OpCodes.Ret);
        il.MarkLabel(skip);
        il.Emit(OpCodes.Ldnull);
        il.Emit(OpCodes.Ret);
        program.CreateType();

        var image = new MemoryStream();
        assembly.Save(image);
        var callIf = Assembly.Load(image.ToArray()).GetType("InterpreterLookaheadChain").GetMethod("CreateIf").CreateDelegate<Func<bool, object>>();
        Assert.Null(callIf(false));
        Thread.Sleep(500);
    }
}
