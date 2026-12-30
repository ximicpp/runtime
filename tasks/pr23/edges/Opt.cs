using System; using System.IO; using System.Runtime.CompilerServices; using System.Collections.Generic; using System.Threading.Tasks;
// The usual way to use an optional DLL: call a method that uses it inside try/catch. Miss.dll doesn't exist when the program runs.
static class P { const MethodImplOptions NI = MethodImplOptions.NoInlining; static string log; static int g; static object o;
 [MethodImpl(NI)] static void New() { new MissC().M(); }
 [MethodImpl(NI)] static void Loc() { MissV v = default; v.a = 3; g = v.a; }
 [MethodImpl(NI)] static void Fld() { g = MissC.S; }
 [MethodImpl(NI)] static void Arr() { o = new MissV[3]; }
 [MethodImpl(NI)] static void Gen() { o = new List<MissV>(); }
 [MethodImpl(NI)] static void Typ() { o = typeof(MissC); }
 [MethodImpl(NI)] static void Cat() { try { g++; } catch (Exception e) when (e is Exception) { MissC c = new(); c.M(); } }
 [MethodImpl(NI)] static void Lam() { Action a = () => new MissC().M(); a(); }
 [MethodImpl(NI)] static void Par(MissV v) { g = v.a; }  [MethodImpl(NI)] static void ParC() { Par(default); }
 [MethodImpl(NI)] static MissV Ret() => default;  [MethodImpl(NI)] static void RetC() { Ret(); }
 [MethodImpl(NI)] static void Big(int k) { MissV v = new MissV { a = k }; Span<MissV> s = stackalloc MissV[2]; s[k] = v; g = s[1].a; }
 [MethodImpl(NI)] static void BigC() { Big(1); }
 class D : MissC { } [MethodImpl(NI)] static void Der() { o = new D(); }
 class H { public MissV v; public static int x = 4; [MethodImpl(NI)] public static void M() { g++; } [MethodImpl(NI)] public void I() { g++; } } [MethodImpl(NI)] static void Hol() { H.M(); }
 class W<T> { public T t; public static void S() { o = new W<T>(); } } [MethodImpl(NI)] static void Wr() { W<MissV>.S(); }
 [MethodImpl(NI)] static void X(string s, Exception e) { log += s + ":" + e.GetType().Name + " "; }
 [MethodImpl(NI)] static void N() { }
 static int bad;
 [MethodImpl(NI)] static void New_a() { try { New(); } catch (Exception e) { X("caught", e); } }
 [MethodImpl(NI)] static void New_b() { try { g++; New(); } catch (FileNotFoundException e) { X("caught", e); } catch (TypeLoadException e) { X("caught", e); } finally { log += "f "; } }
 [MethodImpl(NI)] static void New_c() { New(); try { N(); } catch (Exception e) { X("WRONG", e); } }
 [MethodImpl(NI)] static bool New_d() { try { New(); return true; } catch { return false; } }
 [MethodImpl(NI)] static void Loc_a() { try { Loc(); } catch (Exception e) { X("caught", e); } }
 [MethodImpl(NI)] static void Loc_b() { try { g++; Loc(); } catch (FileNotFoundException e) { X("caught", e); } catch (TypeLoadException e) { X("caught", e); } finally { log += "f "; } }
 [MethodImpl(NI)] static void Loc_c() { Loc(); try { N(); } catch (Exception e) { X("WRONG", e); } }
 [MethodImpl(NI)] static bool Loc_d() { try { Loc(); return true; } catch { return false; } }
 [MethodImpl(NI)] static void Fld_a() { try { Fld(); } catch (Exception e) { X("caught", e); } }
 [MethodImpl(NI)] static void Fld_b() { try { g++; Fld(); } catch (FileNotFoundException e) { X("caught", e); } catch (TypeLoadException e) { X("caught", e); } finally { log += "f "; } }
 [MethodImpl(NI)] static void Fld_c() { Fld(); try { N(); } catch (Exception e) { X("WRONG", e); } }
 [MethodImpl(NI)] static bool Fld_d() { try { Fld(); return true; } catch { return false; } }
 [MethodImpl(NI)] static void Arr_a() { try { Arr(); } catch (Exception e) { X("caught", e); } }
 [MethodImpl(NI)] static void Arr_b() { try { g++; Arr(); } catch (FileNotFoundException e) { X("caught", e); } catch (TypeLoadException e) { X("caught", e); } finally { log += "f "; } }
 [MethodImpl(NI)] static void Arr_c() { Arr(); try { N(); } catch (Exception e) { X("WRONG", e); } }
 [MethodImpl(NI)] static bool Arr_d() { try { Arr(); return true; } catch { return false; } }
 [MethodImpl(NI)] static void Gen_a() { try { Gen(); } catch (Exception e) { X("caught", e); } }
 [MethodImpl(NI)] static void Gen_b() { try { g++; Gen(); } catch (FileNotFoundException e) { X("caught", e); } catch (TypeLoadException e) { X("caught", e); } finally { log += "f "; } }
 [MethodImpl(NI)] static void Gen_c() { Gen(); try { N(); } catch (Exception e) { X("WRONG", e); } }
 [MethodImpl(NI)] static bool Gen_d() { try { Gen(); return true; } catch { return false; } }
 [MethodImpl(NI)] static void Typ_a() { try { Typ(); } catch (Exception e) { X("caught", e); } }
 [MethodImpl(NI)] static void Typ_b() { try { g++; Typ(); } catch (FileNotFoundException e) { X("caught", e); } catch (TypeLoadException e) { X("caught", e); } finally { log += "f "; } }
 [MethodImpl(NI)] static void Typ_c() { Typ(); try { N(); } catch (Exception e) { X("WRONG", e); } }
 [MethodImpl(NI)] static bool Typ_d() { try { Typ(); return true; } catch { return false; } }
 [MethodImpl(NI)] static void Cat_a() { try { Cat(); } catch (Exception e) { X("caught", e); } }
 [MethodImpl(NI)] static void Cat_b() { try { g++; Cat(); } catch (FileNotFoundException e) { X("caught", e); } catch (TypeLoadException e) { X("caught", e); } finally { log += "f "; } }
 [MethodImpl(NI)] static void Cat_c() { Cat(); try { N(); } catch (Exception e) { X("WRONG", e); } }
 [MethodImpl(NI)] static bool Cat_d() { try { Cat(); return true; } catch { return false; } }
 [MethodImpl(NI)] static void Lam_a() { try { Lam(); } catch (Exception e) { X("caught", e); } }
 [MethodImpl(NI)] static void Lam_b() { try { g++; Lam(); } catch (FileNotFoundException e) { X("caught", e); } catch (TypeLoadException e) { X("caught", e); } finally { log += "f "; } }
 [MethodImpl(NI)] static void Lam_c() { Lam(); try { N(); } catch (Exception e) { X("WRONG", e); } }
 [MethodImpl(NI)] static bool Lam_d() { try { Lam(); return true; } catch { return false; } }
 [MethodImpl(NI)] static void ParC_a() { try { ParC(); } catch (Exception e) { X("caught", e); } }
 [MethodImpl(NI)] static void ParC_b() { try { g++; ParC(); } catch (FileNotFoundException e) { X("caught", e); } catch (TypeLoadException e) { X("caught", e); } finally { log += "f "; } }
 [MethodImpl(NI)] static void ParC_c() { ParC(); try { N(); } catch (Exception e) { X("WRONG", e); } }
 [MethodImpl(NI)] static bool ParC_d() { try { ParC(); return true; } catch { return false; } }
 [MethodImpl(NI)] static void RetC_a() { try { RetC(); } catch (Exception e) { X("caught", e); } }
 [MethodImpl(NI)] static void RetC_b() { try { g++; RetC(); } catch (FileNotFoundException e) { X("caught", e); } catch (TypeLoadException e) { X("caught", e); } finally { log += "f "; } }
 [MethodImpl(NI)] static void RetC_c() { RetC(); try { N(); } catch (Exception e) { X("WRONG", e); } }
 [MethodImpl(NI)] static bool RetC_d() { try { RetC(); return true; } catch { return false; } }
 [MethodImpl(NI)] static void BigC_a() { try { BigC(); } catch (Exception e) { X("caught", e); } }
 [MethodImpl(NI)] static void BigC_b() { try { g++; BigC(); } catch (FileNotFoundException e) { X("caught", e); } catch (TypeLoadException e) { X("caught", e); } finally { log += "f "; } }
 [MethodImpl(NI)] static void BigC_c() { BigC(); try { N(); } catch (Exception e) { X("WRONG", e); } }
 [MethodImpl(NI)] static bool BigC_d() { try { BigC(); return true; } catch { return false; } }
 [MethodImpl(NI)] static void Der_a() { try { Der(); } catch (Exception e) { X("caught", e); } }
 [MethodImpl(NI)] static void Der_b() { try { g++; Der(); } catch (FileNotFoundException e) { X("caught", e); } catch (TypeLoadException e) { X("caught", e); } finally { log += "f "; } }
 [MethodImpl(NI)] static void Der_c() { Der(); try { N(); } catch (Exception e) { X("WRONG", e); } }
 [MethodImpl(NI)] static bool Der_d() { try { Der(); return true; } catch { return false; } }
 [MethodImpl(NI)] static void Hol_a() { try { Hol(); } catch (Exception e) { X("caught", e); } }
 [MethodImpl(NI)] static void Hol_b() { try { g++; Hol(); } catch (FileNotFoundException e) { X("caught", e); } catch (TypeLoadException e) { X("caught", e); } finally { log += "f "; } }
 [MethodImpl(NI)] static void Hol_c() { Hol(); try { N(); } catch (Exception e) { X("WRONG", e); } }
 [MethodImpl(NI)] static bool Hol_d() { try { Hol(); return true; } catch { return false; } }
 [MethodImpl(NI)] static void Wr_a() { try { Wr(); } catch (Exception e) { X("caught", e); } }
 [MethodImpl(NI)] static void Wr_b() { try { g++; Wr(); } catch (FileNotFoundException e) { X("caught", e); } catch (TypeLoadException e) { X("caught", e); } finally { log += "f "; } }
 [MethodImpl(NI)] static void Wr_c() { Wr(); try { N(); } catch (Exception e) { X("WRONG", e); } }
 [MethodImpl(NI)] static bool Wr_d() { try { Wr(); return true; } catch { return false; } }
 static void R(string n, Action a) { log = ""; try { a(); } catch (Exception e) { X("OUT", e); } Console.WriteLine(n + ": " + log); }
 static int Main() {
  R("New a", New_a); R("New b", New_b); R("New c", New_c); R("New d", () => log += New_d());
  R("Loc a", Loc_a); R("Loc b", Loc_b); R("Loc c", Loc_c); R("Loc d", () => log += Loc_d());
  R("Fld a", Fld_a); R("Fld b", Fld_b); R("Fld c", Fld_c); R("Fld d", () => log += Fld_d());
  R("Arr a", Arr_a); R("Arr b", Arr_b); R("Arr c", Arr_c); R("Arr d", () => log += Arr_d());
  R("Gen a", Gen_a); R("Gen b", Gen_b); R("Gen c", Gen_c); R("Gen d", () => log += Gen_d());
  R("Typ a", Typ_a); R("Typ b", Typ_b); R("Typ c", Typ_c); R("Typ d", () => log += Typ_d());
  R("Cat a", Cat_a); R("Cat b", Cat_b); R("Cat c", Cat_c); R("Cat d", () => log += Cat_d());
  R("Lam a", Lam_a); R("Lam b", Lam_b); R("Lam c", Lam_c); R("Lam d", () => log += Lam_d());
  R("ParC a", ParC_a); R("ParC b", ParC_b); R("ParC c", ParC_c); R("ParC d", () => log += ParC_d());
  R("RetC a", RetC_a); R("RetC b", RetC_b); R("RetC c", RetC_c); R("RetC d", () => log += RetC_d());
  R("BigC a", BigC_a); R("BigC b", BigC_b); R("BigC c", BigC_c); R("BigC d", () => log += BigC_d());
  R("Der a", Der_a); R("Der b", Der_b); R("Der c", Der_c); R("Der d", () => log += Der_d());
  R("Hol a", Hol_a); R("Hol b", Hol_b); R("Hol c", Hol_c); R("Hol d", () => log += Hol_d());
  R("Wr a", Wr_a); R("Wr b", Wr_b); R("Wr c", Wr_c); R("Wr d", () => log += Wr_d());
  return 100; } }
