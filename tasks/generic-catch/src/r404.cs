using System; using System.Runtime.CompilerServices; using System.Threading;
class E0 : Exception { } class E<T> : Exception { } class F<T,U> : E<T> { }
static class S { public static ulong h = 17; public static int n; public static bool On => true; public static bool Off => false; public static bool Gt(int x, int y) => x > y;
 public static bool OffT<T>() => typeof(T) == typeof(int) && Off; public static bool Rt(int k) => (n++ * 7 + k) % 3 != 0;
 [MethodImpl(MethodImplOptions.NoInlining)] public static void L(int x) { h = h * 31 + (ulong)x; if (Program.T) Console.Write(x + " "); }
 [MethodImpl(MethodImplOptions.NoInlining)] public static void Th<T>(int k) { L(1000 + k); switch ((uint)(n++ + k) % 6) { case 0: throw new E<T>(); case 1: throw new F<T, string>(); case 2: throw new E0(); case 3: throw new E<object>(); } }
 public static int Off2(int x) { if (Off) return x; return 0; } public static void Die() => throw new E0(); }
static class C0 { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<T>(int a)
{
 S.L(1);
 try
 {
  for (int i2 = 0; i2 < 2; i2++)
  {
   S.L(a);
   S.L(6);
  }
  try
  {
   S.L(a);
  }
  catch (E<T>)
  {
   try
   {
    S.L(9);
    a++;
   }
   catch (E<T> e13)
   {
    S.L(e13.GetType().Name.Length);
    S.L(a);
    a++;
   }
   finally
   {
    S.L(18);
   }
   if (S.Rt(2))
   {
    S.L(a);
   }
  }
  catch (E<T[]>)
  {
   try
   {
    a++;
   }
   finally
   {
    S.L(23);
   }
   for (int i24 = 0; i24 < 2; i24++)
   {
    S.L(25);
   }
   S.L(27);
  }
  S.L(30);
 }
 finally
 {
  S.L(31);
 }
 S.L(32);
 try
 {
  S.L(34);
  if (S.Rt(7))
  {
   S.L(36);
   S.L(a);
  }
 }
 catch (E<T> e40)
 {
  S.L(e40.GetType().Name.Length);
  try
  {
   S.L(a);
   S.L(a);
   S.L(46);
  }
  catch (F<T, T> e47) when (S.Off)
  {
   S.L(e47.GetType().Name.Length);
   S.L(48);
   S.L(51);
   S.L(52);
  }
  catch (E<T[]>)
  {
   S.L(a);
   S.L(a);
  }
  try
  {
   S.L(59);
  }
  catch (E<T>)
  {
   S.L(60);
  }
 }
} }
class C1<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<U>(int a)
{
 S.L(62);
 if (a > 1)
 {
  try
  {
   if (S.Gt(0, 5))
   {
    S.L(a);
   }
   try
   {
   }
   catch (E<T> e65)
   {
    S.L(e65.GetType().Name.Length);
    a++;
    S.L(a);
   }
   if (S.Rt(2))
   {
    S.L(70);
   }
  }
  catch (F<T, T> e72)
  {
   S.L(e72.GetType().Name.Length);
   for (int i73 = 0; i73 < 2; i73++)
   {
    S.L(a);
   }
   try
   {
   }
   catch (E<string> e76)
   {
    S.L(e76.GetType().Name.Length);
    a++;
    S.L(79);
    S.Th<T>(8);
   }
   finally
   {
    S.L(83);
   }
   try
   {
    S.L(a);
    S.L(86);
    S.Th<U>(7);
   }
   catch (E<U>) when (S.Off)
   {
    S.Th<T>(2);
    S.L(a);
    S.L(a);
   }
   catch (E<T>)
   {
    S.Th<U>(2);
    S.L(99);
    S.Th<T>(2);
   }
  }
 }
 S.L(a);
 S.L(a);
 S.Th<T>(2);
 for (int i108 = 0; i108 < 2; i108++)
 {
  try
  {
   S.L(109);
   a++;
  }
  catch (E<T[]>) when (a > 0)
  {
   a++;
   S.L(a);
  }
  catch (Exception) { S.L(117); }
 }
} }
class C2<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<X>(int a) where X : Exception
{
 S.L(118);
 try
 {
  try
  {
   try
   {
    S.Th<T>(8);
    a++;
    a++;
   }
   catch (E<T[]>)
   {
    S.L(125);
    S.L(127);
   }
   catch (X)
   {
    S.L(130);
    S.Th<T>(7);
    a++;
   }
  }
  finally
  {
   S.L(135);
  }
  try
  {
   try
   {
    S.L(137);
   }
   finally
   {
    S.L(138);
   }
  }
  catch (E<string>)
  {
   try
   {
    S.Th<T>(1);
   }
   catch (F<T, string>)
   {
    S.L(141);
   }
   catch (Exception e143)
   {
    S.L(e143.GetType().Name.Length);
    S.Th<T>(6);
    S.L(147);
    S.L(149);
   }
   if (S.Off)
   {
    S.Th<T>(7);
    S.L(153);
    a++;
   }
   try
   {
   }
   catch (E<T>) when (a > 2)
   {
    S.L(156);
    S.Th<T>(4);
   }
   catch (Exception) { S.L(160); }
  }
  for (int i161 = 0; i161 < 2; i161++)
  {
   try
   {
    S.Th<T>(7);
   }
   catch (E<T[]> e164)
   {
    S.L(e164.GetType().Name.Length);
    S.Th<T>(6);
    S.Th<T>(4);
    S.L(a);
   }
   S.L(171);
   try
   {
    a++;
    S.Th<T>(0);
    S.Th<T>(6);
   }
   catch (E0)
   {
    S.Th<T>(1);
   }
   catch (X)
   {
    S.L(a);
    S.L(a);
   }
  }
 }
 catch (E<T> e185)
 {
  S.L(e185.GetType().Name.Length);
  S.L(a);
  if (S.Rt(3))
  {
   try
   {
    a++;
    a++;
    S.L(192);
   }
   catch (F<T, string>) when (S.Off)
   {
    S.Th<T>(4);
    a++;
    a++;
   }
   catch (E<T>)
   {
    a++;
   }
  }
  else
  {
   if (S.Rt(0))
   {
    S.L(203);
    a++;
   }
   else
   {
    S.L(207);
    S.Th<T>(7);
    S.L(210);
   }
   try
   {
    a++;
   }
   catch (E<T>)
   {
    S.Th<T>(5);
    a++;
    S.Th<T>(7);
   }
  }
  S.L(221);
 }
 catch (E<T[]>)
 {
  S.Th<T>(2);
  S.L(225);
 }
 S.L(a);
 try
 {
  a++;
  try
  {
   try
   {
    S.Th<T>(7);
    S.L(232);
    S.L(234);
   }
   finally
   {
    S.L(236);
   }
  }
  catch (E<T>)
  {
  }
  catch (E<string> e237)
  {
   S.L(e237.GetType().Name.Length);
   for (int i238 = 0; i238 < 2; i238++)
   {
    S.L(a);
    S.L(a);
   }
   try
   {
    S.L(243);
    S.L(245);
   }
   catch (F<T, T>)
   {
    S.Th<T>(4);
   }
   catch (E<T> e249)
   {
    S.L(e249.GetType().Name.Length);
    S.L(251);
    S.L(253);
   }
   if (S.Rt(8))
   {
    S.L(254);
    S.L(256);
    a++;
   }
   else
   {
    S.L(260);
    S.L(263);
   }
  }
  S.Th<T>(6);
 }
 catch (E<T[]> e266)
 {
 }
 S.L(268);
 if (S.On)
 {
  try
  {
   S.L(a);
   S.L(a);
   S.L(274);
  }
  catch (E<string> e275)
  {
   S.L(e275.GetType().Name.Length);
   S.L(a);
   S.Th<T>(7);
   S.L(280);
  }
  try
  {
   a++;
   S.L(285);
  }
  catch (E<T[]>)
  {
   S.Th<T>(5);
  }
  finally
  {
   S.L(288);
  }
  S.Th<T>(2);
 }
} }
class C3<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(291);
 try
 {
  if (a > 0)
  {
   try
   {
   }
   catch (F<T, T>)
   {
   }
   if (S.Off)
   {
    S.Th<T>(3);
   }
   else
   {
    a++;
   }
   S.L(297);
  }
 }
 catch (E<T> e298)
 {
  S.L(e298.GetType().Name.Length);
  try
  {
  }
  catch (E0) when (S.Off)
  {
   S.L(300);
   S.Th<T>(1);
   try
   {
    S.L(303);
    S.Th<T>(4);
   }
   catch (E<T[]> e307)
   {
    S.L(e307.GetType().Name.Length);
    S.L(309);
    S.L(311);
    S.L(312);
   }
   catch (E<T>)
   {
    S.L(314);
    S.L(316);
   }
  }
  catch (Exception) { S.L(318); }
  if (S.Rt(8))
  {
   try
   {
   }
   catch (F<T, T>) when (S.Gt(0, 5))
   {
    S.Th<T>(4);
    S.L(a);
   }
   catch (Exception) { S.L(323); }
   if (S.On)
   {
    S.L(324);
    S.L(326);
   }
  }
  else
  {
   for (int i328 = 0; i328 < 2; i328++)
   {
    S.L(330);
    S.L(331);
    a++;
   }
   if (S.Gt(0, 5))
   {
    S.L(a);
    S.L(338);
   }
   else
   {
    S.L(340);
    a++;
    S.L(343);
   }
  }
 }
 finally
 {
  S.L(345);
 }
 try
 {
  a++;
  try
  {
   S.L(349);
   S.L(a);
  }
  catch (E<string> e352)
  {
   S.L(e352.GetType().Name.Length);
   S.L(354);
   S.L(356);
  }
  catch (E<T>)
  {
   a++;
   S.L(359);
   a++;
  }
 }
 catch (F<T, string>) when (S.Rt(0))
 {
  try
  {
   S.Th<T>(2);
  }
  finally
  {
   S.L(365);
  }
 }
 catch (E<T>)
 {
  try
  {
   a++;
   S.L(a);
   S.L(370);
  }
  catch (F<T, string> e372)
  {
   S.L(e372.GetType().Name.Length);
   a++;
   S.L(a);
  }
  catch (E<T[]> e377)
  {
   S.L(e377.GetType().Name.Length);
   a++;
   S.Th<T>(3);
  }
  for (int i382 = 0; i382 < 2; i382++)
  {
   S.L(384);
   S.L(385);
  }
 }
} }
static class C4 { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<T>(int a)
{
 S.L(387);
 for (int i388 = 0; i388 < 2; i388++)
 {
  try
  {
   S.L(390);
   a++;
   if (a > 0)
   {
    S.Th<T>(0);
    S.L(396);
    S.Th<T>(0);
   }
  }
  catch (E<T>)
  {
  }
 }
 if (S.On)
 {
  for (int i399 = 0; i399 < 2; i399++)
  {
   S.Th<T>(7);
   a++;
   S.L(a);
  }
  try
  {
   S.Th<T>(1);
   a++;
  }
  catch (E<T[]>) when (a > 1)
  {
  }
  catch (E<T> e410)
  {
   S.L(e410.GetType().Name.Length);
   S.L(a);
   S.Th<T>(7);
  }
 }
 else
 {
  S.L(415);
 }
 S.L(a);
 if (a > 1)
 {
  S.L(419);
  if (S.Gt(0, 5))
  {
   S.Th<T>(2);
   S.L(424);
  }
  for (int i425 = 0; i425 < 2; i425++)
  {
   S.L(427);
   a++;
  }
 }
} }
static class C5 { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<T>(int a)
{
 S.L(430);
 if (S.On)
 {
  try
  {
   if (S.OffT<T>())
   {
    S.L(a);
    S.L(434);
   }
   try
   {
    S.L(a);
    S.L(a);
    S.L(a);
   }
   catch (Exception e441)
   {
    S.L(e441.GetType().Name.Length);
    S.L(442);
   }
   if (S.Gt(3, 5))
   {
    S.L(444);
    S.L(447);
   }
   else
   {
    a++;
    S.Th<T>(0);
    a++;
   }
  }
  catch (F<T, T>) when (S.Gt(4, 5))
  {
   try
   {
    S.Th<T>(3);
    S.L(456);
   }
   catch (E0 e458)
   {
    S.L(e458.GetType().Name.Length);
    S.L(a);
    S.L(461);
    a++;
   }
   catch (E<T> e465)
   {
    S.L(e465.GetType().Name.Length);
    a++;
    a++;
    S.L(a);
   }
   finally
   {
    S.L(472);
   }
   for (int i473 = 0; i473 < 2; i473++)
   {
    S.L(475);
   }
  }
  catch (E<T[]>)
  {
   try
   {
    S.L(a);
    S.L(478);
    S.L(481);
   }
   catch (F<T, string> e482) when (S.Rt(0))
   {
   }
   catch (F<T, T> e483) when (!S.On)
   {
    S.L(e483.GetType().Name.Length);
    S.L(484);
    S.Th<T>(2);
   }
   catch (Exception) { S.L(488); }
   try
   {
    S.L(489);
   }
   catch (E0)
   {
    S.Th<T>(5);
    S.L(493);
    S.Th<T>(5);
   }
   catch (Exception e497)
   {
    S.L(e497.GetType().Name.Length);
    S.L(a);
    S.Th<T>(6);
   }
  }
  S.L(a);
  S.L(a);
 }
 try
 {
  if (S.Off)
  {
   try
   {
    S.L(a);
   }
   catch (E<string>)
   {
    S.Th<T>(1);
    S.Th<T>(3);
   }
   catch (Exception e512)
   {
    S.L(e512.GetType().Name.Length);
    S.L(514);
    S.L(a);
    S.L(517);
   }
   try
   {
    a++;
    S.L(a);
    a++;
   }
   catch (F<T, string>) when (a > 3)
   {
    S.L(a);
   }
   catch (E<string>)
   {
    a++;
   }
   catch (Exception e529)
   {
    S.L(e529.GetType().Name.Length);
    S.L(530);
    S.L(533);
    S.Th<T>(4);
   }
   if (S.Gt(0, 5))
   {
    S.L(a);
   }
  }
 }
 catch (E<T> e538)
 {
  S.L(e538.GetType().Name.Length);
  for (int i539 = 0; i539 < 2; i539++)
  {
   if (S.Gt(1, 5))
   {
    S.Th<T>(0);
   }
   else
   {
    S.L(543);
    a++;
   }
  }
 }
 try
 {
  try
  {
   if (S.Rt(3))
   {
    S.L(547);
    S.L(548);
   }
  }
  finally
  {
   S.L(550);
  }
 }
 catch (E0) when (S.Gt(4, 5))
 {
  try
  {
   S.Th<T>(3);
  }
  catch (Exception)
  {
   try
   {
    a++;
    S.Th<T>(6);
   }
   catch (E<T> e557)
   {
    S.L(e557.GetType().Name.Length);
    S.L(559);
    S.L(a);
   }
  }
  for (int i562 = 0; i562 < 2; i562++)
  {
   if (S.Off)
   {
    S.Th<T>(2);
   }
   a++;
  }
  try
  {
   try
   {
    S.Th<T>(7);
    S.L(a);
   }
   catch (F<T, T>)
   {
    S.L(a);
    S.L(574);
   }
   catch (E<T>) when (S.Rt(0))
   {
    a++;
    S.L(577);
    a++;
   }
  }
  catch (E<string>)
  {
   try
   {
    a++;
    a++;
    S.L(a);
   }
   catch (F<T, string>)
   {
    S.Th<T>(1);
    S.L(590);
   }
   catch (E<T>)
   {
    S.L(a);
    S.L(593);
   }
   try
   {
    a++;
    S.L(a);
    S.L(600);
   }
   catch (E0 e601)
   {
    S.L(e601.GetType().Name.Length);
    S.L(603);
   }
  }
 }
 catch (F<T, string> e604)
 {
  S.L(e604.GetType().Name.Length);
  S.Th<T>(5);
  if (S.Off)
  {
   try
   {
    S.L(607);
    a++;
   }
   catch (E<T>)
   {
   }
   catch (E<string>)
   {
    S.L(a);
   }
   finally
   {
    S.L(613);
   }
   S.L(a);
  }
  else
  {
   S.Th<T>(2);
  }
  S.L(a);
 }
 catch (E<T>)
 {
  try
  {
  }
  finally
  {
   S.L(620);
  }
 }
 try
 {
  try
  {
   a++;
   S.L(a);
   a++;
  }
  catch (E<T> e627)
  {
   S.L(e627.GetType().Name.Length);
   S.Th<T>(4);
  }
 }
 catch (E<T>)
 {
 }
} }
static class Program { public static bool T; static void Main(string[] args) { T = args.Length > 1; int rounds = args.Length > 0 ? int.Parse(args[0]) : 3;
 for (int r = 0; r < rounds; r++) { S.h = 17; S.n = 0; for (int k = 0; k < 6; k++) {
  try { C0.M<string>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C0.M<Version>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C0.M<int>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C1<string>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C1<Version>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C1<int>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C2<string>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C2<Version>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C2<int>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C3<string>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C3<Version>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C3<int>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4.M<string>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4.M<Version>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4.M<int>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5.M<string>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5.M<Version>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5.M<int>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
 } if (r == 0 || r == rounds - 1) Console.WriteLine(S.h); if (rounds > 3) Thread.Sleep(3); } } }
