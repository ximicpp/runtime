using System; using System.Runtime.CompilerServices; using System.Threading.Tasks;
public class E : Exception { public int V; public E(int v) { V = v; } }
public struct B1 { public byte A; public B1(int v) { this = default; A = (byte)v; } public override string ToString() => $"{A}"; }
public struct B3 { public byte A, B, C; public B3(int v) { this = default; A = (byte)v; B = (byte)(v+1); C = (byte)(v+2); } public override string ToString() => $"{A}/{B}/{C}"; }
public struct B5 { public byte A, B, C, D, E; public B5(int v) { this = default; A = (byte)v; B = 1; C = 2; D = 3; E = (byte)(v+4); } public override string ToString() => $"{A}/{B}/{C}/{D}/{E}"; }
public struct B6 { public short A, B, C; public B6(int v) { this = default; A = (short)v; B = (short)(v+1); C = 7; } public override string ToString() => $"{A}/{B}/{C}"; }
public struct B7 { public byte A, B, C, D, E, F, G; public B7(int v) { this = default; A = (byte)v; B = 1; C = 2; D = 3; E = 4; F = 5; G = (byte)(v+6); } public override string ToString() => $"{A}/{B}/{C}/{D}/{E}/{F}/{G}"; }
public struct I3 { public int A, B, C; public I3(int v) { this = default; A = v; B = v+1; C = v+2; } public override string ToString() => $"{A}/{B}/{C}"; }
public struct L1 { public long A; public L1(int v) { this = default; A = v+(1L<<40); } public override string ToString() => $"{A}"; }
public struct L2 { public long A, B; public L2(int v) { this = default; A = v; B = ~v; } public override string ToString() => $"{A}/{B}"; }
public struct L3 { public long A, B, C; public L3(int v) { this = default; A = v; B = ~v; C = v*3L; } public override string ToString() => $"{A}/{B}/{C}"; }
public struct L4 { public long A, B, C, D; public L4(int v) { this = default; A = v; B = ~v; C = v*3L; D = 5; } public override string ToString() => $"{A}/{B}/{C}/{D}"; }
public struct L9 { public long A, B, C, D, E, F, G, H, I; public L9(int v) { this = default; A = v; B = 1; C = 2; D = 3; E = 4; F = 5; G = 6; H = 7; I = ~v; } public override string ToString() => $"{A}/{B}/{C}/{D}/{E}/{F}/{G}/{H}/{I}"; }
public struct F2 { public float A, B; public F2(int v) { this = default; A = v; B = v+0.5f; } public override string ToString() => $"{A}/{B}"; }
public struct F4 { public float A, B, C, D; public F4(int v) { this = default; A = v; B = v+0.5f; C = 2; D = 3; } public override string ToString() => $"{A}/{B}/{C}/{D}"; }
public struct D3 { public double A, B, C; public D3(int v) { this = default; A = v; B = v+0.25; C = 3; } public override string ToString() => $"{A}/{B}/{C}"; }
public struct D4 { public double A, B, C, D; public D4(int v) { this = default; A = v; B = v+0.25; C = 3; D = 4; } public override string ToString() => $"{A}/{B}/{C}/{D}"; }
public struct R1 { public string A; public R1(int v) { this = default; A = "r"+v; } public override string ToString() => $"{A}"; }
public struct R2 { public string A, B; public R2(int v) { this = default; A = "r"+v; B = "s"+v; } public override string ToString() => $"{A}/{B}"; }
public struct R3 { public string A, B, C; public R3(int v) { this = default; A = "r"+v; B = "s"+v; C = "t"+v; } public override string ToString() => $"{A}/{B}/{C}"; }
public struct RI { public string A; public int B; public RI(int v) { this = default; A = "r"+v; B = v; } public override string ToString() => $"{A}/{B}"; }
public struct IR { public byte A; public string B; public byte C; public IR(int v) { this = default; A = (byte)v; B = "q"+v; C = (byte)(v+9); } public override string ToString() => $"{A}/{B}/{C}"; }
public struct R5 { public string A; public long B; public object C; public decimal D; public R5(int v) { this = default; A = "r"+v; B = v; C = "o"+v; D = v*1.5m; } public override string ToString() => $"{A}/{B}/{C}/{D}"; }
public struct W<X> { public int A; public X F; public byte B, C, D; public override string ToString() => $"{A}<{F}>{B}.{C}.{D}"; }
public static class H { static object[] keep = new object[64]; static int n;
  [MethodImpl(MethodImplOptions.NoInlining)] public static void Move() { for (int i = 0; i < 20; i++) keep[n++ & 63] = new byte[100 + i]; if ((n & 0xfff) < 20) GC.Collect(0); }
  // bits of mode: 1 yields, 2 waits for a task that yields, 4 fails, 8 catches an own failure after it yields, 16 yields after 1 and 2 again
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task Wait(int m) { if ((m & 2) != 0) { await Task.Yield(); Move(); } }
  public static void Fail(int v, int m) { if ((m & 4) != 0) throw new E(v); } }
