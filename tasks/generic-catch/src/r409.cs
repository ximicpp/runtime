using System; using System.Runtime.CompilerServices; using System.Threading;
class E0 : Exception { } class E<T> : Exception { } class F<T,U> : E<T> { }
static class S { public static ulong h = 17; public static int n; public static bool On => true; public static bool Off => false; public static bool Gt(int x, int y) => x > y;
 public static bool OffT<T>() => typeof(T) == typeof(int) && Off; public static bool Rt(int k) => (n++ * 7 + k) % 3 != 0;
 [MethodImpl(MethodImplOptions.NoInlining)] public static void L(int x) { h = h * 31 + (ulong)x; if (Program.T) Console.Write(x + " "); }
 [MethodImpl(MethodImplOptions.NoInlining)] public static void Th<T>(int k) { L(1000 + k); switch ((uint)(n++ + k) % 6) { case 0: throw new E<T>(); case 1: throw new F<T, string>(); case 2: throw new E0(); case 3: throw new E<object>(); } }
 public static int Off2(int x) { if (Off) return x; return 0; } public static void Die() => throw new E0(); }
class C0<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<X>(int a) where X : Exception
{
 S.L(1);
 for (int i2 = 0; i2 < 2; i2++)
 {
  try
  {
   S.L(a);
   S.L(6);
   try
   {
    S.Th<T>(5);
    a++;
   }
   finally
   {
    S.L(11);
   }
  }
  catch (E<T> e12) when (a > 3)
  {
   S.L(e12.GetType().Name.Length);
   try
   {
    S.L(14);
    S.Th<T>(6);
   }
   catch (E<T>)
   {
    S.L(18);
    S.L(a);
   }
   try
   {
    S.L(21);
   }
   finally
   {
    S.L(23);
   }
  }
  catch (F<T, T> e24)
  {
   S.L(e24.GetType().Name.Length);
   a++;
   a++;
  }
  catch (F<T, string>)
  {
   try
   {
   }
   catch (X)
   {
    S.Th<T>(1);
    S.L(31);
   }
   catch (E0)
   {
    S.L(34);
    S.L(36);
   }
   S.Th<T>(1);
  }
  S.Th<T>(0);
 }
 try
 {
 }
 catch (F<T, string>)
 {
 }
 catch (F<T, T> e41) when (S.Off)
 {
  S.L(e41.GetType().Name.Length);
  S.L(43);
  try
  {
   S.L(a);
  }
  catch (E0 e46)
  {
   S.L(e46.GetType().Name.Length);
   a++;
   S.Th<T>(1);
  }
  catch (E<string>)
  {
  }
  try
  {
   S.L(a);
   a++;
   S.L(a);
  }
  catch (E<T[]> e57)
  {
   S.L(e57.GetType().Name.Length);
   S.L(58);
   S.Th<T>(6);
  }
 }
 catch (E<T> e62)
 {
  S.L(e62.GetType().Name.Length);
  try
  {
   S.Th<T>(7);
  }
  catch (E<string> e65)
  {
   S.L(e65.GetType().Name.Length);
   a++;
   S.Th<T>(4);
  }
  catch (X)
  {
   S.L(70);
   S.L(72);
   S.L(a);
  }
  try
  {
   S.L(a);
   a++;
   S.L(81);
  }
  finally
  {
   S.L(82);
  }
  S.L(83);
 }
 S.L(a);
} }
static class C1 { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<T>(int a)
{
 S.L(87);
 try
 {
  try
  {
   a++;
   try
   {
    S.L(90);
    a++;
   }
   catch (E<T> e94)
   {
    S.L(e94.GetType().Name.Length);
    S.L(96);
   }
   catch (E<T[]>)
   {
    S.L(97);
    a++;
   }
  }
  catch (E<T>)
  {
   try
   {
    S.L(102);
   }
   catch (E<T[]>) when (!S.On)
   {
    S.L(104);
    S.Th<T>(3);
   }
   catch (F<T, string> e107)
   {
    S.L(e107.GetType().Name.Length);
    S.L(108);
    S.L(111);
   }
   catch (F<T, T>)
   {
    S.L(113);
    a++;
   }
   try
   {
    S.Th<T>(8);
    a++;
   }
   catch (F<T, string> e120) when (S.On)
   {
   }
   catch (Exception)
   {
    S.L(a);
   }
  }
  catch (E<T[]>)
  {
   try
   {
    S.Th<T>(2);
   }
   catch (E<T> e125) when (S.Gt(2, 5))
   {
    S.L(e125.GetType().Name.Length);
    S.L(126);
    S.L(129);
    S.L(130);
   }
   catch (E<T> e132)
   {
    S.L(e132.GetType().Name.Length);
    S.L(a);
    S.L(135);
   }
   if (S.Gt(4, 5))
   {
    S.L(138);
   }
   if (S.On)
   {
    S.L(a);
   }
  }
  catch (E<string>) when (S.On)
  {
   for (int i141 = 0; i141 < 2; i141++)
   {
    a++;
    a++;
   }
   S.L(146);
   try
   {
    a++;
    a++;
    S.L(152);
   }
   catch (F<T, T>)
   {
    S.Th<T>(1);
   }
  }
  try
  {
   try
   {
    S.L(a);
   }
   catch (E<string>)
   {
    a++;
    S.Th<T>(2);
   }
   finally
   {
    S.L(162);
   }
   try
   {
   }
   catch (E<T[]>) when (S.Gt(3, 5))
   {
    S.L(163);
   }
   catch (Exception) { S.L(165); }
   S.L(a);
  }
  catch (E<T> e168)
  {
   S.L(e168.GetType().Name.Length);
   try
   {
    a++;
    S.L(171);
   }
   catch (E<T[]>)
   {
    S.L(174);
    S.L(176);
    S.L(a);
   }
   finally
   {
    S.L(179);
   }
   try
   {
    a++;
    S.Th<T>(5);
   }
   catch (E<T>)
   {
    a++;
   }
   catch (E<T[]>)
   {
    S.L(187);
    S.L(a);
    S.L(a);
   }
  }
 }
 catch (E<T[]> e192)
 {
  S.L(e192.GetType().Name.Length);
  try
  {
   a++;
   if (S.Rt(3))
   {
    S.L(a);
    S.L(197);
    a++;
   }
   try
   {
    S.L(202);
   }
   catch (E<string>)
   {
    S.L(203);
   }
   catch (E<T[]>)
   {
    S.Th<T>(0);
    S.Th<T>(7);
    S.L(a);
   }
  }
  catch (Exception)
  {
   try
   {
    a++;
    a++;
    S.Th<T>(6);
   }
   finally
   {
    S.L(217);
   }
   try
   {
    a++;
    S.L(a);
   }
   finally
   {
    S.L(222);
   }
  }
 }
 S.Th<T>(1);
 S.L(225);
 S.L(228);
 try
 {
  try
  {
  }
  catch (E0)
  {
   S.L(229);
   a++;
   S.L(234);
  }
  S.L(236);
  try
  {
   S.Th<T>(5);
   S.Th<T>(4);
   S.L(241);
  }
  catch (E<string>)
  {
   S.L(244);
  }
  finally
  {
   S.L(245);
  }
 }
 catch (F<T, T>) when (a > 1)
 {
  try
  {
   S.L(a);
  }
  catch (E<T> e248)
  {
   S.L(e248.GetType().Name.Length);
   S.L(250);
   S.L(252);
  }
  catch (E<T[]>) when (S.Gt(4, 5))
  {
   S.Th<T>(4);
  }
  catch (Exception)
  {
   S.L(255);
   S.L(258);
   S.L(a);
  }
  finally
  {
   S.L(261);
  }
  if (S.Off)
  {
   S.L(262);
   S.L(a);
   S.L(266);
  }
 }
 catch (E<T>)
 {
  if (!S.On)
  {
   a++;
   S.Th<T>(3);
   S.L(a);
  }
  try
  {
  }
  catch (F<T, T> e274)
  {
   S.L(e274.GetType().Name.Length);
   S.L(275);
   S.Th<T>(6);
   S.L(279);
  }
 }
 finally
 {
  S.L(281);
 }
} }
static class C2 { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<T>(int a)
{
 S.L(282);
 if (S.OffT<T>())
 {
  S.Th<T>(2);
  if (S.OffT<T>())
  {
   S.L(286);
   try
   {
    S.Th<T>(0);
   }
   catch (E<T>)
   {
    a++;
   }
   for (int i291 = 0; i291 < 2; i291++)
   {
    S.L(293);
   }
  }
  else
  {
   S.L(a);
  }
 }
 else
 {
  for (int i296 = 0; i296 < 2; i296++)
  {
   try
   {
   }
   catch (E<T> e297)
   {
    S.L(e297.GetType().Name.Length);
    S.L(299);
    a++;
    S.Th<T>(6);
   }
  }
 }
 S.L(304);
 S.L(a);
} }
static class C3 { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<T>(int a)
{
 S.L(308);
 try
 {
  if (S.Rt(7))
  {
   S.L(310);
   if (a > 2)
   {
    S.L(a);
    a++;
   }
   if (S.OffT<T>())
   {
    S.L(315);
    S.L(317);
    a++;
   }
  }
  else
  {
   if (!S.On)
   {
    S.L(322);
    S.Th<T>(4);
   }
   try
   {
    a++;
   }
   catch (E<T>) when (S.Gt(0, 5))
   {
    a++;
    S.Th<T>(6);
    S.L(331);
   }
   catch (E<T>)
   {
    S.L(a);
    S.L(336);
    S.L(a);
   }
   finally
   {
    S.L(339);
   }
  }
  S.L(340);
 }
 catch (F<T, T>)
 {
  if (S.Off)
  {
   if (a > 0)
   {
    S.Th<T>(3);
   }
  }
 }
 catch (E<T> e344)
 {
  S.L(e344.GetType().Name.Length);
  S.L(345);
  S.L(a);
 }
 finally
 {
  S.L(349);
 }
 if (S.Off)
 {
  try
  {
   if (S.Off)
   {
    S.L(a);
    a++;
   }
   try
   {
    S.Th<T>(4);
    S.Th<T>(0);
   }
   catch (E<T>)
   {
    S.L(359);
    S.Th<T>(7);
   }
   catch (E<string>)
   {
    S.Th<T>(1);
    a++;
   }
  }
  catch (E<T> e366) when (S.Gt(2, 5))
  {
   S.L(e366.GetType().Name.Length);
   for (int i367 = 0; i367 < 2; i367++)
   {
    S.Th<T>(4);
   }
  }
  catch (E<T>)
  {
   S.Th<T>(0);
   S.L(372);
   if (S.On)
   {
    S.L(a);
   }
  }
  a++;
  try
  {
   S.L(378);
  }
  catch (E<T> e380)
  {
   S.L(e380.GetType().Name.Length);
   try
   {
    S.L(a);
    S.L(a);
    S.L(a);
   }
   catch (F<T, T> e387) when (S.Off2(a) != 0)
   {
    S.L(e387.GetType().Name.Length);
    S.L(389);
   }
   catch (F<T, T>) when (S.Off)
   {
    a++;
    S.L(a);
   }
   catch (Exception) { S.L(394); }
   if (S.Off2(a) != 0)
   {
    S.L(395);
    a++;
    S.L(400);
   }
  }
 }
 else
 {
  try
  {
   try
   {
    S.L(a);
    S.Th<T>(4);
   }
   catch (E<T>)
   {
    S.L(a);
    S.L(408);
   }
   try
   {
    S.L(409);
   }
   catch (E<T>) when (S.Off2(a) != 0)
   {
    S.L(411);
    S.L(413);
    S.L(a);
   }
   catch (E<T[]> e417)
   {
    S.L(e417.GetType().Name.Length);
    S.L(a);
    S.L(420);
   }
   finally
   {
    S.L(422);
   }
  }
  catch (E<T>) when (S.Off)
  {
   try
   {
   }
   catch (E<T[]>)
   {
    S.Th<T>(3);
   }
   if (S.Off2(a) != 0)
   {
    S.L(a);
    S.L(428);
   }
  }
  catch (Exception) { S.L(429); }
  try
  {
  }
  catch (Exception)
  {
  }
  S.Th<T>(1);
 }
 try
 {
  try
  {
   if (S.Gt(4, 5))
   {
    a++;
   }
   S.L(435);
   S.L(437);
  }
  catch (E<string>)
  {
   S.Th<T>(2);
  }
  catch (E<T>)
  {
   try
   {
    S.L(440);
    a++;
    S.L(445);
   }
   catch (Exception e446)
   {
   }
   S.L(447);
  }
  try
  {
  }
  catch (E<T[]>)
  {
   try
   {
    a++;
   }
   catch (E<T[]>)
   {
    S.L(451);
    S.L(453);
   }
   catch (E<T>)
   {
    S.L(455);
    S.L(457);
   }
  }
  catch (E<T>)
  {
   if (S.On)
   {
    S.L(460);
    S.L(461);
   }
  }
  finally
  {
   S.L(463);
  }
  try
  {
   try
   {
    S.Th<T>(5);
   }
   catch (E<T> e466)
   {
    S.L(e466.GetType().Name.Length);
    S.Th<T>(0);
    S.L(470);
   }
   if (S.Rt(5))
   {
    S.Th<T>(4);
    S.L(a);
    S.L(a);
   }
   try
   {
    S.L(478);
    S.L(479);
    S.Th<T>(5);
   }
   catch (E<T[]> e483)
   {
   }
   catch (E<T>)
   {
    S.L(484);
   }
  }
  catch (E<T> e486)
  {
   S.L(e486.GetType().Name.Length);
   try
   {
    S.L(487);
   }
   catch (E<T[]>)
   {
    S.L(a);
    S.L(491);
    S.L(493);
   }
   catch (Exception)
   {
    a++;
   }
   finally
   {
    S.L(497);
   }
   try
   {
    S.L(a);
    S.L(a);
   }
   catch (F<T, string> e502)
   {
    S.L(e502.GetType().Name.Length);
    S.Th<T>(5);
    S.L(506);
    S.L(a);
   }
   catch (E0)
   {
    S.L(510);
    a++;
    S.L(a);
   }
   try
   {
    S.L(515);
    S.L(a);
    a++;
   }
   catch (F<T, string>)
   {
    S.L(521);
    S.L(523);
   }
   catch (E<T>)
   {
    S.Th<T>(3);
    S.L(527);
   }
   catch (E0)
   {
    S.L(529);
    S.L(532);
   }
  }
 }
 catch (E<T>)
 {
  try
  {
   S.L(a);
   try
   {
    S.L(536);
    S.Th<T>(8);
    a++;
   }
   catch (E<string>)
   {
    S.L(542);
    S.L(544);
    S.L(546);
   }
   if (a > 2)
   {
    S.L(a);
   }
  }
  catch (F<T, T> e549)
  {
   S.L(e549.GetType().Name.Length);
   try
   {
    a++;
    S.Th<T>(2);
   }
   catch (F<T, string> e554)
   {
    S.L(e554.GetType().Name.Length);
    a++;
   }
   catch (E<T> e557)
   {
    S.L(e557.GetType().Name.Length);
    S.L(558);
    a++;
    S.L(a);
   }
   S.Th<T>(4);
   try
   {
    S.L(566);
   }
   finally
   {
    S.L(568);
   }
  }
  catch (E<T> e569)
  {
   S.L(e569.GetType().Name.Length);
   S.L(a);
  }
  finally
  {
   S.L(572);
  }
 }
 finally
 {
  S.L(573);
 }
 try
 {
  S.L(a);
  try
  {
   S.L(a);
   S.L(a);
  }
  catch (E<T>) when (S.Gt(2, 5))
  {
   S.Th<T>(6);
   S.L(583);
   S.L(a);
  }
  finally
  {
   S.L(586);
  }
  S.Th<T>(3);
 }
 catch (E<T> e589)
 {
  S.L(e589.GetType().Name.Length);
  if (a > 1)
  {
   S.L(a);
   a++;
   S.L(595);
  }
  else
  {
   a++;
   a++;
  }
  for (int i600 = 0; i600 < 2; i600++)
  {
   S.L(a);
   S.Th<T>(3);
   a++;
  }
  try
  {
   S.L(608);
   S.Th<T>(6);
   S.L(a);
  }
  catch (E<T[]>) when (S.Off)
  {
   S.L(a);
   S.L(616);
   S.L(618);
  }
  catch (E<T> e619) when (S.On)
  {
   S.L(e619.GetType().Name.Length);
   S.L(621);
   S.Th<T>(0);
   S.L(a);
  }
  finally
  {
   S.L(626);
  }
 }
} }
class C4<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<U>(int a)
{
 S.L(627);
 if (S.Gt(2, 5))
 {
  try
  {
  }
  catch (E0 e628)
  {
  }
  catch (E<string>)
  {
  }
  try
  {
   try
   {
    a++;
    S.L(632);
    S.Th<T>(2);
   }
   catch (E<string>)
   {
    S.L(a);
    S.Th<U>(4);
    S.L(640);
   }
  }
  finally
  {
   S.L(641);
  }
  S.L(642);
 }
 for (int i644 = 0; i644 < 2; i644++)
 {
  if (S.Off)
  {
   S.L(646);
  }
 }
 if (S.OffT<T>())
 {
  if (!S.On)
  {
   S.L(648);
   a++;
   S.L(a);
  }
 }
} }
static class C5 { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<T>(int a)
{
 S.L(653);
 for (int i654 = 0; i654 < 2; i654++)
 {
  S.L(a);
 }
 try
 {
  try
  {
  }
  catch (F<T, T> e657)
  {
   S.L(e657.GetType().Name.Length);
   try
   {
    S.L(658);
   }
   catch (E<T[]> e660)
   {
    S.L(e660.GetType().Name.Length);
    S.L(661);
    S.Th<T>(7);
   }
   catch (E<T> e665)
   {
    S.L(e665.GetType().Name.Length);
    S.L(667);
   }
   a++;
  }
  catch (F<T, string>) when (S.Off)
  {
   a++;
  }
  if (a > 2)
  {
   try
   {
   }
   catch (F<T, T>)
   {
    a++;
   }
   catch (Exception)
   {
    S.Th<T>(0);
    S.L(677);
   }
   if (S.Rt(2))
   {
    S.L(a);
   }
   S.L(680);
  }
  for (int i682 = 0; i682 < 2; i682++)
  {
   if (S.Rt(6))
   {
    S.L(683);
   }
  }
 }
 finally
 {
  S.L(685);
 }
 for (int i686 = 0; i686 < 2; i686++)
 {
  try
  {
   a++;
   S.Th<T>(5);
   S.L(a);
  }
  catch (E<T[]>)
  {
   S.L(a);
   S.L(a);
  }
  catch (E<T>)
  {
   S.Th<T>(6);
   S.Th<T>(6);
  }
  try
  {
   S.L(701);
   S.L(a);
  }
  catch (E<T>)
  {
   S.Th<T>(6);
   S.L(707);
   S.L(a);
  }
  try
  {
   S.L(712);
  }
  catch (E<T[]>)
  {
   a++;
  }
 }
} }
static class Program { public static bool T; static void Main(string[] args) { T = args.Length > 1; int rounds = args.Length > 0 ? int.Parse(args[0]) : 3;
 for (int r = 0; r < rounds; r++) { S.h = 17; S.n = 0; for (int k = 0; k < 6; k++) {
  try { C0<string>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C0<Version>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C0<int>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C1.M<string>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C1.M<Version>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C1.M<int>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C2.M<string>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C2.M<Version>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C2.M<int>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3.M<string>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3.M<Version>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3.M<int>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4<string>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4<Version>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4<int>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5.M<string>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5.M<Version>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5.M<int>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
 } if (r == 0 || r == rounds - 1) Console.WriteLine(S.h); if (rounds > 3) Thread.Sleep(3); } } }
