// The runtime throws while it creates the call stub (test-only change of the VM: a method whose name begins with StubFail).
// Every kind of call at every kind of place around a protected region, three times each, first call and repeated.
using System; using System.Runtime.CompilerServices; using System.Runtime.InteropServices;
delegate int StubFailDelegate(int a, int b);
static unsafe class Q
{
    [MethodImpl(MethodImplOptions.NoInlining)] public static int StubFailCompiled(int a, int b) => throw new InvalidProgramException();
    [MethodImpl(MethodImplOptions.NoInlining)] public static void StubFailCompiledVoid(string s) => throw new InvalidProgramException();
}
class V { [MethodImpl(MethodImplOptions.NoInlining)] public virtual int StubFailVirtual(int a) => throw new InvalidProgramException(); }
static unsafe class P
{
    [MethodImpl(MethodImplOptions.NoInlining)] static int StubFailAbs(int a) => throw new InvalidProgramException();
    [MethodImpl(MethodImplOptions.NoInlining)] static long StubFailLabs(long a) => throw new InvalidProgramException();
    [MethodImpl(MethodImplOptions.NoInlining)] static void StubFailSrand(int a) => throw new InvalidProgramException();
    [MethodImpl(MethodImplOptions.NoInlining)] static void StubFailSrandNo(int a) => throw new InvalidProgramException();
    [MethodImpl(MethodImplOptions.NoInlining)] static int StubFailAbsErr(int a) => throw new InvalidProgramException();
    static int log; static V v = new V(); static StubFailDelegate dl = Q.StubFailCompiled, d2 = (StubFailDelegate)dl + Q.StubFailCompiled;
    [MethodImpl(MethodImplOptions.NoInlining)] static int srand_catch() { try { StubFailSrand(1); } catch (InvalidProgramException) { return 1; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int srand_finally() { try { StubFailSrand(1); } finally { log += 100; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int srand_fault() { bool ok = false; try { StubFailSrand(1); ok = true; } finally { if (!ok) log += 100; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int srand_filter() { try { StubFailSrand(1); } catch (Exception e) when (e is InvalidProgramException && log++ < 9) { return 3; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int srand_before() { StubFailSrand(1); try { log += 7; } catch (InvalidProgramException) { return 1; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int srand_after() { try { log += 7; } catch (InvalidProgramException) { return 1; } StubFailSrand(1); return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int srand_nested() { try { try { StubFailSrand(1); } finally { log += 10; } } catch (InvalidProgramException) { log += 1000; return 4; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int srand_nested2() { try { log += 1; try { StubFailSrand(1); } catch (NullReferenceException) { return 5; } } catch (InvalidProgramException) { return 6; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int srand_incatch() { try { throw new Exception(); } catch (Exception) { try { StubFailSrand(1); } catch (InvalidProgramException) { return 7; } } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int srand_infinally() { try { log += 1; } finally { try { StubFailSrand(1); } catch (InvalidProgramException) { log += 50; } } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int srand_loop() { int z = 0; for (int i = 0; i < 3; i++) { try { StubFailSrand(1); } catch (InvalidProgramException) { z += i + 1; } } return z; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int srand_last() { try { log++; } finally { log += 5; } StubFailSrand(1); return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int srand_adjacent() { try { StubFailSrand(1); } catch (InvalidProgramException) { log += 3; } try { log += 1; throw new InvalidProgramException(); } catch (InvalidProgramException) { log += 5; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int srand_thennull() { try { StubFailSrand(1); } catch (InvalidProgramException) { } string s = null; try { return s.Length; } catch (NullReferenceException) { return 8; } }
    [MethodImpl(MethodImplOptions.NoInlining)] static int srandno_catch() { try { StubFailSrandNo(1); } catch (InvalidProgramException) { return 1; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int srandno_finally() { try { StubFailSrandNo(1); } finally { log += 100; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int srandno_fault() { bool ok = false; try { StubFailSrandNo(1); ok = true; } finally { if (!ok) log += 100; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int srandno_filter() { try { StubFailSrandNo(1); } catch (Exception e) when (e is InvalidProgramException && log++ < 9) { return 3; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int srandno_before() { StubFailSrandNo(1); try { log += 7; } catch (InvalidProgramException) { return 1; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int srandno_after() { try { log += 7; } catch (InvalidProgramException) { return 1; } StubFailSrandNo(1); return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int srandno_nested() { try { try { StubFailSrandNo(1); } finally { log += 10; } } catch (InvalidProgramException) { log += 1000; return 4; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int srandno_nested2() { try { log += 1; try { StubFailSrandNo(1); } catch (NullReferenceException) { return 5; } } catch (InvalidProgramException) { return 6; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int srandno_incatch() { try { throw new Exception(); } catch (Exception) { try { StubFailSrandNo(1); } catch (InvalidProgramException) { return 7; } } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int srandno_infinally() { try { log += 1; } finally { try { StubFailSrandNo(1); } catch (InvalidProgramException) { log += 50; } } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int srandno_loop() { int z = 0; for (int i = 0; i < 3; i++) { try { StubFailSrandNo(1); } catch (InvalidProgramException) { z += i + 1; } } return z; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int srandno_last() { try { log++; } finally { log += 5; } StubFailSrandNo(1); return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int srandno_adjacent() { try { StubFailSrandNo(1); } catch (InvalidProgramException) { log += 3; } try { log += 1; throw new InvalidProgramException(); } catch (InvalidProgramException) { log += 5; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int srandno_thennull() { try { StubFailSrandNo(1); } catch (InvalidProgramException) { } string s = null; try { return s.Length; } catch (NullReferenceException) { return 8; } }
    [MethodImpl(MethodImplOptions.NoInlining)] static int cvoid_catch() { try { Q.StubFailCompiledVoid("a"); } catch (InvalidProgramException) { return 1; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int cvoid_finally() { try { Q.StubFailCompiledVoid("a"); } finally { log += 100; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int cvoid_fault() { bool ok = false; try { Q.StubFailCompiledVoid("a"); ok = true; } finally { if (!ok) log += 100; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int cvoid_filter() { try { Q.StubFailCompiledVoid("a"); } catch (Exception e) when (e is InvalidProgramException && log++ < 9) { return 3; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int cvoid_before() { Q.StubFailCompiledVoid("a"); try { log += 7; } catch (InvalidProgramException) { return 1; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int cvoid_after() { try { log += 7; } catch (InvalidProgramException) { return 1; } Q.StubFailCompiledVoid("a"); return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int cvoid_nested() { try { try { Q.StubFailCompiledVoid("a"); } finally { log += 10; } } catch (InvalidProgramException) { log += 1000; return 4; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int cvoid_nested2() { try { log += 1; try { Q.StubFailCompiledVoid("a"); } catch (NullReferenceException) { return 5; } } catch (InvalidProgramException) { return 6; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int cvoid_incatch() { try { throw new Exception(); } catch (Exception) { try { Q.StubFailCompiledVoid("a"); } catch (InvalidProgramException) { return 7; } } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int cvoid_infinally() { try { log += 1; } finally { try { Q.StubFailCompiledVoid("a"); } catch (InvalidProgramException) { log += 50; } } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int cvoid_loop() { int z = 0; for (int i = 0; i < 3; i++) { try { Q.StubFailCompiledVoid("a"); } catch (InvalidProgramException) { z += i + 1; } } return z; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int cvoid_last() { try { log++; } finally { log += 5; } Q.StubFailCompiledVoid("a"); return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int cvoid_adjacent() { try { Q.StubFailCompiledVoid("a"); } catch (InvalidProgramException) { log += 3; } try { log += 1; throw new InvalidProgramException(); } catch (InvalidProgramException) { log += 5; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int cvoid_thennull() { try { Q.StubFailCompiledVoid("a"); } catch (InvalidProgramException) { } string s = null; try { return s.Length; } catch (NullReferenceException) { return 8; } }
    [MethodImpl(MethodImplOptions.NoInlining)] static int abs_catch() { try { log += StubFailAbs(-5); } catch (InvalidProgramException) { return 1; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int abs_finally() { try { log += StubFailAbs(-5); } finally { log += 100; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int abs_fault() { bool ok = false; try { log += StubFailAbs(-5); ok = true; } finally { if (!ok) log += 100; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int abs_filter() { try { log += StubFailAbs(-5); } catch (Exception e) when (e is InvalidProgramException && log++ < 9) { return 3; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int abs_before() { log += StubFailAbs(-5); try { log += 7; } catch (InvalidProgramException) { return 1; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int abs_after() { try { log += 7; } catch (InvalidProgramException) { return 1; } log += StubFailAbs(-5); return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int abs_nested() { try { try { log += StubFailAbs(-5); } finally { log += 10; } } catch (InvalidProgramException) { log += 1000; return 4; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int abs_nested2() { try { log += 1; try { log += StubFailAbs(-5); } catch (NullReferenceException) { return 5; } } catch (InvalidProgramException) { return 6; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int abs_incatch() { try { throw new Exception(); } catch (Exception) { try { log += StubFailAbs(-5); } catch (InvalidProgramException) { return 7; } } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int abs_infinally() { try { log += 1; } finally { try { log += StubFailAbs(-5); } catch (InvalidProgramException) { log += 50; } } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int abs_loop() { int z = 0; for (int i = 0; i < 3; i++) { try { log += StubFailAbs(-5); } catch (InvalidProgramException) { z += i + 1; } } return z; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int abs_last() { try { log++; } finally { log += 5; } log += StubFailAbs(-5); return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int abs_adjacent() { try { log += StubFailAbs(-5); } catch (InvalidProgramException) { log += 3; } try { log += 1; throw new InvalidProgramException(); } catch (InvalidProgramException) { log += 5; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int abs_thennull() { try { log += StubFailAbs(-5); } catch (InvalidProgramException) { } string s = null; try { return s.Length; } catch (NullReferenceException) { return 8; } }
    [MethodImpl(MethodImplOptions.NoInlining)] static int labs_catch() { try { log += (int)StubFailLabs(-5); } catch (InvalidProgramException) { return 1; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int labs_finally() { try { log += (int)StubFailLabs(-5); } finally { log += 100; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int labs_fault() { bool ok = false; try { log += (int)StubFailLabs(-5); ok = true; } finally { if (!ok) log += 100; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int labs_filter() { try { log += (int)StubFailLabs(-5); } catch (Exception e) when (e is InvalidProgramException && log++ < 9) { return 3; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int labs_before() { log += (int)StubFailLabs(-5); try { log += 7; } catch (InvalidProgramException) { return 1; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int labs_after() { try { log += 7; } catch (InvalidProgramException) { return 1; } log += (int)StubFailLabs(-5); return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int labs_nested() { try { try { log += (int)StubFailLabs(-5); } finally { log += 10; } } catch (InvalidProgramException) { log += 1000; return 4; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int labs_nested2() { try { log += 1; try { log += (int)StubFailLabs(-5); } catch (NullReferenceException) { return 5; } } catch (InvalidProgramException) { return 6; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int labs_incatch() { try { throw new Exception(); } catch (Exception) { try { log += (int)StubFailLabs(-5); } catch (InvalidProgramException) { return 7; } } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int labs_infinally() { try { log += 1; } finally { try { log += (int)StubFailLabs(-5); } catch (InvalidProgramException) { log += 50; } } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int labs_loop() { int z = 0; for (int i = 0; i < 3; i++) { try { log += (int)StubFailLabs(-5); } catch (InvalidProgramException) { z += i + 1; } } return z; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int labs_last() { try { log++; } finally { log += 5; } log += (int)StubFailLabs(-5); return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int labs_adjacent() { try { log += (int)StubFailLabs(-5); } catch (InvalidProgramException) { log += 3; } try { log += 1; throw new InvalidProgramException(); } catch (InvalidProgramException) { log += 5; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int labs_thennull() { try { log += (int)StubFailLabs(-5); } catch (InvalidProgramException) { } string s = null; try { return s.Length; } catch (NullReferenceException) { return 8; } }
    [MethodImpl(MethodImplOptions.NoInlining)] static int abserr_catch() { try { log += StubFailAbsErr(-5); } catch (InvalidProgramException) { return 1; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int abserr_finally() { try { log += StubFailAbsErr(-5); } finally { log += 100; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int abserr_fault() { bool ok = false; try { log += StubFailAbsErr(-5); ok = true; } finally { if (!ok) log += 100; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int abserr_filter() { try { log += StubFailAbsErr(-5); } catch (Exception e) when (e is InvalidProgramException && log++ < 9) { return 3; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int abserr_before() { log += StubFailAbsErr(-5); try { log += 7; } catch (InvalidProgramException) { return 1; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int abserr_after() { try { log += 7; } catch (InvalidProgramException) { return 1; } log += StubFailAbsErr(-5); return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int abserr_nested() { try { try { log += StubFailAbsErr(-5); } finally { log += 10; } } catch (InvalidProgramException) { log += 1000; return 4; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int abserr_nested2() { try { log += 1; try { log += StubFailAbsErr(-5); } catch (NullReferenceException) { return 5; } } catch (InvalidProgramException) { return 6; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int abserr_incatch() { try { throw new Exception(); } catch (Exception) { try { log += StubFailAbsErr(-5); } catch (InvalidProgramException) { return 7; } } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int abserr_infinally() { try { log += 1; } finally { try { log += StubFailAbsErr(-5); } catch (InvalidProgramException) { log += 50; } } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int abserr_loop() { int z = 0; for (int i = 0; i < 3; i++) { try { log += StubFailAbsErr(-5); } catch (InvalidProgramException) { z += i + 1; } } return z; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int abserr_last() { try { log++; } finally { log += 5; } log += StubFailAbsErr(-5); return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int abserr_adjacent() { try { log += StubFailAbsErr(-5); } catch (InvalidProgramException) { log += 3; } try { log += 1; throw new InvalidProgramException(); } catch (InvalidProgramException) { log += 5; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int abserr_thennull() { try { log += StubFailAbsErr(-5); } catch (InvalidProgramException) { } string s = null; try { return s.Length; } catch (NullReferenceException) { return 8; } }
    [MethodImpl(MethodImplOptions.NoInlining)] static int comp_catch() { try { log += Q.StubFailCompiled(1, 2); } catch (InvalidProgramException) { return 1; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int comp_finally() { try { log += Q.StubFailCompiled(1, 2); } finally { log += 100; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int comp_fault() { bool ok = false; try { log += Q.StubFailCompiled(1, 2); ok = true; } finally { if (!ok) log += 100; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int comp_filter() { try { log += Q.StubFailCompiled(1, 2); } catch (Exception e) when (e is InvalidProgramException && log++ < 9) { return 3; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int comp_before() { log += Q.StubFailCompiled(1, 2); try { log += 7; } catch (InvalidProgramException) { return 1; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int comp_after() { try { log += 7; } catch (InvalidProgramException) { return 1; } log += Q.StubFailCompiled(1, 2); return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int comp_nested() { try { try { log += Q.StubFailCompiled(1, 2); } finally { log += 10; } } catch (InvalidProgramException) { log += 1000; return 4; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int comp_nested2() { try { log += 1; try { log += Q.StubFailCompiled(1, 2); } catch (NullReferenceException) { return 5; } } catch (InvalidProgramException) { return 6; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int comp_incatch() { try { throw new Exception(); } catch (Exception) { try { log += Q.StubFailCompiled(1, 2); } catch (InvalidProgramException) { return 7; } } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int comp_infinally() { try { log += 1; } finally { try { log += Q.StubFailCompiled(1, 2); } catch (InvalidProgramException) { log += 50; } } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int comp_loop() { int z = 0; for (int i = 0; i < 3; i++) { try { log += Q.StubFailCompiled(1, 2); } catch (InvalidProgramException) { z += i + 1; } } return z; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int comp_last() { try { log++; } finally { log += 5; } log += Q.StubFailCompiled(1, 2); return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int comp_adjacent() { try { log += Q.StubFailCompiled(1, 2); } catch (InvalidProgramException) { log += 3; } try { log += 1; throw new InvalidProgramException(); } catch (InvalidProgramException) { log += 5; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int comp_thennull() { try { log += Q.StubFailCompiled(1, 2); } catch (InvalidProgramException) { } string s = null; try { return s.Length; } catch (NullReferenceException) { return 8; } }
    [MethodImpl(MethodImplOptions.NoInlining)] static int virt_catch() { try { log += v.StubFailVirtual(3); } catch (InvalidProgramException) { return 1; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int virt_finally() { try { log += v.StubFailVirtual(3); } finally { log += 100; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int virt_fault() { bool ok = false; try { log += v.StubFailVirtual(3); ok = true; } finally { if (!ok) log += 100; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int virt_filter() { try { log += v.StubFailVirtual(3); } catch (Exception e) when (e is InvalidProgramException && log++ < 9) { return 3; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int virt_before() { log += v.StubFailVirtual(3); try { log += 7; } catch (InvalidProgramException) { return 1; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int virt_after() { try { log += 7; } catch (InvalidProgramException) { return 1; } log += v.StubFailVirtual(3); return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int virt_nested() { try { try { log += v.StubFailVirtual(3); } finally { log += 10; } } catch (InvalidProgramException) { log += 1000; return 4; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int virt_nested2() { try { log += 1; try { log += v.StubFailVirtual(3); } catch (NullReferenceException) { return 5; } } catch (InvalidProgramException) { return 6; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int virt_incatch() { try { throw new Exception(); } catch (Exception) { try { log += v.StubFailVirtual(3); } catch (InvalidProgramException) { return 7; } } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int virt_infinally() { try { log += 1; } finally { try { log += v.StubFailVirtual(3); } catch (InvalidProgramException) { log += 50; } } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int virt_loop() { int z = 0; for (int i = 0; i < 3; i++) { try { log += v.StubFailVirtual(3); } catch (InvalidProgramException) { z += i + 1; } } return z; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int virt_last() { try { log++; } finally { log += 5; } log += v.StubFailVirtual(3); return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int virt_adjacent() { try { log += v.StubFailVirtual(3); } catch (InvalidProgramException) { log += 3; } try { log += 1; throw new InvalidProgramException(); } catch (InvalidProgramException) { log += 5; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int virt_thennull() { try { log += v.StubFailVirtual(3); } catch (InvalidProgramException) { } string s = null; try { return s.Length; } catch (NullReferenceException) { return 8; } }
    [MethodImpl(MethodImplOptions.NoInlining)] static int del_catch() { try { dl(1, 2); } catch (InvalidProgramException) { return 1; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int del_finally() { try { dl(1, 2); } finally { log += 100; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int del_fault() { bool ok = false; try { dl(1, 2); ok = true; } finally { if (!ok) log += 100; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int del_filter() { try { dl(1, 2); } catch (Exception e) when (e is InvalidProgramException && log++ < 9) { return 3; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int del_before() { dl(1, 2); try { log += 7; } catch (InvalidProgramException) { return 1; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int del_after() { try { log += 7; } catch (InvalidProgramException) { return 1; } dl(1, 2); return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int del_nested() { try { try { dl(1, 2); } finally { log += 10; } } catch (InvalidProgramException) { log += 1000; return 4; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int del_nested2() { try { log += 1; try { dl(1, 2); } catch (NullReferenceException) { return 5; } } catch (InvalidProgramException) { return 6; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int del_incatch() { try { throw new Exception(); } catch (Exception) { try { dl(1, 2); } catch (InvalidProgramException) { return 7; } } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int del_infinally() { try { log += 1; } finally { try { dl(1, 2); } catch (InvalidProgramException) { log += 50; } } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int del_loop() { int z = 0; for (int i = 0; i < 3; i++) { try { dl(1, 2); } catch (InvalidProgramException) { z += i + 1; } } return z; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int del_last() { try { log++; } finally { log += 5; } dl(1, 2); return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int del_adjacent() { try { dl(1, 2); } catch (InvalidProgramException) { log += 3; } try { log += 1; throw new InvalidProgramException(); } catch (InvalidProgramException) { log += 5; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int del_thennull() { try { dl(1, 2); } catch (InvalidProgramException) { } string s = null; try { return s.Length; } catch (NullReferenceException) { return 8; } }
    [MethodImpl(MethodImplOptions.NoInlining)] static int multi_catch() { try { d2(1, 2); } catch (InvalidProgramException) { return 1; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int multi_finally() { try { d2(1, 2); } finally { log += 100; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int multi_fault() { bool ok = false; try { d2(1, 2); ok = true; } finally { if (!ok) log += 100; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int multi_filter() { try { d2(1, 2); } catch (Exception e) when (e is InvalidProgramException && log++ < 9) { return 3; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int multi_before() { d2(1, 2); try { log += 7; } catch (InvalidProgramException) { return 1; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int multi_after() { try { log += 7; } catch (InvalidProgramException) { return 1; } d2(1, 2); return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int multi_nested() { try { try { d2(1, 2); } finally { log += 10; } } catch (InvalidProgramException) { log += 1000; return 4; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int multi_nested2() { try { log += 1; try { d2(1, 2); } catch (NullReferenceException) { return 5; } } catch (InvalidProgramException) { return 6; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int multi_incatch() { try { throw new Exception(); } catch (Exception) { try { d2(1, 2); } catch (InvalidProgramException) { return 7; } } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int multi_infinally() { try { log += 1; } finally { try { d2(1, 2); } catch (InvalidProgramException) { log += 50; } } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int multi_loop() { int z = 0; for (int i = 0; i < 3; i++) { try { d2(1, 2); } catch (InvalidProgramException) { z += i + 1; } } return z; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int multi_last() { try { log++; } finally { log += 5; } d2(1, 2); return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int multi_adjacent() { try { d2(1, 2); } catch (InvalidProgramException) { log += 3; } try { log += 1; throw new InvalidProgramException(); } catch (InvalidProgramException) { log += 5; } return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int multi_thennull() { try { d2(1, 2); } catch (InvalidProgramException) { } string s = null; try { return s.Length; } catch (NullReferenceException) { return 8; } }
    static int R(string n, Func<int> f) { int bad = 0; for (int i = 0; i < 3; i++) { log = 0; string s; try { s = f().ToString(); } catch (InvalidProgramException) { s = "outside"; } catch (Exception e) { s = e.GetType().Name; } Console.WriteLine($"{n} {i} {s} {log}"); } return bad; }
    static int Main() {
        R("srand_catch", srand_catch);
        R("srand_finally", srand_finally);
        R("srand_fault", srand_fault);
        R("srand_filter", srand_filter);
        R("srand_before", srand_before);
        R("srand_after", srand_after);
        R("srand_nested", srand_nested);
        R("srand_nested2", srand_nested2);
        R("srand_incatch", srand_incatch);
        R("srand_infinally", srand_infinally);
        R("srand_loop", srand_loop);
        R("srand_last", srand_last);
        R("srand_adjacent", srand_adjacent);
        R("srand_thennull", srand_thennull);
        R("srandno_catch", srandno_catch);
        R("srandno_finally", srandno_finally);
        R("srandno_fault", srandno_fault);
        R("srandno_filter", srandno_filter);
        R("srandno_before", srandno_before);
        R("srandno_after", srandno_after);
        R("srandno_nested", srandno_nested);
        R("srandno_nested2", srandno_nested2);
        R("srandno_incatch", srandno_incatch);
        R("srandno_infinally", srandno_infinally);
        R("srandno_loop", srandno_loop);
        R("srandno_last", srandno_last);
        R("srandno_adjacent", srandno_adjacent);
        R("srandno_thennull", srandno_thennull);
        R("cvoid_catch", cvoid_catch);
        R("cvoid_finally", cvoid_finally);
        R("cvoid_fault", cvoid_fault);
        R("cvoid_filter", cvoid_filter);
        R("cvoid_before", cvoid_before);
        R("cvoid_after", cvoid_after);
        R("cvoid_nested", cvoid_nested);
        R("cvoid_nested2", cvoid_nested2);
        R("cvoid_incatch", cvoid_incatch);
        R("cvoid_infinally", cvoid_infinally);
        R("cvoid_loop", cvoid_loop);
        R("cvoid_last", cvoid_last);
        R("cvoid_adjacent", cvoid_adjacent);
        R("cvoid_thennull", cvoid_thennull);
        R("abs_catch", abs_catch);
        R("abs_finally", abs_finally);
        R("abs_fault", abs_fault);
        R("abs_filter", abs_filter);
        R("abs_before", abs_before);
        R("abs_after", abs_after);
        R("abs_nested", abs_nested);
        R("abs_nested2", abs_nested2);
        R("abs_incatch", abs_incatch);
        R("abs_infinally", abs_infinally);
        R("abs_loop", abs_loop);
        R("abs_last", abs_last);
        R("abs_adjacent", abs_adjacent);
        R("abs_thennull", abs_thennull);
        R("labs_catch", labs_catch);
        R("labs_finally", labs_finally);
        R("labs_fault", labs_fault);
        R("labs_filter", labs_filter);
        R("labs_before", labs_before);
        R("labs_after", labs_after);
        R("labs_nested", labs_nested);
        R("labs_nested2", labs_nested2);
        R("labs_incatch", labs_incatch);
        R("labs_infinally", labs_infinally);
        R("labs_loop", labs_loop);
        R("labs_last", labs_last);
        R("labs_adjacent", labs_adjacent);
        R("labs_thennull", labs_thennull);
        R("abserr_catch", abserr_catch);
        R("abserr_finally", abserr_finally);
        R("abserr_fault", abserr_fault);
        R("abserr_filter", abserr_filter);
        R("abserr_before", abserr_before);
        R("abserr_after", abserr_after);
        R("abserr_nested", abserr_nested);
        R("abserr_nested2", abserr_nested2);
        R("abserr_incatch", abserr_incatch);
        R("abserr_infinally", abserr_infinally);
        R("abserr_loop", abserr_loop);
        R("abserr_last", abserr_last);
        R("abserr_adjacent", abserr_adjacent);
        R("abserr_thennull", abserr_thennull);
        R("comp_catch", comp_catch);
        R("comp_finally", comp_finally);
        R("comp_fault", comp_fault);
        R("comp_filter", comp_filter);
        R("comp_before", comp_before);
        R("comp_after", comp_after);
        R("comp_nested", comp_nested);
        R("comp_nested2", comp_nested2);
        R("comp_incatch", comp_incatch);
        R("comp_infinally", comp_infinally);
        R("comp_loop", comp_loop);
        R("comp_last", comp_last);
        R("comp_adjacent", comp_adjacent);
        R("comp_thennull", comp_thennull);
        R("virt_catch", virt_catch);
        R("virt_finally", virt_finally);
        R("virt_fault", virt_fault);
        R("virt_filter", virt_filter);
        R("virt_before", virt_before);
        R("virt_after", virt_after);
        R("virt_nested", virt_nested);
        R("virt_nested2", virt_nested2);
        R("virt_incatch", virt_incatch);
        R("virt_infinally", virt_infinally);
        R("virt_loop", virt_loop);
        R("virt_last", virt_last);
        R("virt_adjacent", virt_adjacent);
        R("virt_thennull", virt_thennull);
        R("del_catch", del_catch);
        R("del_finally", del_finally);
        R("del_fault", del_fault);
        R("del_filter", del_filter);
        R("del_before", del_before);
        R("del_after", del_after);
        R("del_nested", del_nested);
        R("del_nested2", del_nested2);
        R("del_incatch", del_incatch);
        R("del_infinally", del_infinally);
        R("del_loop", del_loop);
        R("del_last", del_last);
        R("del_adjacent", del_adjacent);
        R("del_thennull", del_thennull);
        R("multi_catch", multi_catch);
        R("multi_finally", multi_finally);
        R("multi_fault", multi_fault);
        R("multi_filter", multi_filter);
        R("multi_before", multi_before);
        R("multi_after", multi_after);
        R("multi_nested", multi_nested);
        R("multi_nested2", multi_nested2);
        R("multi_incatch", multi_incatch);
        R("multi_infinally", multi_infinally);
        R("multi_loop", multi_loop);
        R("multi_last", multi_last);
        R("multi_adjacent", multi_adjacent);
        R("multi_thennull", multi_thennull);
        return 100; }
}
class DisableMarsh : Attribute { }
