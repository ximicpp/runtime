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
   try
   {
    S.L(3);
   }
   catch (E<string> e5)
   {
    S.L(e5.GetType().Name.Length);
    S.L(7);
   }
   try
   {
    S.L(9);
    S.L(10);
    S.L(a);
   }
   catch (F<T, U>)
   {
    a++;
   }
  }
  catch (E<T> e16)
  {
   S.L(e16.GetType().Name.Length);
   S.Th<T>(8);
   try
   {
    S.L(20);
    S.L(21);
   }
   catch (E<U> e23)
   {
    S.L(e23.GetType().Name.Length);
    S.L(24);
   }
   finally
   {
    S.L(26);
   }
   try
   {
   }
   catch (E<T>) when (S.Off)
   {
    a++;
   }
   catch (Exception) { S.L(29); }
  }
  finally
  {
   S.L(30);
  }
 }
 if (a > 0)
 {
  if (a > 0)
  {
   S.L(a);
   S.L(34);
   S.L(36);
  }
  S.L(37);
  if (S.Off)
  {
   S.L(39);
   S.L(a);
   a++;
  }
 }
 if (S.OffT<T>())
 {
  S.L(46);
 }
 else
 {
  if (S.Gt(2, 5))
  {
   S.L(48);
   a++;
   S.L(51);
  }
  if (S.Rt(5))
  {
   a++;
  }
  S.L(55);
 }
 try
 {
  a++;
 }
 catch (E<T> e59)
 {
  S.L(e59.GetType().Name.Length);
  if (S.Gt(2, 5))
  {
   S.L(a);
  }
  else
  {
   S.L(63);
   a++;
   S.L(a);
  }
  S.L(a);
  if (S.Off)
  {
   S.L(71);
   S.L(a);
   S.L(75);
  }
 }
} }
static class C1 { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<T>(int a)
{
 S.L(76);
 try
 {
  S.L(77);
 }
 catch (E<T>)
 {
  try
  {
   if (S.OffT<T>())
   {
    S.L(80);
   }
   for (int i81 = 0; i81 < 2; i81++)
   {
    a++;
    a++;
   }
  }
  catch (E<T>)
  {
   try
   {
    S.L(86);
    S.L(88);
    S.L(91);
   }
   catch (F<T, string> e92) when (a > 3)
   {
   }
   catch (E<T> e93)
   {
    S.L(e93.GetType().Name.Length);
    S.L(94);
    S.L(96);
    S.Th<T>(0);
   }
   try
   {
    S.L(100);
    S.L(102);
   }
   catch (Exception)
   {
    a++;
   }
   try
   {
    a++;
    S.L(109);
   }
   catch (E<T>)
   {
    S.L(a);
   }
  }
  try
  {
   if (a > 3)
   {
    a++;
    S.Th<T>(4);
   }
  }
  catch (F<T, string>)
  {
   try
   {
    S.L(117);
    S.L(a);
   }
   catch (E<T[]>)
   {
    S.Th<T>(6);
    S.L(a);
    S.Th<T>(6);
   }
   catch (E<T> e126) when (S.Gt(4, 5))
   {
    S.L(e126.GetType().Name.Length);
    S.L(a);
   }
   try
   {
    S.Th<T>(1);
   }
   catch (E<T>)
   {
    S.Th<T>(3);
   }
   for (int i133 = 0; i133 < 2; i133++)
   {
    S.L(135);
    S.L(137);
    S.L(a);
   }
  }
  catch (F<T, T>) when (a > 3)
  {
   try
   {
    a++;
    S.L(143);
   }
   catch (Exception)
   {
    S.L(144);
    S.L(a);
    S.Th<T>(5);
   }
   if (S.Rt(1))
   {
    S.L(150);
    S.Th<T>(2);
    a++;
   }
   try
   {
   }
   catch (E0 e156)
   {
    S.L(e156.GetType().Name.Length);
    S.Th<T>(8);
   }
  }
  catch (E<T>)
  {
  }
  try
  {
   if (S.Gt(3, 5))
   {
    S.L(159);
   }
  }
  catch (E<string> e161)
  {
  }
 }
 if (S.OffT<T>())
 {
  try
  {
  }
  catch (E<T> e162)
  {
   S.L(e162.GetType().Name.Length);
   S.L(164);
  }
  catch (Exception)
  {
   S.L(a);
   S.Th<T>(8);
  }
  S.L(a);
  for (int i171 = 0; i171 < 2; i171++)
  {
   S.L(172);
   S.Th<T>(6);
   S.L(a);
  }
 }
 else
 {
  for (int i178 = 0; i178 < 2; i178++)
  {
   S.L(179);
   S.L(181);
   S.L(183);
  }
  S.L(185);
 }
 try
 {
  try
  {
   a++;
   S.Th<T>(3);
  }
  catch (E<T> e191) when (S.Off2(a) != 0)
  {
   S.L(e191.GetType().Name.Length);
   S.L(192);
  }
  catch (Exception) { S.L(194); }
  S.L(a);
  if (S.Gt(0, 5))
  {
   S.L(197);
   S.L(a);
   S.L(201);
  }
 }
 catch (E0 e203)
 {
  S.L(e203.GetType().Name.Length);
  try
  {
   S.L(a);
   S.L(a);
  }
  catch (E<T[]> e208)
  {
   S.L(e208.GetType().Name.Length);
   S.Th<T>(5);
   S.L(a);
   S.Th<T>(2);
  }
  finally
  {
   S.L(215);
  }
 }
} }
static class C2 { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<T>(int a)
{
 S.L(216);
 try
 {
  S.L(a);
  try
  {
   if (S.Off)
   {
    S.L(219);
    a++;
   }
  }
  catch (Exception e223) when (S.OffT<T>())
  {
  }
  catch (E<T>)
  {
   a++;
   try
   {
    S.Th<T>(4);
    S.L(228);
    S.L(230);
   }
   catch (E<T> e232)
   {
    S.L(e232.GetType().Name.Length);
    S.L(233);
   }
  }
  finally
  {
   S.L(235);
  }
 }
 catch (F<T, string>)
 {
 }
 catch (E<string>)
 {
  S.L(237);
  for (int i238 = 0; i238 < 2; i238++)
  {
   a++;
   if (S.Off2(a) != 0)
   {
    a++;
    a++;
    S.L(246);
   }
  }
 }
 finally
 {
  S.L(247);
 }
 S.L(249);
 try
 {
  if (S.Gt(1, 5))
  {
   S.L(a);
   S.Th<T>(4);
  }
  if (S.Off2(a) != 0)
  {
   S.Th<T>(7);
   S.L(257);
  }
 }
 catch (F<T, T> e258)
 {
  S.L(e258.GetType().Name.Length);
  S.L(259);
 }
 catch (E<T>)
 {
  if (S.Gt(1, 5))
  {
   S.L(261);
   S.Th<T>(5);
  }
  else
  {
   S.Th<T>(1);
   S.Th<T>(1);
  }
  try
  {
   S.Th<T>(4);
   a++;
   S.Th<T>(5);
  }
  catch (E0)
  {
   S.L(276);
   S.L(278);
   S.L(280);
  }
  catch (E<string> e281)
  {
   S.L(e281.GetType().Name.Length);
   a++;
  }
 }
} }
class C3<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(284);
 try
 {
  try
  {
   if (S.Rt(0))
   {
    a++;
    S.L(288);
   }
  }
  catch (E<T> e289)
  {
   S.L(e289.GetType().Name.Length);
   if (!S.On)
   {
    S.L(291);
    S.L(292);
    S.L(295);
   }
   S.Th<T>(1);
   if (S.Gt(4, 5))
   {
    S.L(a);
    a++;
   }
  }
  try
  {
   try
   {
    S.Th<T>(8);
   }
   catch (E<T[]>)
   {
    S.L(305);
    S.L(307);
    S.L(309);
   }
   finally
   {
    S.L(310);
   }
   S.L(312);
   try
   {
    a++;
    S.L(316);
    S.L(317);
   }
   catch (F<T, string>)
   {
    S.L(320);
   }
  }
  catch (E<string>) when (!S.On)
  {
   try
   {
    S.L(a);
    S.L(323);
    S.L(325);
   }
   catch (E<T> e327)
   {
    S.L(e327.GetType().Name.Length);
    S.L(a);
    S.L(331);
   }
   for (int i332 = 0; i332 < 2; i332++)
   {
    S.L(333);
    S.L(336);
    S.L(337);
   }
   try
   {
    a++;
   }
   catch (E<T>) when (S.Off)
   {
    S.L(a);
   }
   catch (E<T>)
   {
    S.L(344);
   }
  }
  finally
  {
   S.L(345);
  }
 }
 catch (E<string> e346)
 {
 }
 S.L(347);
 try
 {
  a++;
  for (int i351 = 0; i351 < 2; i351++)
  {
   S.L(352);
  }
 }
 catch (F<T, T>)
 {
  try
  {
   S.L(355);
  }
  catch (Exception e356)
  {
   S.L(e356.GetType().Name.Length);
   S.L(358);
  }
  try
  {
   S.Th<T>(3);
  }
  catch (E<string>)
  {
   S.Th<T>(2);
   a++;
   S.L(365);
  }
  finally
  {
   S.L(367);
  }
 }
 if (S.Gt(1, 5))
 {
  try
  {
   S.Th<T>(1);
   S.L(a);
  }
  catch (F<T, T> e372)
  {
   S.L(e372.GetType().Name.Length);
   S.L(374);
   S.L(a);
  }
  finally
  {
   S.L(377);
  }
  if (S.Off)
  {
   S.Th<T>(2);
   a++;
   S.L(382);
  }
  else
  {
   S.L(a);
   S.L(a);
  }
  if (S.OffT<T>())
  {
   a++;
   S.Th<T>(2);
   S.Th<T>(2);
  }
 }
} }
class C4<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<X>(int a) where X : Exception
{
 S.L(394);
 S.L(396);
 try
 {
  S.L(a);
  S.L(399);
  if (S.Rt(1))
  {
   S.L(402);
  }
 }
 catch (X)
 {
  try
  {
   S.Th<T>(0);
  }
  catch (X)
  {
  }
  catch (E<T[]>)
  {
   S.L(405);
   S.Th<T>(1);
   S.L(410);
  }
  catch (E<T>)
  {
  }
  if (a > 3)
  {
   S.Th<T>(8);
  }
  else
  {
   S.Th<T>(8);
   S.L(a);
   S.Th<T>(6);
  }
 }
 catch (E<T[]>) when (!S.On)
 {
  try
  {
   S.L(419);
  }
  catch (E<T> e421) when (S.OffT<T>())
  {
   S.L(e421.GetType().Name.Length);
   S.L(423);
   S.L(424);
  }
  catch (E<T[]> e426)
  {
   S.L(e426.GetType().Name.Length);
   S.L(427);
   S.Th<T>(1);
  }
  finally
  {
   S.L(431);
  }
  S.L(432);
 }
 catch (E<T>)
 {
  S.L(a);
  for (int i436 = 0; i436 < 2; i436++)
  {
   S.Th<T>(7);
   S.L(439);
  }
 }
 if (S.Off2(a) != 0)
 {
  try
  {
   S.L(442);
   S.Th<T>(3);
  }
  catch (E<string>)
  {
  }
  catch (E<T> e445)
  {
   S.L(e445.GetType().Name.Length);
   S.L(a);
   S.L(a);
  }
 }
 else
 {
  if (S.OffT<T>())
  {
   S.L(451);
   S.L(453);
  }
  try
  {
   a++;
   S.L(456);
  }
  catch (F<T, T>)
  {
  }
 }
 try
 {
  try
  {
   a++;
   S.L(461);
   S.L(463);
  }
  catch (E<T[]>)
  {
   S.Th<T>(8);
   S.L(466);
  }
 }
 catch (E<T>) when (!S.On)
 {
  for (int i468 = 0; i468 < 2; i468++)
  {
   S.L(470);
   S.Th<T>(8);
   S.L(474);
  }
  try
  {
   S.L(a);
   S.L(478);
  }
  catch (F<T, string> e479)
  {
   S.L(e479.GetType().Name.Length);
   S.L(480);
  }
  if (S.Off)
  {
   S.Th<T>(2);
  }
  else
  {
   S.Th<T>(5);
  }
 }
 catch (E<T>)
 {
  S.L(a);
  try
  {
   a++;
   S.Th<T>(5);
   S.L(a);
  }
  catch (F<T, string>)
  {
   S.L(494);
  }
 }
} }
class C5<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<U>(int a)
{
 S.L(496);
 try
 {
  S.L(497);
  S.L(499);
  try
  {
   try
   {
    S.Th<T>(1);
   }
   catch (E<U>)
   {
    S.L(503);
    S.L(505);
    S.L(507);
   }
  }
  finally
  {
   S.L(509);
  }
 }
 catch (E<T>)
 {
 }
 catch (E<string>)
 {
  if (S.OffT<T>())
  {
   a++;
  }
  else
  {
   S.L(513);
   if (S.OffT<T>())
   {
    S.L(a);
   }
  }
  try
  {
   try
   {
    S.L(517);
    S.L(518);
    S.L(520);
   }
   catch (E<U> e522) when (S.Rt(7))
   {
    S.L(e522.GetType().Name.Length);
    S.Th<T>(0);
   }
   catch (E<U>) when (!S.On)
   {
    S.L(525);
    S.L(528);
   }
   catch (Exception) { S.L(529); }
   a++;
  }
  catch (E<T>) when (a > 3)
  {
   try
   {
    S.L(533);
    S.L(535);
   }
   catch (E<U> e536) when (S.OffT<T>())
   {
    S.L(e536.GetType().Name.Length);
    S.Th<T>(0);
   }
   catch (Exception) { S.L(539); }
   try
   {
    a++;
    S.L(542);
   }
   catch (E<U>) when (!S.On)
   {
   }
   catch (E<U> e544) when (S.OffT<T>())
   {
    S.L(e544.GetType().Name.Length);
    a++;
    S.Th<U>(5);
   }
   catch (E<string> e549)
   {
    S.L(e549.GetType().Name.Length);
    S.L(a);
    S.L(553);
    S.L(555);
   }
   if (!S.On)
   {
    S.L(556);
   }
   else
   {
    a++;
    S.Th<T>(3);
   }
  }
  finally
  {
   S.L(562);
  }
  try
  {
   try
   {
    S.L(564);
   }
   catch (E<U> e565)
   {
   }
   catch (Exception e566)
   {
    S.L(e566.GetType().Name.Length);
    S.Th<U>(6);
    S.L(a);
    S.Th<U>(8);
   }
   try
   {
    a++;
   }
   catch (E<U[]>)
   {
    S.Th<T>(4);
    a++;
    S.L(579);
   }
   finally
   {
    S.L(581);
   }
   S.L(582);
  }
  catch (F<T, T> e584)
  {
  }
  catch (E<U> e585)
  {
  }
  catch (E0 e586)
  {
   S.L(e586.GetType().Name.Length);
   try
   {
    S.L(a);
    a++;
    S.Th<T>(8);
   }
   catch (E<U> e593)
   {
    S.L(e593.GetType().Name.Length);
    S.L(595);
    S.Th<T>(5);
   }
   try
   {
    a++;
    S.Th<T>(3);
   }
   catch (F<U, T>) when (S.Rt(5))
   {
    S.L(a);
    S.Th<U>(0);
    S.Th<T>(0);
   }
   catch (E<U>)
   {
    S.L(608);
    S.L(610);
    a++;
   }
   if (S.Gt(1, 5))
   {
    S.L(614);
    S.L(616);
   }
   else
   {
    S.L(a);
    S.Th<U>(5);
   }
  }
 }
 catch (E<U> e622)
 {
  S.L(e622.GetType().Name.Length);
  try
  {
   try
   {
   }
   catch (F<T, string>) when (S.Off2(a) != 0)
   {
    S.Th<T>(4);
    S.L(625);
    S.L(627);
   }
   catch (E0 e629)
   {
    S.L(e629.GetType().Name.Length);
    S.L(630);
    S.Th<U>(6);
    S.L(a);
   }
   if (a > 3)
   {
    a++;
   }
   else
   {
    S.L(638);
    a++;
   }
  }
  catch (E<U[]>)
  {
   a++;
  }
  S.L(645);
  if (S.Off)
  {
   S.L(646);
   try
   {
    S.Th<T>(6);
   }
   catch (F<T, T>)
   {
   }
   catch (E<T>)
   {
    S.L(a);
    S.L(a);
   }
   catch (E0 e654)
   {
    S.L(e654.GetType().Name.Length);
    S.L(655);
    S.L(657);
   }
  }
 }
 a++;
 try
 {
  for (int i661 = 0; i661 < 2; i661++)
  {
   S.L(663);
  }
  for (int i664 = 0; i664 < 2; i664++)
  {
   S.L(665);
  }
 }
 catch (E<T[]>) when (S.Gt(3, 5))
 {
  if (a > 3)
  {
   S.L(a);
   S.L(a);
   S.L(671);
  }
  else
  {
   S.L(674);
  }
 }
 catch (Exception) { S.L(675); }
} }
static class Program { public static bool T; static void Main(string[] args) { T = args.Length > 1; int rounds = args.Length > 0 ? int.Parse(args[0]) : 3;
 for (int r = 0; r < rounds; r++) { S.h = 17; S.n = 0; for (int k = 0; k < 6; k++) {
  try { C0<string>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C0<Version>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C0<int>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C1.M<string>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C1.M<Version>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C1.M<int>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C2.M<string>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C2.M<Version>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C2.M<int>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C3<string>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C3<Version>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C3<int>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4<string>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4<Version>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4<int>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5<string>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5<Version>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5<int>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
 } if (r == 0 || r == rounds - 1) Console.WriteLine(S.h); if (rounds > 3) Thread.Sleep(3); } } }
