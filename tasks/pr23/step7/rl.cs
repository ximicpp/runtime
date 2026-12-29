using System; using System.Collections.Generic; using System.Runtime.CompilerServices; using System.Runtime.InteropServices;
struct B3 { public long a, b, c; public override string ToString() => $"{a},{b},{c}"; }
struct R3 { public object o; public int i; public string s; public override string ToString() => $"{o},{i},{s}"; }
struct V4 { public int x, y, z, w; public override string ToString() => $"{x},{y},{z},{w}"; }
[StructLayout(LayoutKind.Explicit)] struct X { [FieldOffset(0)] public long l; [FieldOffset(8)] public int i; [FieldOffset(10)] public short s; [FieldOffset(16)] public byte b; public override string ToString() => $"{l},{i},{s},{b}"; }
unsafe struct Huge { public fixed byte b[70000]; public int tail; public override string ToString() => $"{b[0]},{b[69999]},{tail}"; }
struct N3 { public B3 p; public R3 q; public override string ToString() => $"{p};{q}"; }
class K { public B3 b; public R3 r; public static B3 sb; public static R3 sr; public virtual R3 V(int i) => new R3 { o = i, i = i, s = "v" }; [MethodImpl(MethodImplOptions.Synchronized)] public R3 SyncInst(int i) { if (i > 3) throw new Exception("si"); r.i += i; return r; } }
unsafe class P {
 const MethodImplOptions NI = MethodImplOptions.NoInlining, SY = NI | MethodImplOptions.Synchronized;
 static int n; static object lk = new object();
 [MethodImpl(NI)] static int Id(int i) => i;
 [MethodImpl(NI)] static void Gc() { GC.Collect(0); }
 [MethodImpl(NI)] static B3 M3(int i) => new B3 { a = i, b = i + 1, c = i + 2 };
 [MethodImpl(NI)] static R3 MR(int i) { var o = new object[] { i }; Gc(); return new R3 { o = o[0], i = i, s = i.ToString() }; }
 [MethodImpl(SY)] static B3 SyncThrow(int i) { throw new Exception("t" + i); }
 [MethodImpl(SY)] static R3 SyncThrowR(int i) { throw new Exception("t" + i); }
 [MethodImpl(SY)] static R3 SyncOk(int i) { if (i == 2) throw new Exception("t" + i); return MR(i); }
 [MethodImpl(NI)] static B3 Throw(int i) { throw new Exception("t" + i); }
 [MethodImpl(NI)] static B3 ThrowAfter(int i) { B3 b = M3(i); if (b.a == i) throw new Exception("t" + i); return b; }
 [MethodImpl(NI)] static B3 Fwd(int i) => M3(i);
 [MethodImpl(NI)] static R3 FwdR(int i) => MR(i);
 [MethodImpl(NI)] static R3 FwdV(K k, int i) => k.V(i);
 [MethodImpl(NI)] static B3 Two(int i) { if (i < 2) return M3(i); if (i < 4) return new B3 { b = i }; if (i < 5) return default; return K.sb; }
 [MethodImpl(NI)] static B3 Seven(int i) { switch (i) { case 0: return M3(1); case 1: return M3(2); case 2: return default; case 3: return new B3 { c = 9 }; case 4: return K.sb; case 5: return Fwd(3); case 6: return M3(M3(4).ToString().Length); default: throw new Exception("x"); } }
 [MethodImpl(NI)] static B3 TryRet(int i) { try { return ThrowAfter(i); } catch (Exception e) { n += e.Message.Length; return M3(i * 10); } }
 [MethodImpl(NI)] static R3 TryRet2(int i) { try { if (i == 1) return MR(i); return FwdR(i + 1); } finally { n++; Gc(); MR(77); } }
 [MethodImpl(NI)] static R3 TryRet3(int i) { R3 r = MR(1); try { r = MR(2); if (i == 1) throw new Exception(); return r; } catch { r.i = 1000; return r; } finally { r.s = "never"; } }
 [MethodImpl(NI)] static B3 Loop(int i) { B3 r = default; for (int k = 0; k < 5; k++) { r.a += k; if (k == i) return r; r = Add(r, M3(k)); } return Add(r, r); }
 [MethodImpl(NI)] static B3 Add(B3 x, B3 y) => new B3 { a = x.a + y.a, b = x.b + y.b, c = x.c + y.c };
 [MethodImpl(NI)] static B3 Rec(int i) => i == 0 ? M3(5) : Rec(i - 1);
 [MethodImpl(NI)] static B3 Rec2(int i) { if (i == 0) return default; B3 r = Rec2(i - 1); r.a += i; return r; }
 [MethodImpl(NI)] static Huge H(int i) { Huge h = default; h.b[0] = (byte)i; h.b[69999] = (byte)(i + 1); h.tail = i; return h; }
 [MethodImpl(NI)] static Huge H2(int i) => H(i + 1);
 [MethodImpl(NI)] static X MX(int i) { X x = default; x.l = i; x.i = 0x12345678; x.s = (short)i; x.b = 3; return x; }
 [MethodImpl(NI)] static X FX(int i) => MX(i);
 [MethodImpl(NI)] static N3 MN(int i) => new N3 { p = M3(i), q = MR(i) };
 [MethodImpl(NI)] static R3 InnerOf(int i) => MN(i).q;
 [MethodImpl(NI)] static B3 FromRef(ref B3 b) => b;
 [MethodImpl(NI)] static R3 FromRefR(ref R3 b) => b;
 [MethodImpl(NI)] static R3 FromArr(R3[] a, int i) => a[i];
 [MethodImpl(NI)] static B3 FromPtr(B3* p) => *p;
 [MethodImpl(NI)] static B3 Param(B3 b) => b;
 [MethodImpl(NI)] static B3 ParamCh(B3 b) { b.b = 100; return b; }
 [MethodImpl(NI)] static T Gen<T>(T t) => t;
 [MethodImpl(NI)] static T Def<T>() => default;
 [MethodImpl(NI)] static (string, int, long) Tup(int i) => (i.ToString(), i, i);
 [MethodImpl(NI)] static Span<int> Sp(int[] a, int i) => a.AsSpan(i);
 [MethodImpl(NI)] static Span<int> Sp2(int[] a, int i) => Sp(a, i);
 [MethodImpl(NI)] static V4 Mv(int i) => new V4 { x = i, w = i };
 [MethodImpl(NI)] static B3 Alias(ref B3 b) { b.a = 1; return new B3 { a = b.b, b = b.a, c = b.c }; }
 [MethodImpl(NI)] static B3 Lock(int i) { lock (lk) { return M3(i); } }
 [MethodImpl(NI)] static B3 Never(int i) { while (true) { if (i-- == 0) throw new Exception("never"); } }
 [SkipLocalsInit] [MethodImpl(NI)] static B3 Partly(int i) { B3 b; b.a = i; b.b = 2; b.c = 3; return b; }
 static IEnumerable<R3> It(int n) { for (int i = 0; i < n; i++) yield return MR(i); }
 static void T(string s, Func<object> f) { string r; try { r = f().ToString(); } catch (Exception e) { r = e.GetType().Name + ":" + e.Message; } Console.WriteLine(s + ": " + r); }
 static int Main() {
  K.sb = M3(50); K.sr = MR(51); K k = new K { b = M3(60), r = MR(61) }; int[] arr = { 1, 2, 3, 4 };
  for (int z = 0; z < 2; z++) for (int j = 0; j < 8; j++) { int i = j;
   T("SyncThrow", () => SyncThrow(i)); T("SyncThrowR", () => SyncThrowR(i)); T("SyncOk", () => SyncOk(i)); T("SyncInst", () => k.SyncInst(i)); T("Throw", () => Throw(i)); T("ThrowAfter", () => ThrowAfter(i)); T("Fwd", () => Fwd(i)); T("FwdR", () => FwdR(i)); T("FwdV", () => FwdV(k, i)); T("FwdV0", () => FwdV(null, i));
   T("Two", () => Two(i)); T("Seven", () => Seven(i)); T("TryRet", () => TryRet(i)); T("TryRet2", () => TryRet2(i)); T("TryRet3", () => TryRet3(i)); T("Loop", () => Loop(i)); T("Rec", () => Rec(i * 20)); T("Rec2", () => Rec2(i * 20)); T("H", () => H(i)); T("H2", () => H2(i)); T("FX", () => FX(i)); T("MN", () => MN(i)); T("InnerOf", () => InnerOf(i));
   T("FromRef", () => FromRef(ref k.b)); T("FromRefR", () => FromRefR(ref k.r)); T("FromRefN", () => FromRef(ref Unsafe.NullRef<B3>())); T("FromArr", () => FromArr(new[] { MR(i), MR(2) }, i)); T("FromPtr", () => { B3 b = M3(i); return FromPtr(&b); }); T("FromPtrN", () => FromPtr(null)); T("Param", () => Param(M3(i))); T("ParamCh", () => ParamCh(M3(i)));
   T("Gen", () => Gen(M3(i))); T("GenR", () => Gen(MR(i))); T("Def", () => Def<R3>()); T("Tup", () => Tup(i)); T("Sp", () => Sp2(arr, i)[0]); T("Mv", () => Mv(i)); T("Alias", () => Alias(ref k.b)); T("Alias2", () => { k.b = Alias(ref k.b); return k.b; }); T("Lock", () => Lock(i)); T("Never", () => Never(i)); T("Partly", () => Partly(i));
   T("It", () => { string s = ""; foreach (var r in It(i)) s += r; return s; }); T("static", () => { K.sr = FwdR(i); Gc(); return K.sr; }); T("boxed", () => ((object)MR(i)).ToString()); }
  Console.WriteLine(n); return 100; } }
