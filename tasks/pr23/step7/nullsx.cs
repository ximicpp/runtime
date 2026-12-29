using System; using System.Collections.Generic; using System.Runtime.CompilerServices; using System.Runtime.InteropServices;
struct S2 { public long a; public int b; } struct S3 { public object o; public long l; public int i; } struct S4 { public int a, b, c, d; }
struct Big { public long a, b, c, d, e, f; public object o; }
class C { public S2 s2; public S3 s3; public S4 s4; public Big big; public int x; }
sealed class Sealed { public int v = 3; public int M() => v; public int V() => v + 1; }
interface I { int G(); } struct Im : I { public int v; public int G() => v; public override string ToString() => v.ToString(); }
unsafe class T {
  static long acc; static object sink; static C dst = new C(); static Big gb;
  [MethodImpl(MethodImplOptions.NoInlining)] static X Id<X>(X x) => x;
  [MethodImpl(MethodImplOptions.NoInlining)] static void* P(long x) => (void*)x;
  [MethodImpl(MethodImplOptions.NoInlining)] static int Len0(int[,] a) => a.GetLength(0);
  [MethodImpl(MethodImplOptions.NoInlining)] static int Len1(int[,] a) => a.GetLength(1);
  [MethodImpl(MethodImplOptions.NoInlining)] static int Low1(int[,] a) => a.GetLowerBound(1);
  [MethodImpl(MethodImplOptions.NoInlining)] static int Up1(int[,] a) => a.GetUpperBound(1);
  [MethodImpl(MethodImplOptions.NoInlining)] static int El(int[,] a) => a[1, 1];
  [MethodImpl(MethodImplOptions.NoInlining)] static int Rank(int[,] a) => a.Rank;
  [MethodImpl(MethodImplOptions.NoInlining)] static int LenM(int[,] a) => a.Length;
  [MethodImpl(MethodImplOptions.NoInlining)] static ref int Un(object o) => ref Unsafe.Unbox<int>(o);
  [MethodImpl(MethodImplOptions.NoInlining)] static S3 UnS3(object o) => (S3)o;
  [MethodImpl(MethodImplOptions.NoInlining)] static void UnBig(object o) { gb = (Big)o; }
  [MethodImpl(MethodImplOptions.NoInlining)] static int UnField(object o) => ((S4)o).c;
  [MethodImpl(MethodImplOptions.NoInlining)] static int UnN(object o) => ((int?)o).Value;
  [MethodImpl(MethodImplOptions.NoInlining)] static int LastOfS4(ref S4 s) { S4 t = s; return t.d; }
  [MethodImpl(MethodImplOptions.NoInlining)] static int LastOfS3(C c) { S3 t = c.s3; return t.i; }
  [MethodImpl(MethodImplOptions.NoInlining)] static void CopyBig(C c) { dst.big = c.big; }
  [MethodImpl(MethodImplOptions.NoInlining)] static void CopyS3(C c, ref S3 to) { to = c.s3; }
  [MethodImpl(MethodImplOptions.NoInlining)] static void SetS3(C c, S3 from) { c.s3 = from; }
  [MethodImpl(MethodImplOptions.NoInlining)] static void ClearBig(C c) { c.big = default; }
  [MethodImpl(MethodImplOptions.NoInlining)] static void ClearRef(ref Big c) { c = default; }
  [MethodImpl(MethodImplOptions.NoInlining)] static string BoxStr(object o) => ((Im)o).ToString();
  [MethodImpl(MethodImplOptions.NoInlining)] static int BoxI(object o) => ((I)(Im)o).G();
  [MethodImpl(MethodImplOptions.NoInlining)] static int Join(C a, C b, bool x) { C c = x ? a : b; return c.x + c.s4.d; }
  [MethodImpl(MethodImplOptions.NoInlining)] static int Join3(C a, C b, bool x) { C c = x ? a : b; int s = c.s4.d; if (x) s++; return s + c.x + c.s2.b; }
  [MethodImpl(MethodImplOptions.NoInlining)] static int LoopF(C c, int n) { int s = 0; for (int i = 0; i < n; i++) s += c.s4.d + c.x; return s; }
  [MethodImpl(MethodImplOptions.NoInlining)] static int LoopW(C c, int n) { int s = 0; while (n-- > 0) { s += c.x; c.x = s; s += c.s4.c; } return s; }
  [MethodImpl(MethodImplOptions.NoInlining)] static bool SpanEq(C c) => MemoryMarshal.CreateReadOnlySpan(ref c.x, 1)[0] == 5;
  [MethodImpl(MethodImplOptions.NoInlining)] static bool Str8(string s) => s.Equals("abcdefgh");
  [MethodImpl(MethodImplOptions.NoInlining)] static bool StrSw(string s) => s.StartsWith("abcdefgh", StringComparison.Ordinal);
  [MethodImpl(MethodImplOptions.NoInlining)] static ref int RefX(C c) => ref c.x;
  [MethodImpl(MethodImplOptions.NoInlining)] static ref int RefD(ref S4 c) => ref c.d;
  [MethodImpl(MethodImplOptions.NoInlining)] static int ViaRef(C c) { ref S4 r = ref c.s4; return r.d + r.a; }
  [MethodImpl(MethodImplOptions.NoInlining)] static int ViaNullRef(ref S4 r) { ref int q = ref r.c; return q; }
  [MethodImpl(MethodImplOptions.NoInlining)] static int PtrLast(S4* p) => p->d;
  [MethodImpl(MethodImplOptions.NoInlining)] static int PtrBoth(S4* p) => p->d + p->a;
  [MethodImpl(MethodImplOptions.NoInlining)] static void PtrCopy(S4* p, S4* q) { *q = *p; }
  [MethodImpl(MethodImplOptions.NoInlining)] static int InvD(Func<int> f) => f();
  [MethodImpl(MethodImplOptions.NoInlining)] static object Targ(Func<int> f) => f.Target;
  [MethodImpl(MethodImplOptions.NoInlining)] static Type GT(object o) => o.GetType();
  [MethodImpl(MethodImplOptions.NoInlining)] static bool GTeq(object o) => o.GetType() == typeof(C);
  [MethodImpl(MethodImplOptions.NoInlining)] static char Str(string s) => s[2];
  [MethodImpl(MethodImplOptions.NoInlining)] static int Seal(Sealed s) => s.V();
  [MethodImpl(MethodImplOptions.NoInlining)] static int SealM(Sealed s) => s.M();
  [MethodImpl(MethodImplOptions.NoInlining)] static object Ldelem(C[] s) => s[0].s3.o;
  [MethodImpl(MethodImplOptions.NoInlining)] static int LdelemS(S4[] s) => s[1].c;
  [MethodImpl(MethodImplOptions.NoInlining)] static void StelemS(S3[] s, S3 v) { s[1] = v; }
  [MethodImpl(MethodImplOptions.NoInlining)] static void Xchg(C c) { System.Threading.Interlocked.Increment(ref c.x); }
  [MethodImpl(MethodImplOptions.NoInlining)] static void Cx(C c) { System.Threading.Interlocked.CompareExchange(ref c.s3.o, "a", null); }
  static int Main(string[] av) {
    int only = av.Length > 0 ? int.Parse(av[0]) : -1, ix = -1; C n = Id<C>(null); object on = Id<object>(null); int[,] md = Id<int[,]>(null); S4 loc = default; S3 l3 = default;
    void R(string name, Action a) { ix++; if (only >= 0 && ix != only) return; string r; long b = acc; try { a(); r = "ok"; } catch (Exception e) { r = e.GetType().Name; } Console.WriteLine(ix + " " + name + ": " + r + " " + (acc - b)); }
    R("Len0", () => acc += Len0(md)); R("Len1", () => acc += Len1(md)); R("Low1", () => acc += Low1(md)); R("Up1", () => acc += Up1(md)); R("El", () => acc += El(md)); R("Rank", () => acc += Rank(md)); R("LenM", () => acc += LenM(md));
    R("Un", () => acc += Un(on)); R("UnS3", () => acc += UnS3(on).i); R("UnBig", () => UnBig(on)); R("UnField", () => acc += UnField(on)); R("UnN", () => acc += UnN(on));
    R("LastOfS4", () => acc += LastOfS4(ref Unsafe.NullRef<S4>())); R("LastOfS3", () => acc += LastOfS3(n)); R("CopyBig", () => CopyBig(n)); R("CopyS3", () => CopyS3(n, ref dst.s3)); R("CopyS3 to", () => CopyS3(dst, ref Unsafe.NullRef<S3>())); R("SetS3", () => SetS3(n, l3));
    R("ClearBig", () => ClearBig(n)); R("ClearRef", () => ClearRef(ref Unsafe.NullRef<Big>())); R("BoxStr", () => sink = BoxStr(on)); R("BoxI", () => acc += BoxI(on)); R("Join", () => acc += Join(dst, n, false)); R("Join3", () => acc += Join3(dst, n, false)); R("LoopF", () => acc += LoopF(n, 3)); R("LoopF0", () => acc += LoopF(n, 0)); R("LoopW", () => acc += LoopW(n, 3));
    R("SpanEq", () => sink = SpanEq(n)); R("Str8", () => sink = Str8(Id<string>(null))); R("StrSw", () => sink = StrSw(Id<string>(null))); R("RefX", () => sink = Unsafe.IsNullRef(ref RefX(n))); R("RefD", () => sink = Unsafe.IsNullRef(ref RefD(ref Unsafe.NullRef<S4>()))); R("ViaRef", () => acc += ViaRef(n)); R("ViaNullRef", () => acc += ViaNullRef(ref Unsafe.NullRef<S4>()));
    R("PtrLast", () => acc += PtrLast((S4*)P(0))); R("PtrBoth", () => acc += PtrBoth((S4*)P(0))); R("PtrCopy", () => { S4 t; PtrCopy((S4*)P(0), &t); }); R("PtrCopy to", () => { S4 t = default; PtrCopy(&t, (S4*)P(0)); });
    R("InvD", () => acc += InvD(null)); R("Targ", () => sink = Targ(null)); R("GT", () => sink = GT(on)); R("GTeq", () => sink = GTeq(on)); R("Str", () => acc += Str(null)); R("Seal", () => acc += Seal(null)); R("SealM", () => acc += SealM(null));
    R("Ldelem", () => sink = Ldelem(new C[1])); R("LdelemN", () => sink = Ldelem(null)); R("LdelemS", () => acc += LdelemS(null)); R("StelemS", () => StelemS(null, l3)); R("Xchg", () => Xchg(n)); R("Cx", () => Cx(n));
    return 100; } }