public static class Q {
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<B1> GB1(int v, int m) { if ((m & 1) != 0) await Task.Yield(); H.Move(); await H.Wait(m); if ((m & 8) != 0) { try { await Task.Yield(); throw new E(1); } catch (E) { H.Move(); } } if ((m & 16) != 0) await Task.Yield(); H.Fail(v, m); return new B1(v); }
  [MethodImpl(MethodImplOptions.NoInlining)] public static B1 SB1(int v, int m) { H.Fail(v, m); return new B1(v); }
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<B1> XB1(int v, int m) { B1 x = new B1(v + 50); try { x = await GB1(v, m); } catch (E) { await Task.Yield(); H.Move(); throw; } finally { v++; } return x; }
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<B3> GB3(int v, int m) { if ((m & 1) != 0) await Task.Yield(); H.Move(); await H.Wait(m); if ((m & 8) != 0) { try { await Task.Yield(); throw new E(1); } catch (E) { H.Move(); } } if ((m & 16) != 0) await Task.Yield(); H.Fail(v, m); return new B3(v); }
  [MethodImpl(MethodImplOptions.NoInlining)] public static B3 SB3(int v, int m) { H.Fail(v, m); return new B3(v); }
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<B3> XB3(int v, int m) { B3 x = new B3(v + 50); try { x = await GB3(v, m); } catch (E) { await Task.Yield(); H.Move(); throw; } finally { v++; } return x; }
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<B5> GB5(int v, int m) { if ((m & 1) != 0) await Task.Yield(); H.Move(); await H.Wait(m); if ((m & 8) != 0) { try { await Task.Yield(); throw new E(1); } catch (E) { H.Move(); } } if ((m & 16) != 0) await Task.Yield(); H.Fail(v, m); return new B5(v); }
  [MethodImpl(MethodImplOptions.NoInlining)] public static B5 SB5(int v, int m) { H.Fail(v, m); return new B5(v); }
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<B5> XB5(int v, int m) { B5 x = new B5(v + 50); try { x = await GB5(v, m); } catch (E) { await Task.Yield(); H.Move(); throw; } finally { v++; } return x; }
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<B6> GB6(int v, int m) { if ((m & 1) != 0) await Task.Yield(); H.Move(); await H.Wait(m); if ((m & 8) != 0) { try { await Task.Yield(); throw new E(1); } catch (E) { H.Move(); } } if ((m & 16) != 0) await Task.Yield(); H.Fail(v, m); return new B6(v); }
  [MethodImpl(MethodImplOptions.NoInlining)] public static B6 SB6(int v, int m) { H.Fail(v, m); return new B6(v); }
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<B6> XB6(int v, int m) { B6 x = new B6(v + 50); try { x = await GB6(v, m); } catch (E) { await Task.Yield(); H.Move(); throw; } finally { v++; } return x; }
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<B7> GB7(int v, int m) { if ((m & 1) != 0) await Task.Yield(); H.Move(); await H.Wait(m); if ((m & 8) != 0) { try { await Task.Yield(); throw new E(1); } catch (E) { H.Move(); } } if ((m & 16) != 0) await Task.Yield(); H.Fail(v, m); return new B7(v); }
  [MethodImpl(MethodImplOptions.NoInlining)] public static B7 SB7(int v, int m) { H.Fail(v, m); return new B7(v); }
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<B7> XB7(int v, int m) { B7 x = new B7(v + 50); try { x = await GB7(v, m); } catch (E) { await Task.Yield(); H.Move(); throw; } finally { v++; } return x; }
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<I3> GI3(int v, int m) { if ((m & 1) != 0) await Task.Yield(); H.Move(); await H.Wait(m); if ((m & 8) != 0) { try { await Task.Yield(); throw new E(1); } catch (E) { H.Move(); } } if ((m & 16) != 0) await Task.Yield(); H.Fail(v, m); return new I3(v); }
  [MethodImpl(MethodImplOptions.NoInlining)] public static I3 SI3(int v, int m) { H.Fail(v, m); return new I3(v); }
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<I3> XI3(int v, int m) { I3 x = new I3(v + 50); try { x = await GI3(v, m); } catch (E) { await Task.Yield(); H.Move(); throw; } finally { v++; } return x; }
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<L1> GL1(int v, int m) { if ((m & 1) != 0) await Task.Yield(); H.Move(); await H.Wait(m); if ((m & 8) != 0) { try { await Task.Yield(); throw new E(1); } catch (E) { H.Move(); } } if ((m & 16) != 0) await Task.Yield(); H.Fail(v, m); return new L1(v); }
  [MethodImpl(MethodImplOptions.NoInlining)] public static L1 SL1(int v, int m) { H.Fail(v, m); return new L1(v); }
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<L1> XL1(int v, int m) { L1 x = new L1(v + 50); try { x = await GL1(v, m); } catch (E) { await Task.Yield(); H.Move(); throw; } finally { v++; } return x; }
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<L2> GL2(int v, int m) { if ((m & 1) != 0) await Task.Yield(); H.Move(); await H.Wait(m); if ((m & 8) != 0) { try { await Task.Yield(); throw new E(1); } catch (E) { H.Move(); } } if ((m & 16) != 0) await Task.Yield(); H.Fail(v, m); return new L2(v); }
  [MethodImpl(MethodImplOptions.NoInlining)] public static L2 SL2(int v, int m) { H.Fail(v, m); return new L2(v); }
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<L2> XL2(int v, int m) { L2 x = new L2(v + 50); try { x = await GL2(v, m); } catch (E) { await Task.Yield(); H.Move(); throw; } finally { v++; } return x; }
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<L3> GL3(int v, int m) { if ((m & 1) != 0) await Task.Yield(); H.Move(); await H.Wait(m); if ((m & 8) != 0) { try { await Task.Yield(); throw new E(1); } catch (E) { H.Move(); } } if ((m & 16) != 0) await Task.Yield(); H.Fail(v, m); return new L3(v); }
  [MethodImpl(MethodImplOptions.NoInlining)] public static L3 SL3(int v, int m) { H.Fail(v, m); return new L3(v); }
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<L3> XL3(int v, int m) { L3 x = new L3(v + 50); try { x = await GL3(v, m); } catch (E) { await Task.Yield(); H.Move(); throw; } finally { v++; } return x; }
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<L4> GL4(int v, int m) { if ((m & 1) != 0) await Task.Yield(); H.Move(); await H.Wait(m); if ((m & 8) != 0) { try { await Task.Yield(); throw new E(1); } catch (E) { H.Move(); } } if ((m & 16) != 0) await Task.Yield(); H.Fail(v, m); return new L4(v); }
  [MethodImpl(MethodImplOptions.NoInlining)] public static L4 SL4(int v, int m) { H.Fail(v, m); return new L4(v); }
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<L4> XL4(int v, int m) { L4 x = new L4(v + 50); try { x = await GL4(v, m); } catch (E) { await Task.Yield(); H.Move(); throw; } finally { v++; } return x; }
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<L9> GL9(int v, int m) { if ((m & 1) != 0) await Task.Yield(); H.Move(); await H.Wait(m); if ((m & 8) != 0) { try { await Task.Yield(); throw new E(1); } catch (E) { H.Move(); } } if ((m & 16) != 0) await Task.Yield(); H.Fail(v, m); return new L9(v); }
  [MethodImpl(MethodImplOptions.NoInlining)] public static L9 SL9(int v, int m) { H.Fail(v, m); return new L9(v); }
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<L9> XL9(int v, int m) { L9 x = new L9(v + 50); try { x = await GL9(v, m); } catch (E) { await Task.Yield(); H.Move(); throw; } finally { v++; } return x; }
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<F2> GF2(int v, int m) { if ((m & 1) != 0) await Task.Yield(); H.Move(); await H.Wait(m); if ((m & 8) != 0) { try { await Task.Yield(); throw new E(1); } catch (E) { H.Move(); } } if ((m & 16) != 0) await Task.Yield(); H.Fail(v, m); return new F2(v); }
  [MethodImpl(MethodImplOptions.NoInlining)] public static F2 SF2(int v, int m) { H.Fail(v, m); return new F2(v); }
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<F2> XF2(int v, int m) { F2 x = new F2(v + 50); try { x = await GF2(v, m); } catch (E) { await Task.Yield(); H.Move(); throw; } finally { v++; } return x; }
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<F4> GF4(int v, int m) { if ((m & 1) != 0) await Task.Yield(); H.Move(); await H.Wait(m); if ((m & 8) != 0) { try { await Task.Yield(); throw new E(1); } catch (E) { H.Move(); } } if ((m & 16) != 0) await Task.Yield(); H.Fail(v, m); return new F4(v); }
  [MethodImpl(MethodImplOptions.NoInlining)] public static F4 SF4(int v, int m) { H.Fail(v, m); return new F4(v); }
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<F4> XF4(int v, int m) { F4 x = new F4(v + 50); try { x = await GF4(v, m); } catch (E) { await Task.Yield(); H.Move(); throw; } finally { v++; } return x; }
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<D3> GD3(int v, int m) { if ((m & 1) != 0) await Task.Yield(); H.Move(); await H.Wait(m); if ((m & 8) != 0) { try { await Task.Yield(); throw new E(1); } catch (E) { H.Move(); } } if ((m & 16) != 0) await Task.Yield(); H.Fail(v, m); return new D3(v); }
  [MethodImpl(MethodImplOptions.NoInlining)] public static D3 SD3(int v, int m) { H.Fail(v, m); return new D3(v); }
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<D3> XD3(int v, int m) { D3 x = new D3(v + 50); try { x = await GD3(v, m); } catch (E) { await Task.Yield(); H.Move(); throw; } finally { v++; } return x; }
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<D4> GD4(int v, int m) { if ((m & 1) != 0) await Task.Yield(); H.Move(); await H.Wait(m); if ((m & 8) != 0) { try { await Task.Yield(); throw new E(1); } catch (E) { H.Move(); } } if ((m & 16) != 0) await Task.Yield(); H.Fail(v, m); return new D4(v); }
  [MethodImpl(MethodImplOptions.NoInlining)] public static D4 SD4(int v, int m) { H.Fail(v, m); return new D4(v); }
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<D4> XD4(int v, int m) { D4 x = new D4(v + 50); try { x = await GD4(v, m); } catch (E) { await Task.Yield(); H.Move(); throw; } finally { v++; } return x; }
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<R1> GR1(int v, int m) { if ((m & 1) != 0) await Task.Yield(); H.Move(); await H.Wait(m); if ((m & 8) != 0) { try { await Task.Yield(); throw new E(1); } catch (E) { H.Move(); } } if ((m & 16) != 0) await Task.Yield(); H.Fail(v, m); return new R1(v); }
  [MethodImpl(MethodImplOptions.NoInlining)] public static R1 SR1(int v, int m) { H.Fail(v, m); return new R1(v); }
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<R1> XR1(int v, int m) { R1 x = new R1(v + 50); try { x = await GR1(v, m); } catch (E) { await Task.Yield(); H.Move(); throw; } finally { v++; } return x; }
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<R2> GR2(int v, int m) { if ((m & 1) != 0) await Task.Yield(); H.Move(); await H.Wait(m); if ((m & 8) != 0) { try { await Task.Yield(); throw new E(1); } catch (E) { H.Move(); } } if ((m & 16) != 0) await Task.Yield(); H.Fail(v, m); return new R2(v); }
  [MethodImpl(MethodImplOptions.NoInlining)] public static R2 SR2(int v, int m) { H.Fail(v, m); return new R2(v); }
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<R2> XR2(int v, int m) { R2 x = new R2(v + 50); try { x = await GR2(v, m); } catch (E) { await Task.Yield(); H.Move(); throw; } finally { v++; } return x; }
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<R3> GR3(int v, int m) { if ((m & 1) != 0) await Task.Yield(); H.Move(); await H.Wait(m); if ((m & 8) != 0) { try { await Task.Yield(); throw new E(1); } catch (E) { H.Move(); } } if ((m & 16) != 0) await Task.Yield(); H.Fail(v, m); return new R3(v); }
  [MethodImpl(MethodImplOptions.NoInlining)] public static R3 SR3(int v, int m) { H.Fail(v, m); return new R3(v); }
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<R3> XR3(int v, int m) { R3 x = new R3(v + 50); try { x = await GR3(v, m); } catch (E) { await Task.Yield(); H.Move(); throw; } finally { v++; } return x; }
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<RI> GRI(int v, int m) { if ((m & 1) != 0) await Task.Yield(); H.Move(); await H.Wait(m); if ((m & 8) != 0) { try { await Task.Yield(); throw new E(1); } catch (E) { H.Move(); } } if ((m & 16) != 0) await Task.Yield(); H.Fail(v, m); return new RI(v); }
  [MethodImpl(MethodImplOptions.NoInlining)] public static RI SRI(int v, int m) { H.Fail(v, m); return new RI(v); }
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<RI> XRI(int v, int m) { RI x = new RI(v + 50); try { x = await GRI(v, m); } catch (E) { await Task.Yield(); H.Move(); throw; } finally { v++; } return x; }
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<IR> GIR(int v, int m) { if ((m & 1) != 0) await Task.Yield(); H.Move(); await H.Wait(m); if ((m & 8) != 0) { try { await Task.Yield(); throw new E(1); } catch (E) { H.Move(); } } if ((m & 16) != 0) await Task.Yield(); H.Fail(v, m); return new IR(v); }
  [MethodImpl(MethodImplOptions.NoInlining)] public static IR SIR(int v, int m) { H.Fail(v, m); return new IR(v); }
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<IR> XIR(int v, int m) { IR x = new IR(v + 50); try { x = await GIR(v, m); } catch (E) { await Task.Yield(); H.Move(); throw; } finally { v++; } return x; }
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<R5> GR5(int v, int m) { if ((m & 1) != 0) await Task.Yield(); H.Move(); await H.Wait(m); if ((m & 8) != 0) { try { await Task.Yield(); throw new E(1); } catch (E) { H.Move(); } } if ((m & 16) != 0) await Task.Yield(); H.Fail(v, m); return new R5(v); }
  [MethodImpl(MethodImplOptions.NoInlining)] public static R5 SR5(int v, int m) { H.Fail(v, m); return new R5(v); }
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<R5> XR5(int v, int m) { R5 x = new R5(v + 50); try { x = await GR5(v, m); } catch (E) { await Task.Yield(); H.Move(); throw; } finally { v++; } return x; }
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<X> Gen<X>(X x, int v, int m) { if ((m & 1) != 0) await Task.Yield(); H.Move(); await H.Wait(m); if ((m & 8) != 0) { try { await Task.Yield(); throw new E(1); } catch (E) { H.Move(); } } if ((m & 16) != 0) await Task.Yield(); H.Fail(v, m); return x; }
}
