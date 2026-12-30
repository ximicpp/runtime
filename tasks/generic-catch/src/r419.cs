using System; using System.Runtime.CompilerServices; using System.Threading;
class E0 : Exception { } class E<T> : Exception { } class F<T,U> : E<T> { }
static class S { public static ulong h = 17; public static int n; public static bool On => true; public static bool Off => false; public static bool Gt(int x, int y) => x > y;
 public static bool OffT<T>() => typeof(T) == typeof(int) && Off; public static bool Rt(int k) => (n++ * 7 + k) % 3 != 0;
 [MethodImpl(MethodImplOptions.NoInlining)] public static void L(int x) { h = h * 31 + (ulong)x; if (Program.T) Console.Write(x + " "); }
 [MethodImpl(MethodImplOptions.NoInlining)] public static void Th<T>(int k) { L(1000 + k); switch ((uint)(n++ + k) % 6) { case 0: throw new E<T>(); case 1: throw new F<T, string>(); case 2: throw new E0(); case 3: throw new E<object>(); } }
 public static int Off2(int x) { if (Off) return x; return 0; } public static void Die() => throw new E0(); }
class C0<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(1);
 try
 {
  S.Th<T>(8);
  S.L(4);
  if (S.Gt(3, 5))
  {
   try
   {
    a++;
    S.L(9);
    S.L(11);
   }
   catch (E<T>)
   {
    S.L(12);
   }
   if (S.Gt(0, 5))
   {
    S.L(a);
    a++;
    S.Th<T>(2);
   }
   S.Th<T>(5);
  }
 }
 catch (E<T[]> e22) when (S.Rt(7))
 {
  S.L(e22.GetType().Name.Length);
  if (S.Off)
  {
   try
   {
    S.Th<T>(4);
    S.Th<T>(1);
   }
   catch (F<T, string>) when (a > 3)
   {
   }
   catch (F<T, string>)
   {
    a++;
    S.L(30);
   }
   catch (F<T, T>)
   {
    S.L(32);
    S.Th<T>(7);
    a++;
   }
   a++;
   try
   {
    S.L(a);
    S.Th<T>(3);
   }
   catch (E<T> e43)
   {
    S.L(e43.GetType().Name.Length);
    S.L(45);
   }
   catch (E0 e46) when (S.Gt(2, 5))
   {
    S.L(e46.GetType().Name.Length);
    a++;
   }
  }
  S.L(49);
 }
 catch (E<T> e51)
 {
  S.L(e51.GetType().Name.Length);
  if (S.Off2(a) != 0)
  {
   try
   {
    S.L(52);
    S.L(55);
    S.L(57);
   }
   catch (E<T> e58)
   {
    S.L(e58.GetType().Name.Length);
    S.Th<T>(3);
    a++;
    S.L(64);
   }
   catch (E0) when (S.Gt(0, 5))
   {
    S.L(a);
    a++;
    a++;
   }
   S.Th<T>(2);
   if (S.Off)
   {
    S.L(73);
   }
  }
  try
  {
   try
   {
    S.L(75);
   }
   catch (E<T>)
   {
    S.Th<T>(7);
   }
   if (S.OffT<T>())
   {
    S.L(79);
    a++;
    S.L(84);
   }
   else
   {
    S.L(85);
   }
  }
  catch (E<T[]>)
  {
   try
   {
    S.Th<T>(6);
    a++;
   }
   catch (E<T> e91)
   {
    S.L(e91.GetType().Name.Length);
    S.L(93);
   }
   catch (Exception) when (S.Off)
   {
    a++;
    S.L(96);
    a++;
   }
   finally
   {
    S.L(100);
   }
   try
   {
    S.L(101);
    S.L(103);
   }
   catch (F<T, T>) when (S.Gt(4, 5))
   {
    a++;
    a++;
   }
   catch (E<T[]> e109) when (S.Rt(4))
   {
    S.L(e109.GetType().Name.Length);
    S.L(111);
    a++;
   }
   catch (E<string>)
   {
    S.Th<T>(0);
   }
  }
  catch (E<T>)
  {
   S.L(116);
  }
 }
 try
 {
  try
  {
   S.L(118);
  }
  finally
  {
   S.L(120);
  }
 }
 catch (F<T, T> e121)
 {
  S.L(e121.GetType().Name.Length);
  S.L(123);
  S.L(125);
  a++;
 }
} }
static class C1 { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<T>(int a)
{
 S.L(128);
 for (int i129 = 0; i129 < 2; i129++)
 {
  if (S.Off)
  {
   if (S.Gt(4, 5))
   {
    S.L(a);
    S.Th<T>(0);
    S.Th<T>(7);
   }
   if (a > 3)
   {
    S.Th<T>(8);
    S.L(139);
    a++;
   }
  }
 }
 a++;
 S.L(a);
 S.Th<T>(7);
 try
 {
  try
  {
   S.L(148);
  }
  catch (E<string>)
  {
   S.L(150);
  }
  catch (E0)
  {
   a++;
  }
 }
 catch (E<T> e154)
 {
  S.L(e154.GetType().Name.Length);
  if (S.Off)
  {
   S.L(155);
  }
  for (int i157 = 0; i157 < 2; i157++)
  {
   S.L(159);
  }
  if (S.Off2(a) != 0)
  {
   S.L(a);
   S.L(162);
   S.L(165);
  }
  else
  {
   S.L(167);
  }
 }
 catch (E<T[]> e168)
 {
  S.L(e168.GetType().Name.Length);
  try
  {
   S.L(169);
  }
  catch (E<T>)
  {
   a++;
  }
  catch (E<T[]>)
  {
   S.Th<T>(2);
   S.L(175);
   S.L(177);
  }
  finally
  {
   S.L(179);
  }
  if (a > 2)
  {
   a++;
   S.L(a);
   S.Th<T>(4);
  }
  if (S.Off)
  {
   S.L(187);
   S.L(a);
  }
  else
  {
   a++;
   a++;
   S.L(194);
  }
 }
 catch (E0 e196)
 {
  S.L(e196.GetType().Name.Length);
  try
  {
   S.L(198);
   S.L(a);
   S.L(a);
  }
  catch (E<T> e203)
  {
   S.L(e203.GetType().Name.Length);
   S.Th<T>(0);
   a++;
   S.L(208);
  }
  if (a > 3)
  {
   S.L(a);
  }
  if (S.Off)
  {
   S.L(213);
   S.L(214);
   S.Th<T>(0);
  }
 }
} }
static class C2 { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<T>(int a)
{
 S.L(218);
 if (S.Gt(2, 5))
 {
  try
  {
   try
   {
    S.L(a);
    a++;
   }
   catch (E<T>)
   {
    a++;
    a++;
   }
  }
  catch (E0 e227)
  {
   S.L(e227.GetType().Name.Length);
   if (S.On)
   {
    S.L(a);
    S.L(231);
   }
   if (!S.On)
   {
    S.L(233);
    S.L(234);
   }
  }
  catch (E<T>)
  {
  }
 }
 else
 {
  if (!S.On)
  {
   a++;
  }
  else
  {
   try
   {
    a++;
    a++;
    S.L(242);
   }
   catch (E<T>)
   {
    S.Th<T>(5);
   }
   catch (E<T[]>)
   {
    S.Th<T>(4);
    S.Th<T>(5);
   }
   if (S.OffT<T>())
   {
    S.L(251);
    S.L(252);
    a++;
   }
  }
 }
 for (int i256 = 0; i256 < 2; i256++)
 {
  try
  {
   S.L(a);
   S.L(a);
  }
  catch (F<T, T>) when (S.Gt(3, 5))
  {
   S.L(261);
   a++;
   S.L(a);
  }
  catch (E<T>)
  {
   S.Th<T>(0);
   a++;
   S.L(271);
  }
  finally
  {
   S.L(273);
  }
 }
 if (S.Gt(2, 5))
 {
  try
  {
   S.L(275);
   S.Th<T>(6);
   a++;
  }
  catch (F<T, string>)
  {
   S.Th<T>(7);
   S.L(282);
  }
  catch (E<string> e284)
  {
   S.L(e284.GetType().Name.Length);
   a++;
   a++;
   S.L(a);
  }
  catch (E<T>)
  {
   S.L(292);
   S.L(294);
  }
  for (int i295 = 0; i295 < 2; i295++)
  {
   S.L(297);
   S.L(299);
   S.L(301);
  }
  try
  {
   S.Th<T>(6);
  }
  finally
  {
   S.L(304);
  }
 }
} }
class C3<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<X>(int a) where X : Exception
{
 S.L(305);
 if (S.Off)
 {
  try
  {
   try
   {
   }
   catch (F<T, T>)
   {
    S.Th<T>(4);
   }
   a++;
   for (int i310 = 0; i310 < 2; i310++)
   {
    S.L(a);
   }
  }
  catch (F<T, string>)
  {
   try
   {
    a++;
   }
   catch (Exception)
   {
    S.Th<T>(8);
   }
   try
   {
    a++;
    S.L(320);
   }
   catch (E<T>) when (S.Off)
   {
    S.Th<T>(6);
    S.L(324);
   }
   catch (E<T>) when (S.Rt(1))
   {
    S.L(325);
    S.L(328);
   }
   catch (Exception) { S.L(329); }
   S.L(331);
  }
  catch (E<T>)
  {
   try
   {
    S.L(a);
    S.Th<T>(8);
    S.L(336);
   }
   catch (F<T, string>)
   {
    S.Th<T>(5);
   }
   try
   {
    S.L(341);
   }
   catch (E<T>)
   {
    S.L(a);
    S.Th<T>(6);
    S.L(346);
   }
   catch (E<T[]>)
   {
    S.L(349);
    S.L(351);
   }
  }
  finally
  {
   S.L(352);
  }
  try
  {
   for (int i353 = 0; i353 < 2; i353++)
   {
    S.L(354);
    S.Th<T>(0);
   }
   if (S.OffT<T>())
   {
    S.L(358);
    S.L(360);
   }
  }
  catch (Exception)
  {
   a++;
   S.Th<T>(0);
   S.Th<T>(1);
  }
  try
  {
   for (int i368 = 0; i368 < 2; i368++)
   {
    S.L(370);
    S.Th<T>(1);
   }
  }
  catch (E0)
  {
   S.L(a);
   S.L(376);
   try
   {
    a++;
   }
   catch (E<T[]>)
   {
    a++;
    a++;
    S.L(383);
   }
   catch (E<T>)
   {
    a++;
   }
  }
  catch (F<T, T>)
  {
  }
 }
 else
 {
  for (int i387 = 0; i387 < 2; i387++)
  {
   S.L(388);
   try
   {
   }
   catch (F<T, string>)
   {
    a++;
    a++;
   }
   catch (Exception e394)
   {
   }
   finally
   {
    S.L(395);
   }
  }
 }
 S.L(a);
 try
 {
  S.L(399);
  S.Th<T>(1);
  try
  {
   try
   {
    S.L(a);
   }
   catch (F<T, T>)
   {
    S.L(405);
   }
   catch (E<T[]>)
   {
    S.L(407);
    S.L(409);
    S.Th<T>(5);
   }
   catch (Exception) when (a > 3)
   {
    S.L(a);
    S.L(a);
    S.L(a);
   }
   if (S.Off2(a) != 0)
   {
    S.L(418);
   }
  }
  catch (E<T[]> e420)
  {
   S.L(e420.GetType().Name.Length);
   try
   {
    S.Th<T>(1);
   }
   catch (Exception)
   {
    S.L(424);
    a++;
   }
  }
 }
 catch (E<string> e427) when (!S.On)
 {
 }
 catch (E<T[]> e428)
 {
 }
 catch (E<T>)
 {
  for (int i429 = 0; i429 < 2; i429++)
  {
   a++;
   try
   {
   }
   catch (E<T> e432)
   {
    S.L(e432.GetType().Name.Length);
    S.L(a);
   }
   try
   {
    S.L(436);
   }
   catch (F<T, string> e437)
   {
    S.L(e437.GetType().Name.Length);
    S.Th<T>(0);
    S.L(a);
   }
   catch (E<T[]> e442)
   {
    S.L(e442.GetType().Name.Length);
    S.L(a);
    S.L(a);
   }
  }
 }
 try
 {
  try
  {
   S.L(447);
   S.L(449);
   S.L(a);
  }
  catch (F<T, T> e453)
  {
   S.L(e453.GetType().Name.Length);
   S.L(455);
  }
  try
  {
   S.L(a);
   S.L(458);
   S.Th<T>(8);
  }
  catch (E<T[]>)
  {
   S.L(462);
   S.L(464);
   S.L(a);
  }
  catch (Exception)
  {
   S.L(a);
   S.L(a);
  }
 }
 catch (E<T> e472)
 {
  S.L(e472.GetType().Name.Length);
  try
  {
   S.L(a);
   S.Th<T>(6);
   S.L(a);
  }
  catch (E0)
  {
   S.Th<T>(1);
   S.L(a);
   S.L(484);
  }
  catch (F<T, T>)
  {
   S.L(485);
   S.Th<T>(4);
   S.L(a);
  }
  a++;
  if (S.On)
  {
   S.Th<T>(6);
   S.Th<T>(4);
  }
 }
 catch (Exception e497)
 {
  S.L(e497.GetType().Name.Length);
  if (S.OffT<T>())
  {
   S.Th<T>(8);
  }
  else
  {
   a++;
  }
  try
  {
   S.L(a);
   S.Th<T>(0);
   S.L(506);
  }
  catch (E<T>)
  {
   S.L(a);
  }
  catch (E<string>)
  {
   S.L(a);
   S.Th<T>(4);
   S.L(515);
  }
 }
 if (a > 3)
 {
  a++;
 }
 a++;
} }
class C4<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<X>(int a) where X : Exception
{
 S.L(520);
 try
 {
  for (int i521 = 0; i521 < 2; i521++)
  {
   if (S.Off2(a) != 0)
   {
    S.L(523);
   }
   if (a > 0)
   {
    S.L(524);
   }
  }
  S.Th<T>(1);
  try
  {
   if (!S.On)
   {
    a++;
   }
  }
  catch (F<T, T>)
  {
   for (int i530 = 0; i530 < 2; i530++)
   {
    S.Th<T>(2);
    S.L(a);
    S.L(a);
   }
  }
 }
 catch (E<T>)
 {
  try
  {
   if (S.OffT<T>())
   {
    S.Th<T>(0);
    a++;
    S.L(542);
   }
  }
  catch (E<T> e543) when (S.Gt(2, 5))
  {
   S.L(e543.GetType().Name.Length);
   S.L(a);
   try
   {
    a++;
    S.L(548);
    S.L(551);
   }
   finally
   {
    S.L(552);
   }
   S.L(554);
  }
  catch (X)
  {
   if (a > 0)
   {
    S.Th<T>(5);
    S.L(558);
    S.L(a);
   }
  }
  catch (E<T>)
  {
   try
   {
    S.L(a);
   }
   catch (F<T, string>)
   {
   }
   catch (E<string>)
   {
    S.L(a);
    S.L(565);
   }
   catch (E<T>)
   {
    S.Th<T>(5);
    S.Th<T>(3);
   }
   if (!S.On)
   {
    a++;
    S.L(a);
   }
   if (S.Off)
   {
    a++;
    S.L(577);
   }
  }
  finally
  {
   S.L(579);
  }
 }
 finally
 {
  S.L(580);
 }
 try
 {
  try
  {
   for (int i581 = 0; i581 < 2; i581++)
   {
    S.L(582);
   }
   try
   {
    S.L(584);
   }
   catch (F<T, T> e586) when (S.Off2(a) != 0)
   {
    S.L(e586.GetType().Name.Length);
    S.Th<T>(2);
   }
   catch (E<T>) when (a > 3)
   {
    S.L(a);
    S.L(a);
   }
   catch (E0)
   {
    a++;
    S.L(a);
    S.L(598);
   }
   finally
   {
    S.L(599);
   }
  }
  catch (F<T, string> e600)
  {
   S.L(e600.GetType().Name.Length);
   try
   {
    S.L(602);
    S.L(a);
   }
   catch (F<T, string> e605)
   {
    S.L(e605.GetType().Name.Length);
    S.Th<T>(6);
    S.L(a);
   }
   try
   {
   }
   catch (E<T>) when (S.Off2(a) != 0)
   {
    S.L(610);
    S.L(613);
    S.Th<T>(8);
   }
   finally
   {
    S.L(616);
   }
   if (S.Rt(0))
   {
    S.L(618);
    S.L(a);
   }
  }
  if (!S.On)
  {
   if (!S.On)
   {
    S.L(621);
    S.Th<T>(6);
   }
   if (a > 3)
   {
    S.L(625);
   }
   try
   {
    S.L(627);
    S.L(a);
    a++;
   }
   catch (Exception)
   {
    a++;
    S.L(636);
   }
  }
  else
  {
   if (S.Gt(1, 5))
   {
    S.Th<T>(4);
    a++;
    S.L(a);
   }
  }
  try
  {
   for (int i643 = 0; i643 < 2; i643++)
   {
    S.L(644);
   }
   S.L(647);
   try
   {
    S.L(649);
    S.L(a);
    S.L(a);
   }
   catch (E<T>)
   {
    a++;
   }
   catch (E<string> e656)
   {
    S.L(e656.GetType().Name.Length);
    S.L(a);
    S.Th<T>(0);
    a++;
   }
  }
  catch (E<T>)
  {
   try
   {
    a++;
    a++;
    S.L(667);
   }
   catch (F<T, T>) when (S.Gt(2, 5))
   {
    S.L(a);
   }
   catch (Exception) { S.L(671); }
   if (S.On)
   {
    a++;
    S.L(675);
   }
  }
  catch (Exception)
  {
   try
   {
    a++;
    S.Th<T>(7);
    S.L(681);
   }
   catch (E<T> e682)
   {
    S.L(e682.GetType().Name.Length);
    S.Th<T>(7);
    S.Th<T>(8);
    a++;
   }
   try
   {
    S.Th<T>(3);
    a++;
    S.Th<T>(4);
   }
   catch (X e695) when (S.Rt(1))
   {
    S.L(e695.GetType().Name.Length);
    S.L(696);
   }
   catch (Exception) { S.L(698); }
  }
 }
 catch (E<T[]>)
 {
  if (S.Off2(a) != 0)
  {
   try
   {
    a++;
    a++;
   }
   catch (F<T, T> e703)
   {
    S.L(e703.GetType().Name.Length);
    S.L(704);
    a++;
   }
   catch (E<T> e708)
   {
    S.L(e708.GetType().Name.Length);
    S.L(709);
    S.Th<T>(3);
   }
   for (int i713 = 0; i713 < 2; i713++)
   {
    a++;
    a++;
   }
   try
   {
   }
   catch (E<T[]>)
   {
    S.L(719);
    S.L(721);
    S.L(a);
   }
  }
  if (a > 2)
  {
   S.Th<T>(4);
  }
  else
  {
   a++;
   for (int i728 = 0; i728 < 2; i728++)
   {
    S.L(730);
    S.L(731);
    S.Th<T>(1);
   }
   if (a > 0)
   {
    S.L(736);
    S.L(738);
    S.L(739);
   }
  }
  try
  {
   try
   {
    S.L(742);
    S.L(a);
   }
   catch (F<T, string> e745)
   {
    S.L(e745.GetType().Name.Length);
    S.L(747);
    S.L(749);
   }
   catch (E<T[]> e750)
   {
    S.L(e750.GetType().Name.Length);
    a++;
    S.L(754);
    S.L(755);
   }
   finally
   {
    S.L(757);
   }
   try
   {
    S.L(759);
    S.L(a);
   }
   catch (Exception e762)
   {
   }
   try
   {
    S.L(763);
    a++;
    a++;
   }
   catch (F<T, string>)
   {
    S.L(770);
   }
   catch (E<T[]> e771)
   {
    S.L(e771.GetType().Name.Length);
    a++;
    S.L(775);
    a++;
   }
   catch (X e778)
   {
    S.L(e778.GetType().Name.Length);
    S.Th<T>(7);
    S.L(782);
   }
  }
  catch (E<T> e783)
  {
  }
  catch (E<string>)
  {
   try
   {
   }
   catch (E<T> e784)
   {
   }
   catch (X)
   {
    S.Th<T>(0);
   }
  }
  finally
  {
   S.L(787);
  }
 }
 try
 {
  try
  {
   try
   {
   }
   catch (X e788) when (S.OffT<T>())
   {
    S.L(e788.GetType().Name.Length);
    S.L(789);
    S.L(791);
    a++;
   }
   catch (F<T, T>)
   {
    S.L(796);
    S.L(a);
   }
   finally
   {
    S.L(799);
   }
  }
  finally
  {
   S.L(800);
  }
  try
  {
   S.L(802);
  }
  catch (F<T, string> e803) when (S.Off)
  {
   S.L(e803.GetType().Name.Length);
   S.L(804);
  }
  catch (Exception) { S.L(806); }
 }
 catch (Exception)
 {
  S.L(808);
 }
 try
 {
  try
  {
   S.L(810);
   a++;
  }
  catch (E<T>)
  {
  }
  try
  {
   S.Th<T>(5);
  }
  catch (E<T>) when (S.On)
  {
   a++;
   S.L(a);
   S.L(820);
  }
  catch (E<T>)
  {
  }
  try
  {
   S.L(821);
  }
  catch (E<T> e823)
  {
   S.L(e823.GetType().Name.Length);
   S.L(a);
  }
  catch (X e826)
  {
   S.L(e826.GetType().Name.Length);
   S.Th<T>(4);
  }
 }
 catch (E<T> e829)
 {
 }
 if (S.Off2(a) != 0)
 {
  S.L(830);
  if (S.OffT<T>())
  {
   a++;
   S.L(835);
  }
  if (S.Off2(a) != 0)
  {
   a++;
  }
 }
 else
 {
  S.L(838);
  S.L(840);
 }
 try
 {
  S.L(842);
  if (S.Off2(a) != 0)
  {
   S.Th<T>(1);
   S.L(847);
  }
 }
 catch (E<T>)
 {
  try
  {
   a++;
   S.L(850);
  }
  catch (E<T>)
  {
   S.Th<T>(6);
  }
  catch (E0)
  {
  }
  if (S.Rt(6))
  {
   S.Th<T>(6);
   S.L(857);
  }
  a++;
 }
} }
class C5<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<U>(int a)
{
 S.L(860);
 if (S.On)
 {
  S.Th<T>(8);
 }
 try
 {
  if (S.Off)
  {
   a++;
   a++;
  }
  else
  {
   S.L(867);
   S.L(869);
  }
  S.L(872);
  for (int i873 = 0; i873 < 2; i873++)
  {
   a++;
  }
 }
 catch (F<U, string>)
 {
  try
  {
   a++;
   S.L(878);
  }
  catch (F<U, string>)
  {
   S.L(880);
   a++;
   a++;
  }
  finally
  {
   S.L(886);
  }
 }
 catch (E<U>)
 {
  try
  {
   S.Th<U>(0);
  }
  catch (E<T[]> e889)
  {
   S.L(e889.GetType().Name.Length);
   a++;
  }
  try
  {
   a++;
  }
  catch (F<U, U> e894)
  {
   S.L(e894.GetType().Name.Length);
   a++;
  }
  catch (F<T, U>)
  {
   S.L(a);
   S.L(899);
   a++;
  }
  S.L(a);
 }
 S.Th<T>(3);
 for (int i907 = 0; i907 < 2; i907++)
 {
  if (S.Gt(1, 5))
  {
   a++;
   S.Th<U>(1);
   S.L(a);
  }
  if (S.Rt(7))
  {
   S.L(915);
   S.L(917);
   S.Th<U>(3);
  }
  else
  {
   S.L(a);
   S.L(a);
  }
 }
} }
static class Program { public static bool T; static void Main(string[] args) { T = args.Length > 1; int rounds = args.Length > 0 ? int.Parse(args[0]) : 3;
 for (int r = 0; r < rounds; r++) { S.h = 17; S.n = 0; for (int k = 0; k < 6; k++) {
  try { new C0<string>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C0<Version>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C0<int>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C1.M<string>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C1.M<Version>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C1.M<int>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C2.M<string>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C2.M<Version>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C2.M<int>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3<string>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3<Version>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3<int>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4<string>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4<Version>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4<int>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5<string>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5<Version>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5<int>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
 } if (r == 0 || r == rounds - 1) Console.WriteLine(S.h); if (rounds > 3) Thread.Sleep(3); } } }
