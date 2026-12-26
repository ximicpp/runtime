// Lt <case>: things that could go wrong if the runtime is built with LTO
using System; using System.Collections.Generic; using System.Diagnostics; using System.IO; using System.Linq; using System.Reflection; using System.Reflection.Emit; using System.Runtime; using System.Runtime.CompilerServices; using System.Runtime.InteropServices; using System.Threading; using System.Threading.Tasks;
static class As { public static Task Run() => Task.WhenAll(Enumerable.Range(0, 50).Select(async i => { for (int k = 0; k < 20; k++) { await Task.Yield(); try { await Task.Run(() => Lt.Nre(i % 9)); } catch (NullReferenceException) { } } })); }
unsafe class Lt
{
    class Box { public int V; public Box Next; } static Box Null; static int Zero; static volatile bool stop; static long sink;
    class Fin { ~Fin() { throw new InvalidOperationException("finalizer"); } }
    [DllImport("libSystem.dylib")] static extern void qsort(void* p, nint n, nint size, delegate* unmanaged<void*, void*, int> f);
    [DllImport("libSystem.dylib")] static extern void* memcpy(void* a, void* b, nint n);
    [DllImport("libSystem.dylib")] static extern int raise(int s);
    [DllImport("libSystem.dylib")] static extern void abort();
    [DllImport("libSystem.dylib")] static extern int usleep(uint us);
    static int mode;
    [UnmanagedCallersOnly] static int Cmp(void* a, void* b)
    {
        if (mode == 1) { try { return Null.V; } catch (NullReferenceException) { } }
        if (mode == 2) GC.Collect(0);
        if (mode == 3) return Null.V;
        if (mode == 4) throw new Exception("through native code");
        if (mode == 5) { if (++depth < 40) qsort(Tmp + depth * 2, 2, 4, &Cmp); else if (depth == 40) Trace(); return 1; }
        return *(int*)a - *(int*)b;
    }
    static int depth; static int* Tmp = (int*)NativeMemory.AllocZeroed(1024);
    static int Trace() { int n = new StackTrace().FrameCount; if (n < 41) throw new Exception("short stack " + n); return 0; }
    static void Sort(int m) { mode = m; int* p = stackalloc int[64]; for (int i = 0; i < 64; i++) p[i] = (i * 37) % 64; qsort(p, 64, 4, &Cmp); }
    [MethodImpl(MethodImplOptions.NoInlining)] internal static int Nre(int n) => n == 0 ? Null.V : Nre(n - 1) + 1;
    [MethodImpl(MethodImplOptions.NoInlining)] static int Div(int n) => n == 0 ? 1 / Zero : Div(n - 1) + 1;
    [MethodImpl(MethodImplOptions.NoInlining)] static int Thr(int n) => n == 0 ? throw new InvalidOperationException() : Thr(n - 1) + 1;
    [MethodImpl(MethodImplOptions.NoInlining)] static int Nest(int n)
    {   // exceptions while another one is handled, in every kind of handler
        if (n == 0) return 0;
        int r = 0;
        try { try { if (n % 3 == 0) Nre(n % 5); else if (n % 3 == 1) Div(n % 5); else Thr(n % 5); } finally { try { Nre(1); } catch (NullReferenceException) { r++; } r += Nest(n - 1); } }
        catch (Exception e) when (F(n)) { r++; try { throw new Exception("x", e); } catch (Exception f) when (f.InnerException == e) { try { throw; } catch (Exception g) { if (g != f) throw new Exception("other"); } } }
        return r;
    }
    static bool F(int n) { try { return Nre(n % 4) == 77; } catch (NullReferenceException) { return true; } }
    static void Par(int n, Action<int> a) { Exception x = null; var t = Enumerable.Range(0, n).Select(i => { var h = new Thread(() => { try { a(i); } catch (Exception e) { x = e; } }); h.Start(); return h; }).ToArray(); foreach (var h in t) h.Join(); if (x != null) throw new Exception("thread", x); }
    static long Spin(int i) { long s = i; while (!stop) { s = s * 31 + 7; } return s; }                         // no call and no allocation: needs an activation signal
    [MethodImpl(MethodImplOptions.NoInlining)] static long Leaf(long s) => s ^ (s >> 3);
    static long Calls(int i) { long s = i; while (!stop) s += Leaf(s); return s; }                              // return address hijacking
    static Box Alloc(int i) { Box b = null; int n = 0; do { b = new Box { V = n, Next = (n++ & 1023) == 0 ? null : b }; } while (!stop); int k = b.V; for (; b.Next != null; b = b.Next) if (b.Next.V != --k) throw new Exception("list"); return b; }
    static void Dyn(int i)
    {
        var m = new DynamicMethod("d" + i, typeof(int), new[] { typeof(int) }); var g = m.GetILGenerator(); g.Emit(OpCodes.Ldarg_0); g.Emit(OpCodes.Ldc_I4, i); g.Emit(OpCodes.Add); g.Emit(OpCodes.Ret);
        if (m.CreateDelegate<Func<int, int>>()(1) != i + 1) throw new Exception("dyn");
    }
    static T Gen<T>(T x, int n) => n == 0 ? x : Gen<(T, int)>((x, n), n - 1).Item1;
    static int Main(string[] a)
    {
        AppContext.SetData("x", 1); int sec = a.Length > 1 ? int.Parse(a[1]) : 3;
        switch (a[0])
        {
            // Handled
            case "nre": Par(16, i => { for (int k = 0; k < 200; k++) { try { Nre(k % 40); } catch (NullReferenceException e) { if (e.StackTrace.Split('\n').Length < k % 40) throw new Exception("trace"); } try { Div(k % 7); } catch (DivideByZeroException) { } } }); break;
            case "nest": Par(8, i => { for (int k = 0; k < 2; k++) if (Nest(60) != 120) throw new Exception("nest " + Nest(60)); }); break;
            case "native": for (int k = 0; k < 30; k++) { Sort(0); Sort(1); Sort(2); mode = 5; depth = 0; qsort(Tmp, 2, 4, &Cmp); } break;
            case "async": As.Run().Wait(); break;
            // Suspension
            case "suspend":
                {
                    var w = Stopwatch.StartNew(); long gcs = 0, max = 0;
                    int up = 0; var driver = new Thread(() => { while (Volatile.Read(ref up) < 24) Thread.Sleep(1); w.Restart(); while (w.ElapsedMilliseconds < sec * 1000) { long t = w.ElapsedMilliseconds; GC.Collect((int)(gcs++ % 3), gcs % 5 == 0 ? GCCollectionMode.Forced : GCCollectionMode.Default, true, gcs % 7 == 0); max = Math.Max(max, w.ElapsedMilliseconds - t); } stop = true; }); driver.Start();
                    Par(24, i => { Interlocked.Increment(ref up); switch (i % 6) { case 0: Interlocked.Add(ref sink, Spin(i)); break; case 1: Interlocked.Add(ref sink, Calls(i)); break; case 2: Alloc(i); break; case 3: while (!stop) usleep(50); break;
                        case 4: while (!stop) { try { Nre(20); } catch (NullReferenceException) { } } break; case 5: while (!stop) { new StackTrace(true).ToString(); Dyn(i); } break; } });
                    driver.Join(); Console.Error.WriteLine($"{gcs} GCs, longest {max} ms"); break;
                }
            case "gc": Par(12, i => { var r = new Random(i); var keep = new object[4000]; var weak = new WeakReference[100]; for (int k = 0; k < 40000; k++) { int s = r.Next(20) == 0 ? r.Next(90000, 200000) : r.Next(1, 2000); if (s > 90000 && k % 10 != 0) s = 50; var b = new byte[s]; b[0] = b[s - 1] = (byte)s; int at = r.Next(keep.Length); if (keep[at] is byte[] o && (o[0] != (byte)o.Length || o[^1] != (byte)o.Length)) throw new Exception("heap"); keep[at] = b; weak[k % 100] = new WeakReference(b); if (k % 5000 == 0) { var h = GCHandle.Alloc(b, GCHandleType.Pinned); GC.Collect(k % 3); if (*(byte*)h.AddrOfPinnedObject() != b[0]) throw new Exception("pin"); h.Free(); } } }); break;
            case "types": Par(8, i => { for (int k = 0; k < 400; k++) Dyn(k); Gen(i, 12); foreach (var t in typeof(object).Assembly.GetTypes().Skip(i * 200).Take(200)) { t.GetMethods(); t.GetCustomAttributes(false); } }); break;
            case "alc": for (int k = 0; k < 60; k++) { var c = new System.Runtime.Loader.AssemblyLoadContext("c", true); var asm = c.LoadFromAssemblyPath(Path.GetFullPath(typeof(Lt).Assembly.Location)); asm.GetType("Lt").GetMethod("Touch", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, null); c.Unload(); if (k % 9 == 0) { GC.Collect(); GC.WaitForPendingFinalizers(); } } break;
            case "locks": { object l = new(); int n = 0; Par(16, i => { for (int k = 0; k < 20000; k++) lock (l) { n++; if (k % 500 == 0) Monitor.Wait(l, 1); Monitor.PulseAll(l); } }); if (n != 320000) return 4; var m = new Mutex(false, "lt" + Environment.ProcessId); m.WaitOne(); m.ReleaseMutex(); break; }
            case "oom": { int c = 0; for (int k = 0; k < 200; k++) try { GC.KeepAlive(new byte[k % 2 == 0 ? int.MaxValue / 4 : 60000000]); var l = new List<byte[]>(); while (true) l.Add(new byte[10000000]); } catch (OutOfMemoryException) { c++; if (c == 30) break; } if (c != 30) return 5; break; }
            // The process has to end
            case "u-throw": Thr(5); break;
            case "u-nre": Nre(5); break;
            case "u-div": Div(5); break;
            case "u-thread": { var t = new Thread(() => Nre(5)); t.Start(); t.Join(); break; }
            case "u-inner": try { Nre(2); } catch (Exception e) { throw new Exception("outer", e); } break;
            case "u-finally": try { Thr(1); } finally { Console.WriteLine("finally"); } break;
            case "u-filter": try { Thr(1); } catch (Exception) when (F(3) && Zero == 1) { } break;
            case "u-finalizer": { [MethodImpl(MethodImplOptions.NoInlining)] static void M() { new Fin(); } M(); GC.Collect(); GC.WaitForPendingFinalizers(); Thread.Sleep(2000); break; }
            case "u-callback-nre": Sort(3); break;
            case "u-callback-throw": Sort(4); break;
            case "u-nativeav": memcpy((void*)16, (void*)32, 8); break;
            case "u-nativeav-try": try { memcpy((void*)16, (void*)32, 8); } catch (Exception e) { Console.WriteLine("caught " + e.GetType()); return 6; } break;
            case "u-av": Console.WriteLine(*(int*)0x7000_0000_0000); break;
            case "u-failfast": Environment.FailFast("stop", new Exception("inner")); break;
            case "u-abort": abort(); break;
            case "u-segv": raise(11); Thread.Sleep(100); break;
            case "u-ill": ((delegate* unmanaged<void>)Tmp)(); break;
            case "u-many": Par(1, _ => { for (int i = 0; i < 16; i++) new Thread(() => Nre(3)).Start(); Thread.Sleep(3000); }); break;
            case "u-handler": AppDomain.CurrentDomain.UnhandledException += (_, e) => { try { Nre(1); } catch (NullReferenceException) { } Console.WriteLine("handler " + e.ExceptionObject.GetType()); }; Nre(2); break;
            case "u-sigterm": AppDomain.CurrentDomain.ProcessExit += (_, _) => Console.WriteLine("exit"); using (PosixSignalRegistration.Create(PosixSignal.SIGHUP, c => { c.Cancel = true; Console.WriteLine("hup"); })) { raise(1); Thread.Sleep(300); } raise(15); Thread.Sleep(3000); break;
            default: return 9;
        }
        Console.WriteLine("ok"); return 100;
    }
    static void Touch() { try { Nre(3); } catch (NullReferenceException) { } Dyn(3); }
}
