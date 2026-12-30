using System; using System.Runtime.CompilerServices; using System.Threading;
class E0 : Exception { } class E<T> : Exception { } class F<T,U> : E<T> { }
static class S { public static ulong h = 17; public static int n; public static bool On => true; public static bool Off => false; public static bool Gt(int x, int y) => x > y;
 public static bool OffT<T>() => typeof(T) == typeof(int) && Off; public static bool Rt(int k) => (n++ * 7 + k) % 3 != 0;
 [MethodImpl(MethodImplOptions.NoInlining)] public static void L(int x) { h = h * 31 + (ulong)x; if (Program.T) Console.Write(x + " "); }
 [MethodImpl(MethodImplOptions.NoInlining)] public static void Th<T>(int k) { L(1000 + k); switch ((uint)(n++ + k) % 6) { case 0: throw new E<T>(); case 1: throw new F<T, string>(); case 2: throw new E0(); case 3: throw new E<object>(); } }
 public static int Off2(int x) { if (Off) return x; return 0; } public static void Die() => throw new E0(); }
class C0<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<U>(int a)
{
 S.L(1);
 for (int i2 = 0; i2 < 2; i2++)
 {
  try
  {
  }
  catch (F<U, string> e3)
  {
  }
  finally
  {
   S.L(4);
  }
  try
  {
   try
   {
    a++;
   }
   catch (F<U, T>)
   {
    S.L(7);
   }
   finally
   {
    S.L(9);
   }
  }
  finally
  {
   S.L(10);
  }
  if (S.Off)
  {
   S.L(a);
  }
  else
  {
   try
   {
    a++;
    S.L(15);
   }
   catch (E<U>)
   {
    a++;
    S.L(20);
   }
   S.Th<T>(6);
  }
 }
 try
 {
  try
  {
   S.Th<T>(4);
  }
  catch (F<U, string> e25)
  {
   S.L(e25.GetType().Name.Length);
   a++;
   S.L(a);
   S.L(30);
  }
  catch (F<T, T> e32)
  {
   S.L(e32.GetType().Name.Length);
   S.Th<T>(3);
   S.Th<T>(8);
   a++;
  }
  for (int i39 = 0; i39 < 2; i39++)
  {
   a++;
   S.L(42);
  }
 }
 catch (F<U, U> e44)
 {
  S.L(e44.GetType().Name.Length);
  S.L(46);
  try
  {
   S.L(47);
   S.Th<T>(8);
   S.L(52);
  }
  catch (F<T, string>)
  {
  }
  finally
  {
   S.L(53);
  }
  try
  {
   S.Th<U>(5);
   a++;
   S.Th<T>(5);
  }
  catch (F<T, U>)
  {
   S.L(60);
   S.Th<U>(3);
  }
  catch (E<T>) when (S.OffT<T>())
  {
   S.L(a);
   S.L(a);
  }
  catch (E<T[]> e68)
  {
   S.L(e68.GetType().Name.Length);
   a++;
   S.Th<T>(6);
  }
 }
 finally
 {
  S.L(73);
 }
} }
class C1<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(74);
 S.Th<T>(2);
 try
 {
  S.L(78);
  S.L(a);
 }
 finally
 {
  S.L(81);
 }
 try
 {
  try
  {
   S.Th<T>(3);
  }
  catch (E<T>)
  {
   S.L(84);
   S.L(87);
   S.Th<T>(1);
  }
  a++;
  a++;
 }
 catch (E<T> e94)
 {
  S.L(e94.GetType().Name.Length);
  if (a > 2)
  {
   a++;
  }
  else
  {
   S.Th<T>(6);
   S.L(99);
  }
  try
  {
   S.Th<T>(0);
  }
  catch (E<T>)
  {
   a++;
  }
  finally
  {
   S.L(105);
  }
  if (S.Off2(a) != 0)
  {
   S.L(106);
  }
 }
 finally
 {
  S.L(108);
 }
} }
class C2<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<U>(int a)
{
 S.L(109);
 if (S.OffT<U>())
 {
  S.L(a);
 }
 else
 {
  if (!S.On)
  {
   try
   {
    S.L(a);
   }
   finally
   {
    S.L(114);
   }
   for (int i115 = 0; i115 < 2; i115++)
   {
    S.L(117);
    a++;
    S.L(a);
   }
   if (S.Gt(0, 5))
   {
    a++;
   }
  }
  try
  {
   try
   {
    S.L(124);
    S.Th<U>(1);
    a++;
   }
   catch (E<string> e130)
   {
    S.L(e130.GetType().Name.Length);
    S.L(a);
    S.Th<U>(6);
   }
  }
  finally
  {
   S.L(135);
  }
 }
 if (S.On)
 {
  try
  {
   if (S.Rt(4))
   {
    S.L(137);
    S.Th<T>(6);
   }
  }
  catch (E<U>)
  {
  }
  catch (E<T>)
  {
   if (S.Off)
   {
    S.Th<U>(1);
    S.L(a);
    S.L(144);
   }
   else
   {
    S.L(147);
    S.L(149);
    S.L(150);
   }
  }
  if (S.OffT<U>())
  {
   try
   {
    a++;
    S.L(a);
    a++;
   }
   catch (E<U> e158)
   {
    S.L(e158.GetType().Name.Length);
    S.L(159);
   }
   try
   {
    S.Th<U>(4);
    S.L(164);
    S.L(166);
   }
   catch (E<T> e167)
   {
    S.L(e167.GetType().Name.Length);
    S.Th<U>(3);
    S.L(170);
    S.L(173);
   }
   catch (E<U>)
   {
    S.L(a);
   }
   try
   {
    S.L(176);
    a++;
   }
   catch (E<T>)
   {
    S.L(180);
    a++;
    S.L(a);
   }
  }
 }
 if (S.Off2(a) != 0)
 {
  try
  {
  }
  catch (E<T> e186)
  {
   S.L(e186.GetType().Name.Length);
   if (!S.On)
   {
    S.L(188);
   }
   else
   {
    S.Th<U>(1);
   }
   try
   {
    S.L(a);
    a++;
    S.L(195);
   }
   catch (Exception)
   {
    S.L(198);
    S.L(a);
   }
   try
   {
    S.Th<T>(6);
    a++;
   }
   catch (F<T, T>)
   {
    S.L(a);
   }
  }
  if (S.OffT<T>())
  {
   try
   {
    a++;
    a++;
    S.L(a);
   }
   catch (E<U[]>) when (S.Gt(3, 5))
   {
    a++;
   }
   finally
   {
    S.L(215);
   }
   try
   {
   }
   catch (E<T>)
   {
    S.L(a);
   }
   catch (E<U>)
   {
    S.L(219);
    S.L(220);
   }
  }
  S.L(223);
 }
 else
 {
  if (!S.On)
  {
   if (S.Rt(0))
   {
    S.Th<T>(7);
   }
   S.L(227);
  }
  else
  {
   if (S.Rt(2))
   {
    S.L(a);
    S.L(231);
   }
   for (int i232 = 0; i232 < 2; i232++)
   {
    a++;
    S.L(235);
    S.L(a);
   }
   try
   {
    a++;
   }
   catch (E0 e241)
   {
    S.L(e241.GetType().Name.Length);
    S.L(243);
    S.Th<U>(6);
    S.Th<U>(2);
   }
   finally
   {
    S.L(248);
   }
  }
  if (S.Rt(1))
  {
   S.L(a);
   if (S.Gt(2, 5))
   {
    S.L(251);
   }
  }
  S.L(a);
 }
 try
 {
  if (S.Rt(8))
  {
   S.Th<T>(0);
  }
  a++;
  if (S.Off)
  {
   S.L(259);
   S.L(a);
  }
  else
  {
   S.L(263);
   a++;
   S.Th<T>(1);
  }
 }
 finally
 {
  S.L(269);
 }
 try
 {
  if (S.Gt(1, 5))
  {
   a++;
   S.L(272);
   S.Th<T>(6);
  }
  else
  {
   a++;
   S.L(278);
  }
  try
  {
   S.Th<U>(8);
  }
  catch (E<string> e282)
  {
  }
  catch (E<U[]> e283)
  {
   S.L(e283.GetType().Name.Length);
   a++;
   S.L(287);
  }
  catch (E<T>) when (S.Off)
  {
   S.L(288);
  }
 }
 catch (E<T>) when (S.On)
 {
  if (a > 2)
  {
   S.Th<T>(3);
   S.L(292);
   S.L(294);
  }
  try
  {
   S.L(297);
   S.Th<T>(1);
  }
  catch (E<T>)
  {
  }
 }
 catch (E<string>)
 {
  try
  {
   S.L(301);
  }
  catch (F<T, string> e302)
  {
   S.L(e302.GetType().Name.Length);
   S.Th<U>(2);
   S.Th<U>(2);
   S.L(307);
  }
  finally
  {
   S.L(309);
  }
 }
 catch (E<T>)
 {
  for (int i310 = 0; i310 < 2; i310++)
  {
   S.L(311);
   S.L(313);
  }
 }
 S.Th<T>(7);
} }
static class C3 { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<T>(int a)
{
 S.L(317);
 try
 {
  try
  {
   S.Th<T>(4);
  }
  catch (E<T>)
  {
   try
   {
    S.Th<T>(3);
    S.L(322);
   }
   catch (E0)
   {
    S.Th<T>(1);
   }
   catch (E<T>)
   {
   }
   for (int i326 = 0; i326 < 2; i326++)
   {
    S.L(a);
   }
   try
   {
    S.L(a);
    S.Th<T>(4);
    S.L(a);
   }
   catch (E<string>)
   {
    S.L(335);
    a++;
    S.L(340);
   }
  }
  for (int i341 = 0; i341 < 2; i341++)
  {
   try
   {
    S.L(a);
    a++;
   }
   catch (E<T>)
   {
   }
   catch (E<T[]> e346)
   {
    S.L(e346.GetType().Name.Length);
    a++;
   }
   finally
   {
    S.L(349);
   }
   a++;
  }
 }
 catch (E<T> e352)
 {
  S.L(e352.GetType().Name.Length);
  if (S.Gt(4, 5))
  {
   try
   {
    S.L(353);
    S.Th<T>(3);
    S.L(a);
   }
   catch (F<T, T>)
   {
    S.L(a);
    S.Th<T>(4);
   }
   catch (E<T>)
   {
    S.L(a);
   }
  }
  else
  {
   try
   {
    S.Th<T>(2);
    a++;
   }
   catch (E<T>) when (S.On)
   {
    S.L(370);
    S.L(371);
   }
   catch (Exception) { S.L(373); }
  }
  a++;
 }
 catch (Exception e376)
 {
  S.L(e376.GetType().Name.Length);
  try
  {
   S.L(a);
   S.L(a);
  }
  catch (E<string> e381)
  {
   S.L(e381.GetType().Name.Length);
   a++;
  }
  catch (E<T[]>)
  {
   S.L(385);
  }
  catch (Exception) when (S.Gt(1, 5))
  {
   try
   {
    S.L(386);
    S.L(389);
    S.Th<T>(3);
   }
   catch (Exception) when (S.Off)
   {
    S.L(a);
    a++;
    S.Th<T>(8);
   }
   catch (E<T>)
   {
    S.Th<T>(5);
    S.L(a);
   }
   try
   {
    S.Th<T>(7);
    a++;
   }
   finally
   {
    S.L(406);
   }
  }
  a++;
 }
 if (S.OffT<T>())
 {
  for (int i409 = 0; i409 < 2; i409++)
  {
   try
   {
    S.Th<T>(6);
    S.Th<T>(8);
    S.L(414);
   }
   catch (E<string>) when (S.OffT<T>())
   {
    a++;
    S.L(419);
    a++;
   }
   catch (Exception) { S.L(422); }
   if (S.Gt(2, 5))
   {
    S.L(424);
   }
   else
   {
    S.Th<T>(4);
    S.L(427);
    S.L(429);
   }
  }
  a++;
 }
 S.Th<T>(4);
 try
 {
  S.Th<T>(8);
  try
  {
   S.L(437);
   S.L(439);
  }
  catch (E<string>)
  {
   S.L(a);
  }
  catch (E<T> e443)
  {
   S.L(e443.GetType().Name.Length);
   S.L(444);
  }
  if (S.OffT<T>())
  {
   S.L(446);
  }
 }
 catch (F<T, T>)
 {
  try
  {
   a++;
   a++;
   S.L(453);
  }
  catch (E<string> e454) when (S.Off)
  {
   S.L(e454.GetType().Name.Length);
   S.L(a);
   a++;
   S.Th<T>(3);
  }
  catch (E<T> e461)
  {
   S.L(e461.GetType().Name.Length);
   S.L(462);
   S.L(a);
   S.L(467);
  }
  try
  {
   a++;
  }
  finally
  {
   S.L(470);
  }
 }
 catch (E<T>)
 {
 }
 if (S.On)
 {
  if (S.Rt(3))
  {
   S.L(472);
   S.L(473);
   S.L(476);
  }
  else
  {
   a++;
   S.L(479);
   S.L(a);
  }
  if (S.Off)
  {
   S.L(483);
   S.Th<T>(6);
   S.L(a);
  }
 }
 else
 {
  for (int i489 = 0; i489 < 2; i489++)
  {
   a++;
   S.L(493);
  }
 }
} }
class C4<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<X>(int a) where X : Exception
{
 S.L(494);
 if (S.Off2(a) != 0)
 {
  a++;
  if (!S.On)
  {
   try
   {
    S.L(498);
    S.L(500);
    S.Th<T>(7);
   }
   catch (Exception e503)
   {
    S.L(e503.GetType().Name.Length);
    S.Th<T>(8);
    S.L(506);
    S.L(508);
   }
   if (S.Gt(0, 5))
   {
    S.L(a);
   }
   else
   {
    S.L(512);
    a++;
    S.Th<T>(5);
   }
  }
 }
 if (S.Gt(4, 5))
 {
  S.L(a);
  S.L(521);
 }
 try
 {
  a++;
 }
 catch (F<T, string> e524)
 {
 }
 catch (E<T>)
 {
  try
  {
   S.L(a);
  }
  catch (E<T[]> e527)
  {
   S.L(e527.GetType().Name.Length);
   S.L(529);
   S.L(a);
   a++;
  }
  catch (Exception)
  {
   a++;
   S.Th<T>(1);
   S.L(a);
  }
  try
  {
   a++;
   S.Th<T>(1);
   S.Th<T>(1);
  }
  catch (Exception) when (S.Gt(0, 5))
  {
   a++;
   S.L(a);
   S.L(a);
  }
  catch (E<T> e552)
  {
   S.L(e552.GetType().Name.Length);
   a++;
   S.Th<T>(0);
  }
  finally
  {
   S.L(557);
  }
  try
  {
   S.L(559);
   S.L(560);
  }
  catch (E<T> e562)
  {
   S.L(e562.GetType().Name.Length);
   S.L(564);
   S.L(566);
   S.L(568);
  }
  catch (X e569)
  {
   S.L(e569.GetType().Name.Length);
   a++;
   S.L(a);
   S.L(574);
  }
 }
} }
static class C5 { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<T>(int a)
{
 S.L(576);
 if (S.Off)
 {
  try
  {
   if (S.OffT<T>())
   {
    a++;
    S.L(580);
    S.L(582);
   }
  }
  catch (E<T[]>)
  {
   if (S.Off)
   {
    a++;
    a++;
   }
   else
   {
    S.L(a);
    S.L(589);
   }
  }
  try
  {
   if (!S.On)
   {
    S.L(591);
    S.Th<T>(1);
    a++;
   }
   else
   {
    a++;
   }
   if (S.Rt(4))
   {
    S.Th<T>(2);
   }
  }
  catch (E<string> e601) when (a > 2)
  {
   S.L(e601.GetType().Name.Length);
   S.L(603);
   try
   {
    S.Th<T>(6);
   }
   catch (E<T> e606)
   {
    S.L(e606.GetType().Name.Length);
    S.L(608);
   }
   catch (Exception)
   {
    a++;
    S.L(a);
    S.L(a);
   }
   try
   {
    S.L(a);
    S.Th<T>(6);
   }
   catch (F<T, string>)
   {
    S.L(a);
   }
   catch (E<T>)
   {
    a++;
   }
   catch (E0)
   {
    S.L(623);
    S.Th<T>(6);
    S.L(a);
   }
  }
  catch (E<T[]>)
  {
   for (int i629 = 0; i629 < 2; i629++)
   {
    a++;
    S.L(633);
   }
  }
  catch (E<T>) when (S.On)
  {
   if (S.Off2(a) != 0)
   {
    S.L(a);
    S.L(a);
   }
  }
  if (S.On)
  {
   if (S.Rt(2))
   {
    a++;
    a++;
   }
   if (!S.On)
   {
    S.Th<T>(1);
    a++;
    S.L(a);
   }
   try
   {
    S.L(649);
    S.L(650);
   }
   catch (E<T[]>)
   {
    a++;
    S.L(655);
   }
   catch (E<T> e656) when (S.On)
   {
    S.L(e656.GetType().Name.Length);
    S.L(a);
    S.L(660);
    S.Th<T>(1);
   }
   catch (E<T>)
   {
    S.L(663);
    S.Th<T>(5);
   }
  }
  else
  {
   try
   {
    S.Th<T>(6);
   }
   catch (Exception e669)
   {
    S.L(e669.GetType().Name.Length);
    S.L(671);
    S.L(673);
    a++;
   }
   try
   {
    a++;
    S.L(679);
    S.Th<T>(2);
   }
   catch (E<T[]>)
   {
    S.L(682);
   }
   catch (Exception)
   {
    S.L(685);
    S.Th<T>(3);
   }
  }
 }
 else
 {
  S.L(a);
  S.L(690);
  S.L(a);
 }
 try
 {
  for (int i694 = 0; i694 < 2; i694++)
  {
   a++;
   S.L(697);
  }
  if (a > 2)
  {
   S.Th<T>(1);
  }
  if (S.Gt(4, 5))
  {
   S.L(a);
   S.Th<T>(6);
  }
 }
 catch (E0 e705) when (S.Off)
 {
  S.L(e705.GetType().Name.Length);
  try
  {
  }
  catch (E<T>)
  {
   S.Th<T>(7);
   S.L(708);
  }
  try
  {
   a++;
   S.Th<T>(7);
   a++;
  }
  catch (E<string>)
  {
   a++;
   S.L(718);
   S.L(720);
  }
  S.L(a);
 }
 finally
 {
  S.L(724);
 }
} }
static class Program { public static bool T; static void Main(string[] args) { T = args.Length > 1; int rounds = args.Length > 0 ? int.Parse(args[0]) : 3;
 for (int r = 0; r < rounds; r++) { S.h = 17; S.n = 0; for (int k = 0; k < 6; k++) {
  try { C0<string>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C0<Version>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C0<int>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C1<string>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C1<Version>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C1<int>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C2<string>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C2<Version>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C2<int>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3.M<string>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3.M<Version>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3.M<int>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4<string>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4<Version>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4<int>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5.M<string>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5.M<Version>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5.M<int>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
 } if (r == 0 || r == rounds - 1) Console.WriteLine(S.h); if (rounds > 3) Thread.Sleep(3); } } }
