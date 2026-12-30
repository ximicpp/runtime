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
  S.Th<T>(7);
  S.L(4);
 }
 catch (Exception)
 {
  try
  {
   try
   {
   }
   catch (Exception e6)
   {
    S.L(e6.GetType().Name.Length);
    S.L(8);
    S.L(10);
   }
  }
  catch (E<string> e11) when (a > 0)
  {
  }
  catch (F<T, string>) when (S.OffT<T>())
  {
   for (int i12 = 0; i12 < 2; i12++)
   {
    S.L(14);
   }
  }
  catch (E<T>)
  {
  }
  finally
  {
   S.L(15);
  }
 }
 try
 {
  if (S.OffT<T>())
  {
   S.L(a);
   try
   {
    S.L(18);
   }
   catch (E<T> e20)
   {
    S.L(e20.GetType().Name.Length);
    S.Th<T>(0);
    S.L(a);
   }
   catch (Exception) when (S.Rt(4))
   {
    S.L(a);
   }
   for (int i27 = 0; i27 < 2; i27++)
   {
    S.L(a);
    S.L(31);
    S.Th<T>(3);
   }
  }
 }
 catch (E<T>)
 {
  try
  {
   for (int i34 = 0; i34 < 2; i34++)
   {
    S.L(36);
    S.L(a);
   }
  }
  catch (E<T> e39)
  {
   S.L(e39.GetType().Name.Length);
   try
   {
    S.L(40);
    S.Th<T>(1);
   }
   catch (E<T> e44)
   {
    S.L(e44.GetType().Name.Length);
    a++;
    S.Th<T>(2);
   }
  }
  finally
  {
   S.L(49);
  }
  if (S.Gt(1, 5))
  {
   try
   {
    S.Th<T>(2);
   }
   catch (F<T, string>)
   {
    a++;
    S.L(54);
   }
   catch (E<T>)
   {
    S.L(a);
    S.L(a);
   }
   catch (Exception e60) when (S.Gt(3, 5))
   {
    S.L(e60.GetType().Name.Length);
    S.L(61);
   }
   finally
   {
    S.L(63);
   }
  }
  else
  {
   try
   {
   }
   catch (E<T[]>)
   {
    S.L(64);
    S.L(67);
   }
   S.L(a);
   if (!S.On)
   {
    S.L(a);
    a++;
    S.L(74);
   }
  }
  S.L(76);
 }
 if (S.Gt(2, 5))
 {
  a++;
 }
 if (a > 3)
 {
  if (S.Off)
  {
   S.L(81);
  }
 }
 else
 {
  if (S.On)
  {
   S.L(83);
   a++;
   S.L(86);
  }
  try
  {
   S.Th<T>(2);
  }
  catch (E<T> e90)
  {
   S.L(e90.GetType().Name.Length);
   a++;
   S.L(a);
   S.L(a);
  }
 }
 S.Th<T>(1);
 try
 {
  try
  {
   a++;
   a++;
   S.L(103);
  }
  catch (E<string> e105)
  {
   S.L(e105.GetType().Name.Length);
   S.L(106);
   S.L(109);
  }
  if (S.Rt(6))
  {
   a++;
   a++;
   S.L(114);
  }
 }
 finally
 {
  S.L(116);
 }
} }
class C1<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<X>(int a) where X : Exception
{
 S.L(117);
 try
 {
 }
 catch (E<T[]>)
 {
  try
  {
   try
   {
    S.Th<T>(0);
   }
   catch (E<T>)
   {
    a++;
    a++;
   }
   for (int i124 = 0; i124 < 2; i124++)
   {
    a++;
    S.Th<T>(1);
   }
  }
  catch (E<T> e129)
  {
  }
  for (int i130 = 0; i130 < 2; i130++)
  {
   if (S.Gt(4, 5))
   {
    S.L(132);
   }
   if (S.Off)
   {
    S.L(133);
    S.L(135);
   }
   if (S.Off)
   {
    S.L(138);
    a++;
    S.Th<T>(2);
   }
  }
  if (S.Rt(7))
  {
   try
   {
    S.L(a);
   }
   catch (E<T> e145) when (!S.On)
   {
    S.L(e145.GetType().Name.Length);
    S.L(147);
   }
   catch (E0)
   {
    S.Th<T>(1);
    S.L(150);
    S.L(153);
   }
   catch (E<string> e154)
   {
    S.L(e154.GetType().Name.Length);
    S.Th<T>(5);
   }
   try
   {
    S.L(158);
    S.L(a);
    S.L(162);
   }
   catch (X e163)
   {
   }
   catch (Exception e164)
   {
    S.L(e164.GetType().Name.Length);
    a++;
    S.L(167);
    S.L(169);
   }
  }
 }
 catch (E<T>)
 {
  S.L(172);
  if (S.Gt(1, 5))
  {
   a++;
   if (S.Rt(0))
   {
    S.L(a);
    S.Th<T>(0);
   }
   else
   {
    S.L(179);
   }
   if (S.Gt(1, 5))
   {
    S.L(182);
    S.Th<T>(7);
   }
  }
 }
 catch (E<string>)
 {
  if (S.Rt(0))
  {
   if (S.OffT<T>())
   {
    S.Th<T>(7);
    S.Th<T>(2);
    S.L(a);
   }
   else
   {
    S.L(a);
    S.L(a);
    S.L(196);
   }
  }
  if (a > 0)
  {
   if (S.Rt(7))
   {
    S.Th<T>(1);
    S.L(a);
    S.L(201);
   }
   a++;
  }
 }
 try
 {
  try
  {
   try
   {
    S.L(205);
    S.L(a);
   }
   catch (E<string> e209) when (a > 1)
   {
    S.L(e209.GetType().Name.Length);
    S.L(a);
   }
   finally
   {
    S.L(212);
   }
   S.L(214);
  }
  catch (E<T>)
  {
   try
   {
    S.Th<T>(8);
    S.L(217);
   }
   catch (E<T> e219) when (!S.On)
   {
    S.L(e219.GetType().Name.Length);
    S.L(a);
   }
   catch (F<T, T>)
   {
    S.L(223);
   }
  }
  try
  {
   S.L(224);
   S.L(227);
   S.L(228);
  }
  catch (X e230)
  {
   S.L(e230.GetType().Name.Length);
   for (int i231 = 0; i231 < 2; i231++)
   {
    S.L(233);
   }
   if (S.On)
   {
    a++;
   }
  }
 }
 catch (X e236)
 {
  S.L(e236.GetType().Name.Length);
  S.L(a);
  a++;
 }
 try
 {
  a++;
  try
  {
   a++;
   if (S.Gt(0, 5))
   {
    S.L(245);
   }
   else
   {
    a++;
   }
   try
   {
    a++;
    S.Th<T>(6);
    S.L(254);
   }
   catch (E<T[]>)
   {
    S.L(255);
    S.Th<T>(0);
    a++;
   }
   catch (E<string> e261)
   {
    S.L(e261.GetType().Name.Length);
    S.L(a);
    a++;
    S.L(267);
   }
  }
  catch (Exception e268)
  {
   S.L(e268.GetType().Name.Length);
   try
   {
    S.L(270);
    S.L(272);
   }
   catch (E<T[]> e273)
   {
    S.L(e273.GetType().Name.Length);
    S.L(275);
    S.Th<T>(0);
    a++;
   }
   catch (X e280)
   {
    S.L(e280.GetType().Name.Length);
    a++;
    S.L(283);
   }
   finally
   {
    S.L(285);
   }
  }
  if (S.Off)
  {
   for (int i286 = 0; i286 < 2; i286++)
   {
    S.L(288);
    S.L(290);
   }
  }
 }
 catch (E<T[]> e291)
 {
  S.L(e291.GetType().Name.Length);
  if (S.On)
  {
   S.L(293);
  }
  else
  {
   try
   {
    S.L(295);
    S.L(296);
    a++;
   }
   finally
   {
    S.L(300);
   }
   if (S.Off)
   {
    S.Th<T>(6);
   }
  }
  try
  {
   if (a > 1)
   {
    S.Th<T>(7);
    S.L(306);
    S.L(307);
   }
   S.L(310);
   try
   {
    S.Th<T>(5);
    S.L(314);
   }
   catch (X)
   {
    S.Th<T>(5);
    S.L(318);
    a++;
   }
  }
  catch (E<T[]>)
  {
  }
 }
 catch (E<T> e321)
 {
  S.L(e321.GetType().Name.Length);
  try
  {
   S.L(a);
   try
   {
    S.L(325);
    S.L(326);
   }
   catch (E0)
   {
    S.L(328);
   }
   try
   {
    S.L(330);
    S.L(a);
    S.L(335);
   }
   catch (F<T, string>)
   {
    S.L(336);
    S.L(339);
   }
  }
  catch (E<T[]>)
  {
  }
  catch (E<T>)
  {
   try
   {
    S.L(a);
   }
   finally
   {
    S.L(342);
   }
   try
   {
    a++;
   }
   catch (F<T, T>)
   {
   }
   catch (X e345)
   {
    S.L(e345.GetType().Name.Length);
    S.Th<T>(8);
   }
  }
  try
  {
   if (S.Off)
   {
    S.L(349);
    S.Th<T>(0);
    S.L(352);
   }
   else
   {
    a++;
    S.L(a);
   }
   if (S.Off)
   {
    S.L(358);
    S.L(360);
    a++;
   }
   S.L(365);
  }
  catch (X e366)
  {
   S.L(e366.GetType().Name.Length);
   if (S.Off)
   {
    S.L(a);
    S.L(370);
    S.L(a);
   }
   else
   {
    S.L(a);
    S.L(376);
    S.L(377);
   }
   try
   {
   }
   catch (E<T[]> e379)
   {
   }
   if (S.Off2(a) != 0)
   {
    S.L(381);
   }
   else
   {
    S.L(a);
    a++;
   }
  }
  catch (E<T[]>) when (S.Rt(5))
  {
   try
   {
    S.L(387);
    S.L(a);
   }
   catch (E<T>)
   {
    S.Th<T>(1);
    S.L(a);
   }
   finally
   {
    S.L(394);
   }
   if (!S.On)
   {
    S.L(396);
    S.L(398);
   }
  }
 }
 S.L(400);
} }
class C2<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(401);
 if (S.Gt(3, 5))
 {
  try
  {
   try
   {
    S.L(402);
   }
   finally
   {
    S.L(404);
   }
   try
   {
    S.L(a);
   }
   catch (E<string> e407) when (S.Gt(2, 5))
   {
    S.L(e407.GetType().Name.Length);
    S.L(a);
   }
   catch (F<T, T> e410)
   {
    S.L(e410.GetType().Name.Length);
    S.L(412);
   }
   for (int i413 = 0; i413 < 2; i413++)
   {
    S.L(415);
   }
  }
  catch (Exception)
  {
  }
  finally
  {
   S.L(416);
  }
 }
 else
 {
  if (S.Gt(1, 5))
  {
   S.L(417);
   try
   {
    S.Th<T>(1);
    S.L(a);
   }
   catch (E<T> e423)
   {
    S.L(e423.GetType().Name.Length);
    S.L(425);
    S.L(427);
   }
   if (S.Off2(a) != 0)
   {
    S.L(428);
    S.L(a);
    a++;
   }
   else
   {
    S.L(435);
    a++;
    S.L(a);
   }
  }
  if (S.Rt(5))
  {
   try
   {
    S.L(a);
   }
   catch (F<T, T>) when (a > 2)
   {
    S.L(a);
    S.L(a);
   }
   catch (Exception e446)
   {
    S.L(e446.GetType().Name.Length);
    S.L(447);
    a++;
   }
   if (S.On)
   {
    S.L(452);
   }
   else
   {
    S.Th<T>(3);
    S.L(456);
    a++;
   }
  }
  try
  {
   S.Th<T>(4);
  }
  catch (E<T[]>) when (S.Off2(a) != 0)
  {
   try
   {
    S.L(461);
   }
   catch (E<T>)
   {
    S.L(463);
   }
   finally
   {
    S.L(465);
   }
  }
  catch (Exception) { S.L(466); }
 }
 if (a > 3)
 {
  S.Th<T>(2);
  try
  {
   S.L(470);
   S.L(a);
  }
  catch (E<T[]> e473)
  {
   S.L(e473.GetType().Name.Length);
   S.L(474);
  }
 }
} }
class C3<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<X>(int a) where X : Exception
{
 S.L(476);
 S.L(477);
 if (!S.On)
 {
  try
  {
   if (!S.On)
   {
    S.L(480);
    S.L(481);
    S.L(a);
   }
   else
   {
    S.L(a);
    a++;
    S.Th<T>(3);
   }
   try
   {
    S.L(491);
    a++;
   }
   catch (E<T>)
   {
    S.L(495);
   }
   catch (E0) when (S.Rt(2))
   {
    S.Th<T>(0);
    S.L(500);
    S.L(501);
   }
   catch (E<T[]> e503)
   {
   }
  }
  catch (E<T>)
  {
   try
   {
    S.Th<T>(5);
    S.L(507);
    a++;
   }
   catch (E<string>)
   {
    S.L(510);
    S.L(513);
    S.L(515);
   }
   try
   {
    a++;
    S.Th<T>(6);
   }
   finally
   {
    S.L(520);
   }
   for (int i521 = 0; i521 < 2; i521++)
   {
    S.L(a);
    S.L(a);
   }
  }
  catch (E<string>)
  {
   try
   {
    a++;
    S.L(a);
    S.L(530);
   }
   catch (F<T, string> e532) when (S.Gt(4, 5))
   {
    S.L(e532.GetType().Name.Length);
    a++;
    a++;
    S.Th<T>(7);
   }
   catch (E<T> e539)
   {
    S.L(e539.GetType().Name.Length);
    a++;
    S.L(543);
   }
   catch (Exception e544)
   {
    S.L(e544.GetType().Name.Length);
    S.Th<T>(3);
    S.Th<T>(7);
   }
  }
  try
  {
   try
   {
    S.Th<T>(6);
   }
   catch (E<T[]>)
   {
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
    a++;
    S.L(555);
   }
   if (S.Off)
   {
    S.L(a);
    S.L(560);
   }
   if (a > 2)
   {
    S.L(562);
   }
  }
  catch (E<T> e563) when (!S.On)
  {
  }
 }
 else
 {
  try
  {
   try
   {
    S.L(565);
   }
   catch (Exception)
   {
    S.Th<T>(4);
    S.Th<T>(0);
    a++;
   }
  }
  catch (E<T> e572)
  {
   S.L(e572.GetType().Name.Length);
   try
   {
    S.Th<T>(3);
    S.L(a);
    a++;
   }
   catch (F<T, string> e579)
   {
    S.L(e579.GetType().Name.Length);
    S.L(580);
    S.Th<T>(0);
   }
   catch (E<T[]>) when (S.Gt(2, 5))
   {
    S.L(a);
   }
   finally
   {
    S.L(586);
   }
   S.Th<T>(1);
   S.Th<T>(0);
  }
  try
  {
   S.L(591);
   try
   {
    a++;
    S.Th<T>(4);
    S.L(598);
   }
   catch (E<T>)
   {
    S.L(599);
    S.Th<T>(1);
    a++;
   }
   catch (E<T[]> e605)
   {
    S.L(e605.GetType().Name.Length);
    S.Th<T>(8);
   }
   catch (Exception e608) when (!S.On)
   {
    S.L(e608.GetType().Name.Length);
    S.Th<T>(5);
    S.Th<T>(6);
    a++;
   }
   finally
   {
    S.L(615);
   }
   S.L(617);
  }
  catch (E<T> e618)
  {
   S.L(e618.GetType().Name.Length);
   if (S.Gt(2, 5))
   {
    S.L(a);
   }
  }
  catch (E0 e621) when (S.Rt(8))
  {
   S.L(e621.GetType().Name.Length);
   try
   {
    S.L(a);
    S.L(625);
   }
   catch (E<T> e626)
   {
    S.L(e626.GetType().Name.Length);
    S.L(a);
    S.L(630);
   }
  }
  if (a > 1)
  {
   if (S.Gt(4, 5))
   {
    S.L(632);
   }
   else
   {
    S.Th<T>(2);
    S.L(a);
    S.L(637);
   }
   try
   {
    S.L(639);
    S.L(642);
   }
   catch (F<T, string>)
   {
    S.L(644);
    S.L(a);
    S.L(a);
   }
   if (a > 2)
   {
    S.Th<T>(6);
   }
  }
 }
 a++;
 if (S.Off)
 {
  try
  {
   S.L(653);
  }
  catch (F<T, T> e655)
  {
   S.L(e655.GetType().Name.Length);
   a++;
   a++;
   S.L(660);
  }
 }
 else
 {
  try
  {
  }
  finally
  {
   S.L(662);
  }
  if (S.Rt(7))
  {
   S.L(663);
   S.L(665);
  }
  else
  {
   S.Th<T>(6);
  }
  if (S.Off2(a) != 0)
  {
   S.L(669);
  }
  else
  {
   a++;
   S.L(a);
   S.L(676);
  }
 }
 try
 {
  try
  {
   a++;
   S.Th<T>(1);
   S.L(681);
  }
  finally
  {
   S.L(683);
  }
  if (S.Gt(3, 5))
  {
   a++;
   S.L(a);
   S.L(688);
  }
  else
  {
   S.Th<T>(2);
   S.Th<T>(6);
   S.L(a);
  }
  try
  {
   S.L(a);
   S.Th<T>(8);
  }
  catch (E<T[]>)
  {
   S.Th<T>(2);
   a++;
   a++;
  }
  finally
  {
   S.L(706);
  }
 }
 catch (E<T> e707)
 {
  S.L(e707.GetType().Name.Length);
  if (S.Gt(3, 5))
  {
   S.L(a);
   S.L(710);
   S.L(713);
  }
  S.L(715);
  S.L(716);
 }
} }
class C4<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<U>(int a)
{
 S.L(718);
 S.L(719);
 if (S.Gt(4, 5))
 {
  S.Th<T>(8);
  if (S.Rt(6))
  {
   S.Th<U>(6);
   S.Th<T>(4);
  }
  try
  {
   S.L(a);
   S.L(729);
   S.L(a);
  }
  catch (E<T> e733)
  {
   S.L(e733.GetType().Name.Length);
   S.L(735);
   S.Th<T>(4);
   S.Th<T>(7);
  }
 }
 else
 {
  if (S.On)
  {
   S.Th<T>(3);
   S.Th<U>(2);
  }
  try
  {
   a++;
  }
  catch (E0)
  {
   S.L(747);
   S.L(749);
  }
  catch (E<U[]>)
  {
   S.L(751);
  }
  try
  {
   S.Th<U>(7);
  }
  catch (E<U> e754)
  {
   S.L(e754.GetType().Name.Length);
   a++;
   S.L(a);
   S.L(760);
  }
 }
} }
static class C5 { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<T>(int a)
{
 S.L(761);
 try
 {
  try
  {
   S.Th<T>(0);
  }
  finally
  {
   S.L(764);
  }
 }
 catch (F<T, T>)
 {
  if (S.Off)
  {
   a++;
   for (int i767 = 0; i767 < 2; i767++)
   {
    S.L(a);
   }
   try
   {
    S.L(770);
   }
   catch (F<T, string> e772)
   {
    S.L(e772.GetType().Name.Length);
    S.L(a);
    S.L(775);
   }
   catch (E<T> e777)
   {
   }
  }
  try
  {
   S.L(778);
   for (int i780 = 0; i780 < 2; i780++)
   {
    S.L(a);
   }
  }
  catch (E<T>) when (S.Gt(2, 5))
  {
   if (S.Off)
   {
    S.L(a);
    S.L(a);
    a++;
   }
   else
   {
    S.L(a);
    S.L(791);
    S.L(794);
   }
   if (S.Rt(3))
   {
    a++;
    S.Th<T>(4);
   }
  }
  catch (E<T[]> e799)
  {
   S.L(e799.GetType().Name.Length);
   if (S.Rt(2))
   {
    S.L(a);
    S.Th<T>(3);
    a++;
   }
   else
   {
    a++;
    S.L(a);
   }
  }
 }
 catch (E<T> e810) when (S.OffT<T>())
 {
  S.L(e810.GetType().Name.Length);
  if (S.OffT<T>())
  {
   try
   {
    S.L(812);
   }
   catch (F<T, T> e813)
   {
    S.L(e813.GetType().Name.Length);
    S.L(814);
   }
   catch (E<T> e816)
   {
    S.L(e816.GetType().Name.Length);
    S.L(817);
    S.Th<T>(5);
    S.L(822);
   }
  }
  S.L(a);
 }
 catch (E<T[]> e825)
 {
  S.L(e825.GetType().Name.Length);
  S.Th<T>(4);
 }
 try
 {
  try
  {
   S.Th<T>(0);
  }
  catch (E<T>)
  {
   S.L(a);
  }
 }
 catch (E<T>)
 {
  for (int i832 = 0; i832 < 2; i832++)
  {
   S.L(834);
   S.L(836);
   S.Th<T>(1);
  }
  try
  {
   S.Th<T>(7);
   a++;
   S.L(a);
  }
  catch (F<T, T> e845)
  {
   S.L(e845.GetType().Name.Length);
   S.L(846);
   S.Th<T>(4);
  }
  catch (F<T, string> e850) when (S.Gt(4, 5))
  {
   S.L(e850.GetType().Name.Length);
   S.L(a);
   S.L(853);
   S.L(856);
  }
 }
 catch (E<string>)
 {
  S.L(857);
 }
 try
 {
  S.Th<T>(4);
 }
 catch (E<string>)
 {
  try
  {
   S.L(862);
   a++;
   S.Th<T>(1);
  }
  catch (E<T> e867) when (a > 0)
  {
   S.L(e867.GetType().Name.Length);
   a++;
   S.Th<T>(8);
   S.L(a);
  }
  catch (E<T> e874)
  {
   S.L(e874.GetType().Name.Length);
   S.L(876);
  }
  try
  {
  }
  catch (Exception e877)
  {
   S.L(e877.GetType().Name.Length);
   a++;
   S.Th<T>(2);
   S.L(a);
  }
  S.L(884);
 }
 catch (E<T[]>)
 {
  try
  {
   S.Th<T>(5);
   S.L(a);
  }
  catch (E<T> e890)
  {
   S.L(e890.GetType().Name.Length);
   S.L(891);
   S.L(a);
  }
 }
 catch (E<T>)
 {
 }
 if (S.On)
 {
  a++;
 }
} }
static class Program { public static bool T; static void Main(string[] args) { T = args.Length > 1; int rounds = args.Length > 0 ? int.Parse(args[0]) : 3;
 for (int r = 0; r < rounds; r++) { S.h = 17; S.n = 0; for (int k = 0; k < 6; k++) {
  try { new C0<string>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C0<Version>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C0<int>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C1<string>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C1<Version>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C1<int>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C2<string>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C2<Version>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C2<int>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3<string>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3<Version>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3<int>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4<string>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4<Version>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4<int>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5.M<string>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5.M<Version>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5.M<int>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
 } if (r == 0 || r == rounds - 1) Console.WriteLine(S.h); if (rounds > 3) Thread.Sleep(3); } } }
