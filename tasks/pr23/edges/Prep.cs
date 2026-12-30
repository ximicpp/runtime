using System; using System.IO; using System.Runtime.CompilerServices; using System.Collections.Generic; using System.Runtime.InteropServices;
// Methods that can't be prepared for other reasons than bad IL
static class P { const MethodImplOptions NI = MethodImplOptions.NoInlining; static string log; static int g; static object o;
 [DllImport("libc")] static extern void Marsh(object[,] x); [DllImport("libc")] static extern void MarshG(List<int> x); [DllImport("libc")] [return: MarshalAs(UnmanagedType.LPArray)] static extern int MarshR(int k);
 [MethodImpl(MethodImplOptions.InternalCall)] static extern void ICall(); static extern void NoImpl();
 [StructLayout(LayoutKind.Explicit)] struct Ov { [FieldOffset(0)] public object a; [FieldOffset(0)] public int b; } [MethodImpl(NI)] static void Ovl() { Ov v = default; v.b = 4; g = v.b; }
 class Base<T> where T : struct { } [MethodImpl(NI)] static void ModM() { MM.M(); }
 interface ISt { static abstract void S(); } [MethodImpl(NI)] static void Abs<T>() where T : ISt { T.S(); }
 [MethodImpl(NI)] static void X(string s, Exception e) { log += s + ":" + e.GetType().Name + " "; }
 [MethodImpl(NI)] static void N() { }
 [MethodImpl(NI)] static void Marsh_a() { try { Marsh(null); } catch (Exception e) { X("caught", e); } }
 [MethodImpl(NI)] static void Marsh_b() { try { g++; Marsh(null); } catch (FileNotFoundException e) { X("WRONG", e); } catch (Exception e) { X("caught", e); } finally { log += "f "; } }
 [MethodImpl(NI)] static void Marsh_c() { Marsh(null); try { N(); } catch (Exception e) { X("WRONG", e); } }
 [MethodImpl(NI)] static bool Marsh_d() { try { Marsh(null); return true; } catch { return false; } }
 [MethodImpl(NI)] static void MarshG_a() { try { MarshG(null); } catch (Exception e) { X("caught", e); } }
 [MethodImpl(NI)] static void MarshG_b() { try { g++; MarshG(null); } catch (FileNotFoundException e) { X("WRONG", e); } catch (Exception e) { X("caught", e); } finally { log += "f "; } }
 [MethodImpl(NI)] static void MarshG_c() { MarshG(null); try { N(); } catch (Exception e) { X("WRONG", e); } }
 [MethodImpl(NI)] static bool MarshG_d() { try { MarshG(null); return true; } catch { return false; } }
 [MethodImpl(NI)] static void MarshR_a() { try { MarshR(1); } catch (Exception e) { X("caught", e); } }
 [MethodImpl(NI)] static void MarshR_b() { try { g++; MarshR(1); } catch (FileNotFoundException e) { X("WRONG", e); } catch (Exception e) { X("caught", e); } finally { log += "f "; } }
 [MethodImpl(NI)] static void MarshR_c() { MarshR(1); try { N(); } catch (Exception e) { X("WRONG", e); } }
 [MethodImpl(NI)] static bool MarshR_d() { try { MarshR(1); return true; } catch { return false; } }
 [MethodImpl(NI)] static void ICall_a() { try { ICall(); } catch (Exception e) { X("caught", e); } }
 [MethodImpl(NI)] static void ICall_b() { try { g++; ICall(); } catch (FileNotFoundException e) { X("WRONG", e); } catch (Exception e) { X("caught", e); } finally { log += "f "; } }
 [MethodImpl(NI)] static void ICall_c() { ICall(); try { N(); } catch (Exception e) { X("WRONG", e); } }
 [MethodImpl(NI)] static bool ICall_d() { try { ICall(); return true; } catch { return false; } }
 [MethodImpl(NI)] static void NoImpl_a() { try { NoImpl(); } catch (Exception e) { X("caught", e); } }
 [MethodImpl(NI)] static void NoImpl_b() { try { g++; NoImpl(); } catch (FileNotFoundException e) { X("WRONG", e); } catch (Exception e) { X("caught", e); } finally { log += "f "; } }
 [MethodImpl(NI)] static void NoImpl_c() { NoImpl(); try { N(); } catch (Exception e) { X("WRONG", e); } }
 [MethodImpl(NI)] static bool NoImpl_d() { try { NoImpl(); return true; } catch { return false; } }
 [MethodImpl(NI)] static void Ovl_a() { try { Ovl(); } catch (Exception e) { X("caught", e); } }
 [MethodImpl(NI)] static void Ovl_b() { try { g++; Ovl(); } catch (FileNotFoundException e) { X("WRONG", e); } catch (Exception e) { X("caught", e); } finally { log += "f "; } }
 [MethodImpl(NI)] static void Ovl_c() { Ovl(); try { N(); } catch (Exception e) { X("WRONG", e); } }
 [MethodImpl(NI)] static bool Ovl_d() { try { Ovl(); return true; } catch { return false; } }
 [MethodImpl(NI)] static void ModM_a() { try { MM.M(); } catch (Exception e) { X("caught", e); } }
 [MethodImpl(NI)] static void ModM_b() { try { g++; MM.M(); } catch (FileNotFoundException e) { X("WRONG", e); } catch (Exception e) { X("caught", e); } finally { log += "f "; } }
 [MethodImpl(NI)] static void ModM_c() { MM.M(); try { N(); } catch (Exception e) { X("WRONG", e); } }
 [MethodImpl(NI)] static bool ModM_d() { try { MM.M(); return true; } catch { return false; } }
 [MethodImpl(NI)] static void ModN_a() { try { new MM(); } catch (Exception e) { X("caught", e); } }
 [MethodImpl(NI)] static void ModN_b() { try { g++; new MM(); } catch (FileNotFoundException e) { X("WRONG", e); } catch (Exception e) { X("caught", e); } finally { log += "f "; } }
 [MethodImpl(NI)] static void ModN_c() { new MM(); try { N(); } catch (Exception e) { X("WRONG", e); } }
 [MethodImpl(NI)] static bool ModN_d() { try { new MM(); return true; } catch { return false; } }
 [MethodImpl(NI)] static void ModX_a() { try { MM.x = 3; } catch (Exception e) { X("caught", e); } }
 [MethodImpl(NI)] static void ModX_b() { try { g++; MM.x = 3; } catch (FileNotFoundException e) { X("WRONG", e); } catch (Exception e) { X("caught", e); } finally { log += "f "; } }
 [MethodImpl(NI)] static void ModX_c() { MM.x = 3; try { N(); } catch (Exception e) { X("WRONG", e); } }
 [MethodImpl(NI)] static bool ModX_d() { try { MM.x = 3; return true; } catch { return false; } }
 [MethodImpl(NI)] static void MarM_a() { try { ((Action<object[,]>)Marsh)(null); } catch (Exception e) { X("caught", e); } }
 [MethodImpl(NI)] static void MarM_b() { try { g++; ((Action<object[,]>)Marsh)(null); } catch (FileNotFoundException e) { X("WRONG", e); } catch (Exception e) { X("caught", e); } finally { log += "f "; } }
 [MethodImpl(NI)] static void MarM_c() { ((Action<object[,]>)Marsh)(null); try { N(); } catch (Exception e) { X("WRONG", e); } }
 [MethodImpl(NI)] static bool MarM_d() { try { ((Action<object[,]>)Marsh)(null); return true; } catch { return false; } }
 static void R(string n, Action a) { log = ""; try { a(); } catch (Exception e) { X("OUT", e); } Console.WriteLine(n + ": " + log); }
 static int Main() {
  R("Marsh a", Marsh_a); R("Marsh b", Marsh_b); R("Marsh c", Marsh_c); R("Marsh d", () => log += Marsh_d());
  R("MarshG a", MarshG_a); R("MarshG b", MarshG_b); R("MarshG c", MarshG_c); R("MarshG d", () => log += MarshG_d());
  R("MarshR a", MarshR_a); R("MarshR b", MarshR_b); R("MarshR c", MarshR_c); R("MarshR d", () => log += MarshR_d());
  R("ICall a", ICall_a); R("ICall b", ICall_b); R("ICall c", ICall_c); R("ICall d", () => log += ICall_d());
  R("NoImpl a", NoImpl_a); R("NoImpl b", NoImpl_b); R("NoImpl c", NoImpl_c); R("NoImpl d", () => log += NoImpl_d());
  R("Ovl a", Ovl_a); R("Ovl b", Ovl_b); R("Ovl c", Ovl_c); R("Ovl d", () => log += Ovl_d());
  R("ModM a", ModM_a); R("ModM b", ModM_b); R("ModM c", ModM_c); R("ModM d", () => log += ModM_d());
  R("ModN a", ModN_a); R("ModN b", ModN_b); R("ModN c", ModN_c); R("ModN d", () => log += ModN_d());
  R("ModX a", ModX_a); R("ModX b", ModX_b); R("ModX c", ModX_c); R("ModX d", () => log += ModX_d());
  R("MarM a", MarM_a); R("MarM b", MarM_b); R("MarM c", MarM_c); R("MarM d", () => log += MarM_d());
  return 100; } }
