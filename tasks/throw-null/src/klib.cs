using System; using System.Runtime.CompilerServices;
public static class K { public static bool s_throw = true; const MethodImplOptions N=MethodImplOptions.NoInlining;
 [MethodImpl(N)] public static void ThrowNull(Exception e){ if (s_throw) throw e; }
 [MethodImpl(N)] public static void ThrowNullConst(){ if (s_throw) throw null; }
 [MethodImpl(N)] public static void ThrowNullFinally(Exception e, int[] log){ try { throw e; } finally { log[0]++; } }
 [MethodImpl(N)] public static void ThrowNullNested(Exception e, int[] log){ try { ThrowNullFinally(e, log); } catch (InvalidOperationException) { log[1]++; } }
 [MethodImpl(N)] public static string ThrowNullCaughtHere(Exception e){ try { throw e; } catch (NullReferenceException x) { return x.GetType().Name; } }
 [MethodImpl(N)] public static void Rethrow(Exception e){ try { throw e; } catch (Exception) { throw; } }
 [MethodImpl(N)] public static void ThrowNullInCatch(Exception e, int[] log){ try { throw new InvalidOperationException(); } catch (InvalidOperationException) { log[2]++; throw e; } }
 [MethodImpl(N)] public static void CallsBack(Action f, int[] log){ try { f(); } finally { log[3]++; } }
 [MethodImpl(N)] public static T Generic<T>(Exception e){ if (s_throw) throw e; return default; } }
