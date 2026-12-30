using System; using System.Runtime.CompilerServices; using System.Collections.Generic;
delegate int FI(int a); delegate void FV(int a); delegate string FS(string a); delegate long FL(long a, long b, long c); struct Big { public long a, b, c, d; public string s; } delegate Big FB(int a); delegate double FD(double a); delegate T FG<T>(T a); delegate void FRef(ref int a);
abstract class A { public abstract int V(int x); public virtual int W(int x) => x; public int N(int x) => x + 1; public int fld; public string str; } class B1 : A { public override int V(int x) => x + 2; public override int W(int x) => x + 3; } class B2 : A { public override int V(int x) => x + 4; public override int W(int x) => x + 5; }
interface I { int M(int x); T Gen<T>(T x); } class CI : I { public int M(int x) => x; public T Gen<T>(T x) => x; } class CI2 : I { public int M(int x) => x + 1; public T Gen<T>(T x) => x; }
static class P { const MethodImplOptions N = MethodImplOptions.NoInlining; static int sink; static string trace = "";
  static T Id<T>(T t) => t;
  // result not used, call is the last instruction of the try
  [MethodImpl(N)] static string T1(FI f, int x) { try { f(x); } catch (NullReferenceException) { return "c"; } return "n"; }
  [MethodImpl(N)] static string T2(FI f, int x) { int r = 0; try { r = f(x); } catch (NullReferenceException) { return "c" + r; } return "n" + r; }
  [MethodImpl(N)] static string T3(FV f, int x) { try { f(x); } catch (NullReferenceException) { return "c"; } return "n"; }
  [MethodImpl(N)] static string T4(FS f, string x) { string r = "-"; try { r = f(x); } catch (NullReferenceException) { r += "c"; } return r; }
  [MethodImpl(N)] static string T5(FL f, long x) { long r = 1; try { r = f(x, x, x); } catch (NullReferenceException) { r += 1000; } return r.ToString(); }
  [MethodImpl(N)] static string T6(FB f, int x) { Big r = default; try { r = f(x); } catch (NullReferenceException) { r.a = 77; } return r.a + r.s; }
  [MethodImpl(N)] static string T7(FD f, double x) { double r = 1; try { r = f(x); } catch (NullReferenceException) { r = -1; } return r.ToString(); }
  [MethodImpl(N)] static string T8<T>(FG<T> f, T x) { try { f(x); } catch (NullReferenceException) { return "c"; } return "n"; }
  [MethodImpl(N)] static string T9(FI f, int x) { int c = 0; try { try { f(x); } finally { c++; } } catch (NullReferenceException) { return "c" + c; } return "n" + c; }
  [MethodImpl(N)] static string T10(FI f, int x) { int c = 0; try { throw new InvalidOperationException(); } catch (InvalidOperationException) { try { f(x); } catch (NullReferenceException) { c = 5; } } return "h" + c; }
  [MethodImpl(N)] static string T11(FI f, int x) { try { f(x); } catch (NullReferenceException) when (x > 100) { return "wrong"; } catch (NullReferenceException) when (x < 100) { return "f"; } return "n"; }
  [MethodImpl(N)] static string T12(FI f, int x) { string s = ""; for (int i = 0; i < 3; i++) { try { f(x + i); } catch (NullReferenceException) { s += "c"; continue; } s += "n"; } return s; }
  [MethodImpl(N)] static string T13(FRef f) { int x = 3; try { f(ref x); } catch (NullReferenceException) { x += 100; } return x.ToString(); }
  [MethodImpl(N)] static string T14(FI f, FI g, int x) { try { f(x); } catch (NullReferenceException) { try { g(x); } catch (NullReferenceException) { return "cc"; } return "c"; } return "n"; }
  // code of the next region directly behind
  [MethodImpl(N)] static string T15(FI f, int x) { string s = ""; try { f(x); } catch (NullReferenceException) { s = "1"; } try { x = f(x); } catch (NullReferenceException) { s += "2"; } return s + "x"; }
  [MethodImpl(N)] static string T16(FI f, int x) { try { return "r" + Tail(f, x); } catch (NullReferenceException) { return "t"; } }
  [MethodImpl(N)] static int Tail(FI f, int x) => f(x);
  [MethodImpl(N)] static string T17(Func<int, int> f, int x) { try { Id(f)(x); } catch (NullReferenceException) { return "c"; } return "n"; }
  // outside the try behind it: must NOT be caught by a try that begins right after
  [MethodImpl(N)] static string T18(FI f, int x) { string s = "o"; f(x); try { sink++; } catch (NullReferenceException) { return "wrong"; } return s; }
  [MethodImpl(N)] static string T19(FI f, int x) { f(x); try { sink = 10 / x; } catch { return "wrong"; } return "o"; }
  [MethodImpl(N)] static string T20(FI f, int x) { try { sink++; } catch { return "w"; } finally { f(x); } return "o"; }
  // the same with virtual, interface, nonvirtual calls, fields
  [MethodImpl(N)] static string V1(A a, int x) { try { a.V(x); } catch (NullReferenceException) { return "c"; } return "n"; }
  [MethodImpl(N)] static string V2(A a, int x) { int r = 0; try { r = a.W(x); } catch (NullReferenceException) { return "c"; } return "n" + r; }
  [MethodImpl(N)] static string V3(A a, int x) { try { a.N(x); } catch (NullReferenceException) { return "c"; } return "n"; }
  [MethodImpl(N)] static string V4(I a, int x) { try { a.M(x); } catch (NullReferenceException) { return "c"; } return "n"; }
  [MethodImpl(N)] static string V5(I a, string x) { try { a.Gen(x); } catch (NullReferenceException) { return "c"; } return "n"; }
  [MethodImpl(N)] static string V6(A a, int x) { try { a.fld = x; } catch (NullReferenceException) { return "c"; } return "n"; }
  [MethodImpl(N)] static string V7(A a) { int r = 0; try { r = a.fld; } catch (NullReferenceException) { return "c"; } return "n" + r; }
  [MethodImpl(N)] static string V8(int[] a, int x) { try { a[x] = 1; } catch (NullReferenceException) { return "c"; } catch (IndexOutOfRangeException) { return "i"; } return "n"; }
  [MethodImpl(N)] static string V9(string a) { int r = 0; try { r = a.Length; } catch (NullReferenceException) { return "c"; } return "n" + r; }
  [MethodImpl(N)] static string V10(object a) { string s = ""; try { s = (string)a; } catch (InvalidCastException) { return "c"; } return "n" + s; }
  [MethodImpl(N)] static string V11(int a, int b) { int r = 0; try { r = a / b; } catch (DivideByZeroException) { return "c"; } return "n" + r; }
  [MethodImpl(N)] static string V12(int n) { object o = null; try { o = new int[n]; } catch (OverflowException) { return "c"; } return "n" + (o != null); }
  [MethodImpl(N)] static unsafe string V13(delegate*<int, int> f, A a, int x) { int r = 0; try { r = f(a.fld); } catch (NullReferenceException) { return "c"; } return "n" + r; }
  [MethodImpl(N)] static string V14<T>(object o) { try { sink += ((T)o).GetHashCode() & 0; } catch (InvalidCastException) { return "c"; } catch (NullReferenceException) { return "0"; } return "n"; }
  [MethodImpl(N)] static string V15(A a, A b) { int x = 1; try { x = a.V(b.W(x)); } catch (NullReferenceException) { return "c" + x; } return "n" + x; }
  [MethodImpl(N)] static string V16(object a) { try { a.GetType(); } catch (NullReferenceException) { return "c"; } return "n"; }
  [MethodImpl(N)] static string V17(object a) { try { a.ToString(); } catch (NullReferenceException) { return "c"; } return "n"; }
  [MethodImpl(N)] static string V18(int[] src, int x) { Span<int> s = default; try { s = src.AsSpan(x); } catch (ArgumentOutOfRangeException) { return "c"; } return "n" + s.Length; }
  static string R(Func<string> f) { try { return f(); } catch (Exception e) { return "[" + e.GetType().Name + "]"; } }
  static unsafe void Main(string[] args) { int reps = args.Length > 0 ? int.Parse(args[0]) : 1; string last = null; int errors = 0; int num = 0;
    for (int rep = 0; rep < reps; rep++) { var o = new List<string>(); 
      foreach (bool nul in rep % 2 == 0 ? new[] { false, true } : new[] { true, false }) { FI fi = nul ? null : a => a + 1; FI fi2 = nul ? null : Stat; var l = new List<string>();
        l.Add(R(() => T1(fi, 1)) + R(() => T1(fi2, 1))); l.Add(R(() => T2(fi, 1)) + R(() => T2(fi2, 1))); l.Add(R(() => T3(nul ? null : a => sink += a, 1))); l.Add(R(() => T4(nul ? null : a => a + "!", "q"))); l.Add(R(() => T5(nul ? null : (a, b, c) => a + b * c, 5))); l.Add(R(() => T6(nul ? null : a => new Big { a = a, s = "z" }, 4))); l.Add(R(() => T7(nul ? null : a => a * 2, 4)));
        l.Add(R(() => T8<string>(nul ? null : a => a, "4"))); l.Add(R(() => T8<int>(nul ? null : a => a, 4))); l.Add(R(() => T9(fi, 1))); l.Add(R(() => T10(fi, 1))); l.Add(R(() => T11(fi, 1))); l.Add(R(() => T12(fi, 1))); l.Add(R(() => T13(nul ? null : (ref int a) => a++))); l.Add(R(() => T14(fi, null, 1))); l.Add(R(() => T15(fi, 1))); l.Add(R(() => T16(fi, 1))); l.Add(R(() => T17(nul ? null : a => a, 1))); l.Add(R(() => T18(fi, 1))); l.Add(R(() => T19(fi, 1))); l.Add(R(() => T20(fi, 1)));
        foreach (A a in nul ? new A[] { null } : new A[] { new B1(), new B2() }) { l.Add(R(() => V1(a, 1))); l.Add(R(() => V2(a, 1))); l.Add(R(() => V3(a, 1))); l.Add(R(() => V6(a, 1))); l.Add(R(() => V7(a))); l.Add(R(() => V13(&Stat, a, 1))); l.Add(R(() => V15(a, new B1()))); l.Add(R(() => V15(new B1(), a))); }
        foreach (I a in nul ? new I[] { null } : new I[] { new CI(), new CI2() }) { l.Add(R(() => V4(a, 1))); l.Add(R(() => V5(a, "1"))); }
        l.Add(R(() => V8(nul ? null : new int[2], 1))); l.Add(R(() => V8(new int[2], nul ? 2 : 0))); l.Add(R(() => V9(nul ? null : "abc"))); l.Add(R(() => V10(nul ? new object() : "abc"))); l.Add(R(() => V11(4, nul ? 0 : 1))); l.Add(R(() => V12(nul ? -1 : 1))); l.Add(R(() => V14<int>(nul ? "s" : 5))); l.Add(R(() => V14<string>(nul ? 5 : "s"))); l.Add(R(() => V14<string>(null))); l.Add(R(() => V16(nul ? null : "s"))); l.Add(R(() => V17(nul ? null : "s"))); l.Add(R(() => V18(new int[3], nul ? 4 : 1)));
        o.Add((nul ? "null: " : "real: ") + string.Join(" ", l)); num += l.Count; }
      o.Sort(); string s = string.Join("\n", o); if (s != last) { if (last != null) errors++; if (errors < 5) Console.WriteLine("round " + rep + "\n" + s); last = s; } if (rep % 50 == 49) System.Threading.Thread.Sleep(20); }
    Console.WriteLine($"changes {errors}, {num} results"); }
  [MethodImpl(N)] static int Stat(int a) => a + 1; }
