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
 for (int i2 = 0; i2 < 2; i2++)
 {
  try
  {
   try
   {
    S.L(3);
    S.Th<T>(7);
    S.Th<T>(3);
   }
   catch (F<T, T>)
   {
    S.L(9);
    S.L(11);
   }
   catch (Exception)
   {
    a++;
    S.L(a);
   }
   S.Th<T>(4);
   if (S.Rt(2))
   {
    S.L(19);
   }
  }
  catch (E<T> e21)
  {
   S.L(e21.GetType().Name.Length);
   try
   {
    S.Th<T>(0);
    S.L(24);
    S.L(a);
   }
   catch (F<T, string>)
   {
    a++;
    S.Th<T>(8);
   }
   catch (Exception)
   {
    S.L(32);
    S.L(a);
    a++;
   }
   try
   {
    a++;
    S.Th<T>(2);
   }
   catch (E<T[]> e42)
   {
    S.L(e42.GetType().Name.Length);
    S.L(43);
    S.L(a);
    S.L(a);
   }
   catch (Exception)
   {
   }
   S.L(50);
  }
  catch (E<T[]>)
  {
   a++;
   try
   {
    S.L(a);
    S.L(55);
    S.L(57);
   }
   catch (E<T>)
   {
    S.L(59);
   }
   S.L(a);
  }
  try
  {
   try
   {
   }
   catch (E<T> e63)
   {
    S.L(e63.GetType().Name.Length);
    S.L(a);
    S.Th<T>(8);
   }
  }
  finally
  {
   S.L(68);
  }
 }
 try
 {
  S.L(70);
  try
  {
   if (S.Rt(5))
   {
    S.L(72);
    S.Th<T>(1);
   }
   else
   {
    S.L(75);
    a++;
    S.L(a);
   }
   try
   {
    S.L(81);
   }
   catch (E<string> e83)
   {
    S.L(e83.GetType().Name.Length);
    S.L(85);
    S.Th<T>(1);
    S.L(a);
   }
   catch (Exception)
   {
    S.L(a);
   }
   S.L(a);
  }
  catch (E0)
  {
   try
   {
    a++;
    S.L(a);
    S.L(98);
   }
   catch (E<T[]> e100)
   {
   }
   if (S.Gt(3, 5))
   {
    S.L(a);
   }
   else
   {
    S.Th<T>(6);
   }
  }
  finally
  {
   S.L(105);
  }
 }
 finally
 {
  S.L(106);
 }
 try
 {
  try
  {
   a++;
   a++;
  }
  catch (F<T, T>) when (S.Rt(5))
  {
   a++;
   S.Th<T>(8);
  }
  catch (E<T>) when (S.Off)
  {
  }
  catch (Exception) { S.L(115); }
 }
 finally
 {
  S.L(116);
 }
 S.L(a);
} }
class C1<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<X>(int a) where X : Exception
{
 S.L(119);
 if (S.Gt(3, 5))
 {
  a++;
  try
  {
   try
   {
    S.L(123);
    S.Th<T>(5);
   }
   catch (E<string> e126) when (S.Off2(a) != 0)
   {
    S.L(e126.GetType().Name.Length);
    a++;
    S.L(129);
    S.L(a);
   }
   catch (Exception) { S.L(133); }
  }
  catch (E<T> e134)
  {
   S.L(e134.GetType().Name.Length);
   if (a > 1)
   {
    S.L(a);
   }
   else
   {
    S.Th<T>(8);
    S.L(139);
   }
  }
  try
  {
   if (S.Off)
   {
    S.L(141);
    S.Th<T>(5);
   }
   else
   {
    S.Th<T>(2);
    S.Th<T>(1);
   }
   for (int i149 = 0; i149 < 2; i149++)
   {
    S.Th<T>(6);
   }
   try
   {
    S.L(152);
    a++;
    a++;
   }
   catch (E<T> e158) when (S.Off)
   {
    S.L(e158.GetType().Name.Length);
    S.L(159);
   }
   catch (X e161) when (!S.On)
   {
    S.L(e161.GetType().Name.Length);
    S.Th<T>(1);
   }
   catch (Exception) { S.L(164); }
  }
  catch (F<T, string>)
  {
   if (S.Off2(a) != 0)
   {
    S.L(165);
    S.L(a);
    S.L(169);
   }
   else
   {
    S.L(a);
    S.L(174);
   }
   S.L(176);
  }
  catch (X e177)
  {
   S.L(e177.GetType().Name.Length);
   for (int i178 = 0; i178 < 2; i178++)
   {
    S.Th<T>(7);
    S.L(181);
   }
   try
   {
    S.Th<T>(3);
    S.L(186);
    S.L(188);
   }
   catch (F<T, T>)
   {
    S.L(a);
    S.L(192);
    S.L(a);
   }
   catch (E<T>)
   {
    a++;
   }
   S.L(a);
  }
 }
 else
 {
  a++;
  if (a > 2)
  {
   try
   {
    S.L(201);
    a++;
    S.Th<T>(0);
   }
   catch (Exception)
   {
    S.L(208);
   }
  }
  else
  {
   if (S.OffT<T>())
   {
    S.L(210);
   }
   S.L(211);
  }
  if (S.Off2(a) != 0)
  {
   if (S.Gt(4, 5))
   {
    S.L(214);
   }
   if (S.OffT<T>())
   {
    a++;
    S.L(a);
    S.L(220);
   }
   else
   {
    S.Th<T>(4);
   }
  }
  else
  {
   if (S.Gt(2, 5))
   {
    a++;
   }
  }
 }
 S.L(225);
 S.L(228);
 S.L(229);
} }
class C2<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<U>(int a)
{
 S.L(231);
 try
 {
  try
  {
   try
   {
    S.L(a);
    S.L(a);
   }
   catch (E<T>)
   {
   }
  }
  catch (F<T, string>)
  {
   S.L(237);
  }
 }
 catch (E<string>) when (S.Off)
 {
  try
  {
   S.L(239);
   try
   {
    S.L(240);
    a++;
    S.L(a);
   }
   catch (E<U[]>)
   {
    S.L(246);
   }
   catch (E<T>)
   {
    S.L(248);
    S.L(250);
    S.L(252);
   }
   for (int i254 = 0; i254 < 2; i254++)
   {
    a++;
   }
  }
  catch (E<string> e257)
  {
   S.L(e257.GetType().Name.Length);
   if (S.Off)
   {
    S.Th<T>(0);
   }
   else
   {
    S.L(261);
    S.Th<U>(1);
   }
   try
   {
    S.L(a);
    a++;
    a++;
   }
   catch (F<U, T>)
   {
    S.L(271);
    S.Th<U>(3);
    a++;
   }
   catch (E<U[]>)
   {
    S.L(276);
    S.Th<T>(6);
   }
   try
   {
    a++;
   }
   catch (E<T> e282)
   {
    S.L(e282.GetType().Name.Length);
    S.Th<U>(3);
   }
   catch (E<U>)
   {
    S.L(a);
    S.L(288);
   }
  }
  finally
  {
   S.L(289);
  }
  if (S.Rt(2))
  {
   try
   {
    S.Th<T>(8);
    S.L(a);
   }
   catch (E<U> e294)
   {
    S.L(e294.GetType().Name.Length);
    a++;
    S.L(a);
   }
   try
   {
    a++;
    S.L(301);
   }
   catch (E<U[]> e303)
   {
    S.L(e303.GetType().Name.Length);
    S.L(a);
   }
   S.Th<U>(7);
  }
  S.Th<T>(6);
 }
 catch (E<U> e310)
 {
  S.L(e310.GetType().Name.Length);
  try
  {
   S.L(312);
  }
  catch (E<string> e313)
  {
   S.L(e313.GetType().Name.Length);
   try
   {
    S.L(a);
    S.L(a);
    S.L(319);
   }
   catch (E<string>)
   {
    S.L(320);
   }
   finally
   {
    S.L(322);
   }
   try
   {
    S.L(324);
   }
   catch (E<T> e325)
   {
    S.L(e325.GetType().Name.Length);
    S.L(327);
    S.L(328);
   }
   finally
   {
    S.L(330);
   }
   for (int i331 = 0; i331 < 2; i331++)
   {
    S.Th<T>(0);
    S.L(334);
    a++;
   }
  }
  catch (E<T> e338)
  {
   S.L(e338.GetType().Name.Length);
   if (S.Off2(a) != 0)
   {
    a++;
    S.L(342);
   }
   try
   {
    S.L(343);
    S.L(345);
   }
   catch (Exception)
   {
    S.L(a);
    a++;
   }
  }
  finally
  {
   S.L(351);
  }
  try
  {
   for (int i352 = 0; i352 < 2; i352++)
   {
    S.L(354);
    a++;
    S.L(358);
   }
  }
  catch (E<T>) when (S.Off2(a) != 0)
  {
   try
   {
    a++;
    a++;
    S.L(a);
   }
   catch (E<U[]> e365)
   {
    S.L(e365.GetType().Name.Length);
    a++;
   }
   catch (E<U>)
   {
   }
   for (int i368 = 0; i368 < 2; i368++)
   {
    S.L(370);
    S.L(371);
    S.L(374);
   }
  }
  catch (Exception) { S.L(375); }
  for (int i376 = 0; i376 < 2; i376++)
  {
   try
   {
    S.L(a);
   }
   catch (Exception) when (S.Off)
   {
    a++;
    S.L(382);
   }
   catch (E<U> e383) when (S.On)
   {
   }
   catch (E<T>)
   {
    a++;
    a++;
   }
   try
   {
    a++;
   }
   catch (E<U>)
   {
    S.L(391);
    S.L(392);
   }
   S.Th<U>(4);
  }
 }
 for (int i396 = 0; i396 < 2; i396++)
 {
  if (S.OffT<U>())
  {
   if (S.Gt(1, 5))
   {
    a++;
    a++;
    S.L(a);
   }
   try
   {
    S.L(a);
    a++;
   }
   catch (E<string>) when (S.Gt(0, 5))
   {
    a++;
    S.L(410);
   }
   catch (E<T[]> e411)
   {
   }
   catch (E<U[]> e412)
   {
   }
  }
  else
  {
   if (S.On)
   {
    S.L(413);
   }
   else
   {
    S.L(416);
    S.Th<U>(4);
   }
  }
  try
  {
   try
   {
    S.L(a);
   }
   catch (E<T>)
   {
    S.L(422);
    S.Th<T>(1);
    S.L(a);
   }
   catch (E<U>)
   {
    a++;
    S.L(429);
    S.L(a);
   }
   finally
   {
    S.L(433);
   }
  }
  catch (E<T>)
  {
   try
   {
    S.Th<U>(5);
    S.L(436);
    S.L(a);
   }
   catch (E<string> e440)
   {
    S.L(e440.GetType().Name.Length);
    S.L(441);
    S.L(443);
   }
   catch (E0)
   {
    S.L(a);
    S.L(448);
    S.L(449);
   }
   a++;
  }
  catch (Exception e453)
  {
   S.L(e453.GetType().Name.Length);
   a++;
   if (S.Gt(0, 5))
   {
    S.L(456);
    S.L(459);
    S.L(461);
   }
  }
 }
 try
 {
  try
  {
   S.L(a);
  }
  catch (E<U[]>)
  {
   S.Th<T>(5);
   S.L(466);
   S.L(468);
  }
  finally
  {
   S.L(470);
  }
 }
 catch (E0 e471)
 {
  S.L(e471.GetType().Name.Length);
  try
  {
   S.L(473);
  }
  finally
  {
   S.L(474);
  }
  if (S.OffT<T>())
  {
   a++;
   S.L(478);
  }
  else
  {
   S.L(479);
   S.L(482);
  }
  try
  {
  }
  finally
  {
   S.L(483);
  }
 }
 catch (E<U>)
 {
  try
  {
   a++;
  }
  catch (E<T> e486)
  {
   S.L(e486.GetType().Name.Length);
   S.Th<T>(5);
  }
  for (int i489 = 0; i489 < 2; i489++)
  {
   S.L(490);
   S.Th<T>(8);
   S.L(a);
  }
 }
 finally
 {
  S.L(496);
 }
 if (!S.On)
 {
  try
  {
   S.Th<U>(5);
   S.L(500);
  }
  catch (E<T[]>) when (S.Off)
  {
   a++;
   S.L(503);
  }
  catch (E<U> e505)
  {
   S.L(e505.GetType().Name.Length);
   S.L(a);
   a++;
   S.Th<U>(6);
  }
  finally
  {
   S.L(512);
  }
  if (S.Off2(a) != 0)
  {
   S.L(a);
   S.L(515);
   S.Th<U>(4);
  }
  S.Th<T>(4);
 }
} }
class C3<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<U>(int a)
{
 S.L(521);
 S.L(523);
 for (int i524 = 0; i524 < 2; i524++)
 {
  if (S.Rt(5))
  {
   S.Th<T>(5);
   S.L(527);
  }
  S.L(529);
 }
 if (S.Off2(a) != 0)
 {
  try
  {
   S.Th<U>(7);
   S.L(533);
   S.L(535);
  }
  catch (E0 e537) when (S.Off)
  {
   S.L(e537.GetType().Name.Length);
   S.L(538);
   S.L(a);
  }
  catch (Exception) { S.L(542); }
  a++;
 }
} }
class C4<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(545);
 for (int i546 = 0; i546 < 2; i546++)
 {
  if (a > 3)
  {
   if (S.Gt(2, 5))
   {
    a++;
    S.L(550);
   }
   try
   {
    a++;
    S.Th<T>(5);
    S.L(a);
   }
   catch (F<T, string>)
   {
    a++;
    S.L(560);
    S.L(562);
   }
  }
  try
  {
   try
   {
    S.Th<T>(1);
    S.L(a);
   }
   catch (E<string>)
   {
    S.L(a);
   }
   catch (E<T>)
   {
    S.Th<T>(6);
   }
   try
   {
    S.L(571);
   }
   catch (E0 e573)
   {
    S.L(e573.GetType().Name.Length);
    a++;
    S.L(577);
   }
   catch (F<T, T>)
   {
    S.L(578);
    S.L(581);
    a++;
   }
   if (S.Off2(a) != 0)
   {
    S.L(585);
    S.L(587);
   }
   else
   {
    S.L(588);
    S.L(591);
    S.L(593);
   }
  }
  catch (E<T> e594) when (S.Off)
  {
   S.L(e594.GetType().Name.Length);
   if (S.Off)
   {
    S.L(596);
    S.L(598);
    a++;
   }
  }
  catch (F<T, string> e601)
  {
   S.L(e601.GetType().Name.Length);
   if (S.Off)
   {
    a++;
    S.L(a);
   }
   try
   {
    S.L(a);
    S.L(608);
   }
   finally
   {
    S.L(610);
   }
   if (S.OffT<T>())
   {
    S.L(a);
    S.L(613);
   }
  }
  catch (Exception e615)
  {
   S.L(e615.GetType().Name.Length);
   if (S.Rt(2))
   {
    S.Th<T>(7);
    S.Th<T>(2);
   }
   else
   {
    S.Th<T>(2);
    a++;
   }
   S.Th<T>(1);
  }
  S.L(626);
 }
 S.L(628);
 try
 {
  for (int i630 = 0; i630 < 2; i630++)
  {
   a++;
   S.L(633);
   S.L(636);
  }
  for (int i637 = 0; i637 < 2; i637++)
  {
   a++;
   S.L(a);
  }
 }
 catch (E<T> e642)
 {
  S.L(e642.GetType().Name.Length);
  try
  {
   S.L(a);
   S.L(645);
  }
  catch (E<T> e647)
  {
   S.L(e647.GetType().Name.Length);
   S.Th<T>(8);
   a++;
  }
  catch (E<T[]> e652)
  {
   S.L(e652.GetType().Name.Length);
   a++;
   S.L(a);
   S.L(657);
  }
  S.L(a);
 }
 catch (E<string>)
 {
  if (S.Off2(a) != 0)
  {
   S.L(661);
   S.L(663);
  }
  else
  {
   S.Th<T>(6);
   S.Th<T>(0);
   S.L(669);
  }
  try
  {
   S.Th<T>(2);
   S.Th<T>(4);
  }
  catch (F<T, T> e675) when (S.Gt(1, 5))
  {
   S.L(e675.GetType().Name.Length);
   S.L(676);
   S.L(679);
  }
  catch (Exception) { S.L(680); }
  S.L(a);
 }
 S.L(683);
 try
 {
  if (S.Gt(4, 5))
  {
   S.L(a);
  }
  else
  {
   a++;
  }
  try
  {
   S.L(689);
  }
  catch (E<T[]> e691)
  {
   S.L(e691.GetType().Name.Length);
   S.L(692);
   S.Th<T>(3);
  }
  finally
  {
   S.L(696);
  }
 }
 catch (E<T> e697)
 {
 }
} }
class C5<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<X>(int a) where X : Exception
{
 S.L(698);
 try
 {
 }
 catch (F<T, string> e699) when (S.Off)
 {
  S.L(e699.GetType().Name.Length);
  try
  {
   try
   {
    S.L(a);
    S.Th<T>(0);
    S.Th<T>(1);
   }
   catch (E0) when (S.Off)
   {
    S.L(706);
    S.L(709);
   }
   catch (F<T, string>)
   {
    S.L(711);
    S.Th<T>(4);
    S.L(715);
   }
   catch (E0)
   {
    a++;
    S.L(718);
   }
   try
   {
    S.Th<T>(1);
   }
   catch (E<T> e722) when (a > 2)
   {
    S.L(e722.GetType().Name.Length);
    S.L(724);
   }
   catch (Exception) { S.L(725); }
  }
  catch (F<T, string>)
  {
   S.Th<T>(5);
  }
  catch (E<T> e728)
  {
   S.L(e728.GetType().Name.Length);
   a++;
   try
   {
    S.L(a);
   }
   catch (E<T>)
   {
   }
   finally
   {
    S.L(733);
   }
  }
  try
  {
   try
   {
    S.L(734);
   }
   catch (E<T> e736)
   {
    S.L(e736.GetType().Name.Length);
    S.L(737);
    S.Th<T>(2);
    S.Th<T>(0);
   }
   catch (E<T[]>)
   {
    a++;
    S.L(745);
    a++;
   }
   S.L(749);
   if (S.On)
   {
    S.L(752);
   }
  }
  catch (E<string>)
  {
  }
  catch (E<T> e753)
  {
   S.L(e753.GetType().Name.Length);
   try
   {
    a++;
    S.Th<T>(8);
    S.L(758);
   }
   finally
   {
    S.L(760);
   }
   S.L(762);
  }
  S.L(a);
 }
 catch (E<string>)
 {
  try
  {
   try
   {
    S.Th<T>(6);
    S.L(768);
    S.L(a);
   }
   catch (F<T, T>)
   {
   }
   catch (E<T[]>)
   {
    S.Th<T>(2);
   }
   catch (Exception)
   {
    S.L(773);
    a++;
    S.L(a);
   }
  }
  catch (E0) when (S.Off2(a) != 0)
  {
   if (S.Off)
   {
    S.L(779);
    a++;
   }
  }
  catch (Exception) { S.L(783); }
  a++;
 }
 if (a > 2)
 {
  S.L(a);
 }
 try
 {
  a++;
  try
  {
   S.L(790);
  }
  catch (E<T>) when (S.Off)
  {
  }
  catch (Exception) { S.L(792); }
  S.L(794);
 }
 catch (E<string>)
 {
  try
  {
   S.L(a);
   S.Th<T>(5);
  }
  catch (E<T>)
  {
   S.L(799);
  }
 }
 finally
 {
  S.L(801);
 }
 if (!S.On)
 {
  S.L(803);
  for (int i804 = 0; i804 < 2; i804++)
  {
   a++;
   S.L(807);
  }
  S.L(809);
 }
} }
static class Program { public static bool T; static void Main(string[] args) { T = args.Length > 1; int rounds = args.Length > 0 ? int.Parse(args[0]) : 3;
 for (int r = 0; r < rounds; r++) { S.h = 17; S.n = 0; for (int k = 0; k < 6; k++) {
  try { C0.M<string>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C0.M<Version>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C0.M<int>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C1<string>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C1<Version>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C1<int>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C2<string>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C2<Version>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C2<int>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3<string>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3<Version>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3<int>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C4<string>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C4<Version>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C4<int>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5<string>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5<Version>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5<int>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
 } if (r == 0 || r == rounds - 1) Console.WriteLine(S.h); if (rounds > 3) Thread.Sleep(3); } } }
