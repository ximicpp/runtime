// For dotnet/runtime#139854: two catch clauses of the same try, the first one throws. No line may contain WRONG.
using System; using System.Runtime.CompilerServices;
#pragma warning disable
static class Sib { const MethodImplOptions NI = MethodImplOptions.NoInlining; static string s; static int z;
 [MethodImpl(NI)] static void T(int x) { if (x == 0) throw new InvalidOperationException(); } [MethodImpl(NI)] static void N() {} 
 [MethodImpl(NI)] static void A1() { try { T(0); } catch (InvalidOperationException) { s += "1"; T(0); } catch (Exception) { s += "WRONG"; } }
 [MethodImpl(NI)] static void A2() { try { try { T(0); } finally { s += "f"; } } catch (InvalidOperationException) { s += "1"; T(0); } catch (Exception) { s += "WRONG"; } }
 [MethodImpl(NI)] static void A3() { try { try { T(0); } finally { s += "f"; } N(); } catch (InvalidOperationException) { s += "1"; T(0); N(); } catch (Exception) { s += "WRONG"; } }
 [MethodImpl(NI)] static void A4() { try { try { T(0); } finally { s += "f"; } } catch (InvalidOperationException) { s += "1"; throw; } catch (Exception) { s += "WRONG"; } }
 [MethodImpl(NI)] static void A5() { try { try { T(0); } finally { s += "f"; } } catch (InvalidOperationException) { s += "1"; throw new Exception("x"); } catch (Exception) { s += "WRONG"; } }
 [MethodImpl(NI)] static void A6() { try { try { T(0); } finally { s += "f"; } } catch (InvalidOperationException) { s += "1"; z = 1 / z; } catch (Exception) { s += "WRONG"; } }
 [MethodImpl(NI)] static void A7() { try { try { T(0); } catch (ArgumentException) { s += "a"; } } catch (InvalidOperationException) { s += "1"; T(0); } catch (Exception) { s += "WRONG"; } }
 [MethodImpl(NI)] static void A8() { try { T(0); } catch (InvalidOperationException) { s += "1"; try { T(0); } finally { s += "g"; } } catch (Exception) { s += "WRONG"; } finally { s += "h"; } }
 [MethodImpl(NI)] static void A9() { try { try { T(0); } finally { s += "f"; } } catch (InvalidOperationException) when (z == 0) { s += "1"; T(0); } catch (Exception) { s += "WRONG"; } }
 [MethodImpl(NI)] static void B1() { try { T(0); } catch (ArgumentException) { s += "WRONG"; } catch (InvalidOperationException) { s += "1"; T(0); } catch (Exception) { s += "WRONG"; } }
 [MethodImpl(NI)] static void B2() { try { try { try { T(0); } finally { s += "f"; } } catch (InvalidOperationException) { s += "1"; T(0); } catch (Exception) { s += "WRONG"; } } catch (Exception e) { s += "c"; } finally { s += "d"; } }
 [MethodImpl(NI)] static void B3() { try { T(0); } catch (InvalidOperationException) { s += "1"; T(0); } catch (Exception) { s += "WRONG"; try { N(); } finally { N(); } } }
 static void R(string n, Action a) { s = ""; z = 0; try { a(); s += ".ret"; } catch (Exception e) { s += "." + e.GetType().Name; } Console.WriteLine(n + " " + s); }
 static void Main() { R("A1", A1); R("A2", A2); R("A3", A3); R("A4", A4); R("A5", A5); R("A6", A6); R("A7", A7); R("A8", A8); R("A9", A9); R("B1", B1); R("B2", B2); R("B3", B3); } }
