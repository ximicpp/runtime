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
 try
 {
  try
  {
   S.L(2);
   if (S.Off2(a) != 0)
   {
    a++;
    S.L(6);
   }
   try
   {
    S.Th<U>(6);
   }
   catch (F<U, string> e10) when (S.Rt(2))
   {
    S.L(e10.GetType().Name.Length);
    S.L(12);
    S.L(13);
    S.L(a);
   }
   catch (E<T>)
   {
    a++;
   }
  }
  catch (E<T> e19)
  {
   S.L(e19.GetType().Name.Length);
   S.Th<U>(1);
  }
  try
  {
   if (a > 3)
   {
    a++;
    a++;
    S.L(a);
   }
   if (S.Gt(3, 5))
   {
    a++;
    S.L(31);
    S.L(32);
   }
   else
   {
    S.L(a);
    S.L(a);
   }
  }
  catch (E<T>)
  {
   S.L(38);
  }
  if (a > 1)
  {
   S.L(41);
   for (int i42 = 0; i42 < 2; i42++)
   {
    S.Th<U>(7);
    a++;
    S.L(48);
   }
   if (S.Off)
   {
    S.L(49);
   }
  }
  else
  {
   if (S.Rt(8))
   {
    S.L(51);
    S.L(53);
   }
   try
   {
    S.L(55);
   }
   catch (E<T>)
   {
    S.L(a);
    S.L(60);
    S.L(62);
   }
   catch (E<T[]> e63) when (S.Rt(8))
   {
   }
  }
 }
 catch (E<U[]> e64) when (S.Off)
 {
  S.L(e64.GetType().Name.Length);
  try
  {
   S.L(66);
   a++;
   S.L(a);
  }
  catch (E<U> e71)
  {
   S.L(e71.GetType().Name.Length);
   if (S.Off)
   {
    S.Th<T>(6);
    S.Th<T>(0);
    S.Th<T>(6);
   }
   S.Th<U>(7);
  }
  catch (E<T>)
  {
   if (S.Off)
   {
    S.L(80);
    S.L(a);
    a++;
   }
   else
   {
    a++;
    S.L(a);
    S.L(a);
   }
   S.L(92);
   S.L(94);
  }
 }
 catch (E<T> e96)
 {
  S.L(e96.GetType().Name.Length);
  if (!S.On)
  {
   try
   {
    a++;
    S.L(a);
   }
   catch (F<U, U>) when (!S.On)
   {
    S.L(101);
    S.L(103);
   }
   catch (Exception) { S.L(105); }
   S.L(107);
   for (int i108 = 0; i108 < 2; i108++)
   {
    a++;
    a++;
    a++;
   }
  }
  try
  {
   if (S.Off2(a) != 0)
   {
    S.Th<U>(2);
   }
   if (a > 0)
   {
    S.Th<U>(2);
    S.L(119);
    S.Th<T>(7);
   }
   S.L(123);
  }
  catch (E<T[]> e125)
  {
   S.L(e125.GetType().Name.Length);
   try
   {
    S.L(127);
   }
   catch (E<U[]>)
   {
    S.Th<U>(3);
   }
   try
   {
    S.Th<T>(4);
    S.L(a);
    S.L(134);
   }
   catch (E<string> e136)
   {
    S.L(e136.GetType().Name.Length);
    S.L(a);
    S.L(140);
   }
   catch (E<U[]> e141) when (S.Gt(3, 5))
   {
    S.L(e141.GetType().Name.Length);
    a++;
    a++;
    S.L(146);
   }
  }
  catch (E<string> e148)
  {
   S.L(e148.GetType().Name.Length);
   try
   {
    S.L(150);
    a++;
    S.L(154);
   }
   finally
   {
    S.L(155);
   }
   if (S.Off)
   {
    S.Th<U>(2);
    S.L(159);
    a++;
   }
  }
  catch (E<T> e162)
  {
  }
  try
  {
   for (int i163 = 0; i163 < 2; i163++)
   {
    S.L(164);
    a++;
   }
  }
  catch (F<U, T>) when (S.OffT<T>())
  {
   try
   {
   }
   catch (E<T[]> e168) when (S.Rt(3))
   {
   }
   catch (F<U, T>)
   {
    S.L(170);
   }
  }
  catch (E<T>) when (S.On)
  {
   try
   {
    S.L(172);
   }
   finally
   {
    S.L(173);
   }
  }
  catch (E<T[]>) when (S.Off2(a) != 0)
  {
  }
  catch (Exception) { S.L(174); }
 }
 try
 {
  try
  {
  }
  catch (E<T[]>)
  {
   S.L(175);
  }
  catch (E<string> e177)
  {
  }
  catch (E<T>) when (S.Off)
  {
   if (S.OffT<T>())
   {
    a++;
   }
   try
   {
    S.L(181);
   }
   catch (E<U>)
   {
    S.L(a);
    S.Th<U>(7);
    S.L(187);
   }
   catch (E0)
   {
    S.L(a);
    S.L(190);
    S.L(193);
   }
  }
 }
 catch (F<U, T> e194)
 {
  S.L(e194.GetType().Name.Length);
  if (S.Off2(a) != 0)
  {
   S.L(196);
   try
   {
    S.L(a);
    S.L(200);
    S.Th<T>(5);
   }
   catch (E<T> e203)
   {
    S.L(e203.GetType().Name.Length);
    a++;
   }
   catch (E<U>)
   {
    S.L(207);
    S.L(209);
    a++;
   }
   finally
   {
    S.L(212);
   }
  }
  try
  {
   try
   {
    a++;
    a++;
   }
   catch (E0)
   {
    S.L(218);
    a++;
    a++;
   }
   catch (E<U> e223)
   {
    S.L(e223.GetType().Name.Length);
    a++;
   }
  }
  finally
  {
   S.L(226);
  }
 }
 catch (E<U[]> e227)
 {
  S.L(e227.GetType().Name.Length);
  try
  {
   S.L(a);
   if (S.Off)
   {
    a++;
    S.L(232);
    S.L(234);
   }
   S.Th<U>(3);
  }
  catch (E<U>)
  {
   S.Th<T>(8);
   if (S.OffT<T>())
   {
    S.L(241);
    S.L(242);
   }
  }
  catch (E<string>)
  {
   S.Th<U>(7);
   try
   {
    S.L(a);
    a++;
    S.L(a);
   }
   catch (F<U, T> e252)
   {
    S.L(e252.GetType().Name.Length);
    S.L(254);
    S.L(256);
    S.L(257);
   }
   catch (E<U[]> e259) when (!S.On)
   {
    S.L(e259.GetType().Name.Length);
    S.L(261);
    a++;
    a++;
   }
  }
  try
  {
   for (int i266 = 0; i266 < 2; i266++)
   {
    S.Th<U>(2);
   }
   try
   {
    S.Th<U>(7);
   }
   catch (E<U> e271)
   {
    S.L(e271.GetType().Name.Length);
    S.L(a);
    S.L(a);
   }
  }
  catch (E<T>) when (a > 3)
  {
   try
   {
    a++;
   }
   catch (E<T> e278)
   {
    S.L(e278.GetType().Name.Length);
    S.L(280);
   }
   if (S.Rt(6))
   {
    a++;
    a++;
    S.L(285);
   }
   if (S.On)
   {
    S.L(287);
    S.Th<U>(1);
    S.L(292);
   }
   else
   {
    S.L(294);
    a++;
    S.L(297);
   }
  }
  catch (E<T>) when (S.Off2(a) != 0)
  {
   if (S.Gt(4, 5))
   {
    S.L(299);
    a++;
   }
   else
   {
    S.L(304);
    a++;
    S.L(a);
   }
   a++;
   try
   {
    S.L(311);
    S.L(a);
    S.Th<U>(4);
   }
   catch (E<U>) when (S.Gt(3, 5))
   {
    S.L(317);
   }
   catch (E<U>)
   {
    a++;
    S.L(a);
    S.L(a);
   }
  }
  catch (Exception) { S.L(325); }
  if (S.Gt(2, 5))
  {
   for (int i326 = 0; i326 < 2; i326++)
   {
    S.L(a);
    S.L(329);
    S.Th<T>(6);
   }
   try
   {
    S.L(a);
   }
   catch (E<T> e335)
   {
   }
   catch (Exception)
   {
    S.L(a);
    S.Th<T>(8);
   }
   a++;
  }
  else
  {
   try
   {
    S.L(a);
   }
   finally
   {
    S.L(344);
   }
  }
 }
 catch (E<U>)
 {
  a++;
  if (S.Rt(8))
  {
   try
   {
    S.Th<T>(6);
    S.L(350);
    S.L(351);
   }
   catch (E<string>)
   {
   }
   S.L(354);
   for (int i355 = 0; i355 < 2; i355++)
   {
    S.Th<T>(0);
    S.L(359);
   }
  }
  else
  {
   try
   {
    a++;
    S.L(363);
    S.Th<U>(1);
   }
   catch (F<T, T>)
   {
    S.L(366);
    S.L(369);
   }
   catch (E<U> e370)
   {
    S.L(e370.GetType().Name.Length);
    S.L(371);
    S.L(a);
    S.L(376);
   }
   try
   {
    S.L(a);
    S.Th<U>(3);
    S.Th<U>(0);
   }
   catch (F<U, string> e383)
   {
    S.L(e383.GetType().Name.Length);
    S.L(a);
    S.L(386);
    S.L(a);
   }
   if (S.Rt(2))
   {
    a++;
   }
  }
  for (int i392 = 0; i392 < 2; i392++)
  {
   if (S.Off)
   {
    S.L(393);
    S.L(a);
    S.L(398);
   }
   S.L(a);
  }
 }
 try
 {
  try
  {
   S.L(401);
   S.L(404);
   S.L(405);
  }
  catch (E<T>)
  {
   S.L(407);
  }
  catch (E<U>) when (S.Gt(3, 5))
  {
   S.L(a);
   S.L(411);
  }
  try
  {
   a++;
  }
  catch (F<T, string>)
  {
   S.L(415);
   S.L(a);
   S.L(a);
  }
  for (int i421 = 0; i421 < 2; i421++)
  {
   S.L(423);
   S.Th<T>(2);
   S.Th<U>(1);
  }
 }
 catch (E<T> e428)
 {
  S.L(e428.GetType().Name.Length);
  if (S.OffT<T>())
  {
   a++;
  }
  if (S.On)
  {
   S.L(431);
   S.L(a);
   S.L(435);
  }
  else
  {
   S.Th<U>(4);
   S.L(a);
   S.L(442);
  }
  S.L(a);
 }
 catch (E0 e445)
 {
 }
 a++;
} }
class C1<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<U>(int a)
{
 S.L(448);
 for (int i449 = 0; i449 < 2; i449++)
 {
  S.Th<T>(1);
  try
  {
   S.L(453);
   try
   {
    a++;
   }
   catch (E<T[]>) when (S.On)
   {
   }
   catch (Exception) { S.L(456); }
  }
  catch (F<T, U>)
  {
   S.L(457);
   a++;
  }
  finally
  {
   S.L(461);
  }
  try
  {
   a++;
   if (S.Rt(6))
   {
    S.Th<U>(7);
    S.L(466);
    a++;
   }
  }
  catch (F<T, U> e470) when (S.Rt(4))
  {
  }
  catch (E<T> e471)
  {
  }
 }
 try
 {
  a++;
 }
 catch (E<string> e474)
 {
  S.L(e474.GetType().Name.Length);
  if (!S.On)
  {
   S.Th<T>(2);
   S.L(477);
   try
   {
    a++;
    S.L(482);
   }
   catch (E<T>)
   {
    S.Th<U>(2);
   }
  }
  else
  {
   try
   {
   }
   catch (F<U, U>) when (S.Gt(2, 5))
   {
    S.L(a);
    S.L(488);
   }
   catch (E<T[]> e489)
   {
    S.L(e489.GetType().Name.Length);
    a++;
    S.Th<U>(5);
   }
   catch (E<U>)
   {
    a++;
    S.Th<U>(0);
    S.L(499);
   }
   finally
   {
    S.L(500);
   }
   if (!S.On)
   {
    S.L(501);
    a++;
    S.Th<T>(6);
   }
   S.L(a);
  }
  try
  {
   for (int i509 = 0; i509 < 2; i509++)
   {
    a++;
   }
   try
   {
    S.L(513);
   }
   catch (E<U> e514)
   {
    S.L(e514.GetType().Name.Length);
    a++;
   }
   try
   {
    S.Th<U>(6);
    S.L(a);
   }
   catch (E<string> e521)
   {
    S.L(e521.GetType().Name.Length);
    S.L(522);
    a++;
   }
   catch (E<U> e526)
   {
    S.L(e526.GetType().Name.Length);
    S.L(527);
    a++;
    S.L(532);
   }
   finally
   {
    S.L(533);
   }
  }
  catch (E<U> e534)
  {
   S.L(e534.GetType().Name.Length);
   try
   {
    S.L(535);
    S.L(a);
    a++;
   }
   catch (E<T>)
   {
    S.L(542);
    S.Th<T>(2);
   }
   for (int i545 = 0; i545 < 2; i545++)
   {
    S.L(546);
    S.L(a);
   }
   for (int i550 = 0; i550 < 2; i550++)
   {
    a++;
    a++;
   }
  }
  try
  {
   try
   {
   }
   catch (E<T>)
   {
    S.L(555);
   }
   catch (E<U>)
   {
    S.Th<U>(7);
    a++;
   }
   for (int i561 = 0; i561 < 2; i561++)
   {
    S.Th<T>(8);
    a++;
    S.L(567);
   }
   try
   {
    S.L(a);
    S.L(570);
    S.Th<U>(7);
   }
   catch (E<T> e574) when (!S.On)
   {
    S.L(e574.GetType().Name.Length);
    a++;
    S.Th<T>(0);
   }
   catch (E<string> e579)
   {
    S.L(e579.GetType().Name.Length);
    S.Th<T>(8);
   }
   catch (E<T> e582)
   {
   }
  }
  catch (E<T>)
  {
   S.L(584);
   if (S.Rt(5))
   {
    S.L(a);
    a++;
   }
   else
   {
    S.Th<T>(4);
   }
   try
   {
    S.Th<U>(4);
   }
   catch (F<U, U>)
   {
    S.L(a);
    a++;
    S.L(a);
   }
  }
 }
 finally
 {
  S.L(599);
 }
 try
 {
  for (int i600 = 0; i600 < 2; i600++)
  {
   S.L(a);
  }
  try
  {
   try
   {
    S.L(a);
    S.Th<U>(8);
    S.L(607);
   }
   catch (Exception e609)
   {
    S.L(e609.GetType().Name.Length);
    S.L(a);
   }
  }
  catch (E<string> e612) when (S.Gt(1, 5))
  {
   S.L(e612.GetType().Name.Length);
   for (int i613 = 0; i613 < 2; i613++)
   {
    S.L(614);
    S.L(a);
    a++;
   }
   S.Th<T>(7);
  }
  catch (Exception) { S.L(622); }
  a++;
 }
 catch (E<U> e625)
 {
  S.L(e625.GetType().Name.Length);
  S.L(626);
  try
  {
  }
  catch (F<U, T>)
  {
   try
   {
   }
   catch (E<U>)
   {
    S.L(a);
   }
   for (int i630 = 0; i630 < 2; i630++)
   {
    S.L(632);
    S.Th<U>(8);
    S.L(636);
   }
   S.L(a);
  }
 }
 catch (E<U[]> e639)
 {
  S.L(e639.GetType().Name.Length);
  for (int i640 = 0; i640 < 2; i640++)
  {
   try
   {
    S.Th<T>(8);
   }
   catch (Exception e643) when (a > 1)
   {
   }
   catch (Exception) { S.L(644); }
   try
   {
    a++;
    a++;
    a++;
   }
   catch (F<U, U> e651)
   {
    S.L(e651.GetType().Name.Length);
    S.L(a);
    S.L(654);
   }
  }
  S.L(a);
  try
  {
   try
   {
    S.L(659);
    S.Th<T>(2);
   }
   catch (E<T> e662) when (S.On)
   {
    S.L(e662.GetType().Name.Length);
    S.L(664);
    a++;
   }
   catch (E<T> e667)
   {
    S.L(e667.GetType().Name.Length);
    S.L(a);
    S.L(a);
    S.Th<T>(8);
   }
   if (!S.On)
   {
    S.L(a);
    S.L(677);
   }
  }
  catch (E<U[]> e678)
  {
   S.L(e678.GetType().Name.Length);
   try
   {
    S.L(a);
    S.Th<T>(3);
   }
   catch (F<T, string>) when (a > 0)
   {
    a++;
    S.L(686);
   }
   catch (E<U> e687)
   {
    S.L(e687.GetType().Name.Length);
    S.Th<U>(5);
    a++;
   }
   catch (E<U[]>)
   {
   }
   if (S.Gt(3, 5))
   {
    a++;
    S.L(a);
    S.Th<T>(8);
   }
   else
   {
    S.L(a);
    S.Th<T>(1);
    S.Th<U>(1);
   }
   try
   {
   }
   catch (E<T[]>) when (S.Rt(0))
   {
    S.L(a);
   }
   catch (F<U, T>) when (a > 2)
   {
    S.Th<T>(8);
   }
   catch (Exception) { S.L(708); }
  }
 }
 catch (E0 e709)
 {
  S.L(e709.GetType().Name.Length);
  for (int i710 = 0; i710 < 2; i710++)
  {
   try
   {
    a++;
    S.L(a);
   }
   catch (E<T> e715) when (S.Rt(6))
   {
    S.L(e715.GetType().Name.Length);
    S.L(717);
   }
   catch (Exception) { S.L(718); }
   if (a > 2)
   {
    S.L(a);
    S.Th<U>(8);
   }
   else
   {
    S.L(723);
   }
  }
  try
  {
   a++;
   if (S.Off2(a) != 0)
   {
    a++;
   }
  }
  catch (F<T, U>)
  {
   try
   {
    S.L(a);
   }
   catch (E<U>)
   {
    a++;
    S.Th<U>(2);
    S.L(736);
   }
   a++;
  }
 }
 if (S.Gt(3, 5))
 {
  S.Th<T>(6);
  try
  {
   S.Th<T>(7);
  }
  catch (E<U[]> e743)
  {
   S.L(e743.GetType().Name.Length);
   S.Th<T>(4);
  }
  catch (E<U>)
  {
   S.L(747);
  }
  catch (E<T> e748)
  {
   S.L(e748.GetType().Name.Length);
   S.Th<T>(3);
  }
 }
 else
 {
  try
  {
   S.L(752);
   S.L(a);
   S.Th<U>(6);
  }
  finally
  {
   S.L(757);
  }
 }
 try
 {
  try
  {
   S.Th<T>(0);
   S.Th<U>(7);
  }
  finally
  {
   S.L(762);
  }
  if (S.Rt(0))
  {
   S.Th<T>(0);
  }
  a++;
 }
 catch (E<T[]> e767)
 {
  S.L(e767.GetType().Name.Length);
  S.Th<T>(6);
  S.L(770);
 }
} }
class C2<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<X>(int a) where X : Exception
{
 S.L(772);
 if (S.Gt(1, 5))
 {
  S.L(773);
 }
 else
 {
  S.L(776);
 }
 if (a > 2)
 {
  a++;
  if (S.Rt(6))
  {
   a++;
   S.L(782);
   try
   {
   }
   catch (E<T> e783)
   {
    S.L(e783.GetType().Name.Length);
    a++;
   }
   catch (X)
   {
   }
  }
  try
  {
   a++;
   S.L(a);
   if (S.Off)
   {
    S.L(791);
    a++;
   }
  }
  catch (F<T, string>)
  {
   S.Th<T>(0);
  }
  catch (E<T> e796)
  {
   S.L(e796.GetType().Name.Length);
   try
   {
    S.L(797);
    S.L(800);
    S.L(801);
   }
   catch (E<T>)
   {
   }
   S.L(804);
  }
 }
 try
 {
 }
 catch (E<T> e805)
 {
  S.L(e805.GetType().Name.Length);
  try
  {
   S.L(807);
   a++;
  }
  catch (X e810)
  {
   S.L(e810.GetType().Name.Length);
   S.Th<T>(4);
   a++;
  }
  if (S.Off2(a) != 0)
  {
   S.Th<T>(6);
   a++;
   S.L(819);
  }
  if (S.Off)
  {
   S.L(821);
   S.L(a);
  }
 }
 catch (E<T[]> e825)
 {
 }
 try
 {
 }
 catch (F<T, string>)
 {
  S.L(a);
  try
  {
   S.L(a);
   a++;
  }
  catch (X)
  {
   S.L(833);
   a++;
  }
  S.L(836);
 }
 catch (Exception) when (S.Off2(a) != 0)
 {
 }
 if (S.Off)
 {
  try
  {
   S.L(838);
   a++;
   a++;
  }
  catch (E<T> e844)
  {
  }
  catch (E0) when (S.On)
  {
   a++;
   S.L(a);
   S.L(850);
  }
  for (int i851 = 0; i851 < 2; i851++)
  {
   S.Th<T>(4);
  }
  S.Th<T>(4);
 }
} }
class C3<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<U>(int a)
{
 S.L(856);
 try
 {
  a++;
 }
 catch (E<string> e859)
 {
  S.L(e859.GetType().Name.Length);
  for (int i860 = 0; i860 < 2; i860++)
  {
   try
   {
    S.L(a);
    a++;
    a++;
   }
   catch (E<U> e867)
   {
    S.L(e867.GetType().Name.Length);
    a++;
   }
   catch (E0)
   {
    S.L(a);
    a++;
    S.L(a);
   }
   if (S.Off2(a) != 0)
   {
    S.Th<T>(2);
    a++;
   }
   try
   {
    a++;
   }
   catch (E<T>)
   {
    S.L(a);
    S.L(a);
    S.L(886);
   }
   finally
   {
    S.L(888);
   }
  }
  if (S.Off2(a) != 0)
  {
   if (S.Off)
   {
    S.L(889);
    S.L(891);
   }
   try
   {
    S.L(a);
   }
   catch (F<T, T> e895)
   {
    S.L(e895.GetType().Name.Length);
    S.L(896);
   }
   try
   {
    a++;
    S.Th<T>(6);
   }
   catch (E<T[]>)
   {
   }
   finally
   {
    S.L(902);
   }
  }
  try
  {
   for (int i903 = 0; i903 < 2; i903++)
   {
    S.L(904);
    S.Th<U>(2);
   }
  }
  catch (E<U>)
  {
   if (S.OffT<U>())
   {
    S.Th<U>(4);
    S.Th<T>(4);
    a++;
   }
  }
  finally
  {
   S.L(914);
  }
 }
 catch (E<T>) when (S.Off2(a) != 0)
 {
  try
  {
   if (S.On)
   {
    S.L(915);
    S.L(918);
   }
   if (S.Rt(0))
   {
    S.L(920);
   }
  }
  catch (E<string>)
  {
   S.Th<T>(7);
   for (int i923 = 0; i923 < 2; i923++)
   {
    S.L(924);
    S.L(a);
   }
  }
  finally
  {
   S.L(928);
  }
 }
 if (S.Gt(2, 5))
 {
  S.L(929);
  S.L(931);
 }
 S.L(a);
 if (S.Off)
 {
  try
  {
   S.L(935);
  }
  catch (F<U, U>)
  {
  }
  catch (E<U[]>) when (a > 0)
  {
   S.L(a);
  }
 }
 else
 {
  try
  {
   S.L(939);
   S.L(942);
   S.L(944);
  }
  catch (E<T>)
  {
   S.L(945);
   a++;
   a++;
  }
  try
  {
  }
  catch (F<T, string>) when (S.Off)
  {
   S.L(952);
   a++;
   a++;
  }
  catch (Exception) { S.L(957); }
  if (a > 3)
  {
   a++;
   S.L(a);
   S.Th<U>(3);
  }
  else
  {
   S.Th<T>(2);
   S.L(a);
  }
 }
} }
class C4<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<X>(int a) where X : Exception
{
 S.L(968);
 S.Th<T>(0);
 try
 {
  if (S.Gt(0, 5))
  {
   S.Th<T>(8);
   S.L(974);
  }
 }
 catch (E<T> e975) when (S.Gt(4, 5))
 {
  S.L(e975.GetType().Name.Length);
  for (int i976 = 0; i976 < 2; i976++)
  {
   a++;
  }
 }
 finally
 {
  S.L(979);
 }
 try
 {
  try
  {
   S.L(981);
   S.L(a);
   a++;
  }
  catch (E<T>)
  {
  }
 }
 catch (E<T> e986)
 {
 }
 finally
 {
  S.L(987);
 }
 if (S.Rt(6))
 {
  if (S.Rt(2))
  {
   S.L(988);
  }
 }
 else
 {
  if (S.On)
  {
   S.L(991);
  }
  try
  {
   a++;
  }
  catch (E<T> e994)
  {
   S.L(e994.GetType().Name.Length);
   a++;
   S.L(a);
  }
  for (int i999 = 0; i999 < 2; i999++)
  {
   S.L(1001);
  }
 }
} }
class C5<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(1002);
 if (a > 3)
 {
  for (int i1003 = 0; i1003 < 2; i1003++)
  {
   if (S.OffT<T>())
   {
    S.L(1004);
    S.L(1007);
    S.L(1009);
   }
   try
   {
    S.Th<T>(5);
    a++;
    S.L(a);
   }
   catch (E0)
   {
    a++;
   }
   catch (F<T, string>) when (a > 2)
   {
    S.Th<T>(4);
    S.L(a);
   }
   if (a > 2)
   {
    S.L(1022);
   }
  }
 }
 try
 {
  try
  {
  }
  catch (E<T>)
  {
  }
  catch (E<T[]> e1024)
  {
  }
  try
  {
   S.L(a);
   a++;
  }
  catch (E<T> e1029)
  {
   S.L(e1029.GetType().Name.Length);
   S.L(a);
  }
  finally
  {
   S.L(1032);
  }
 }
 catch (Exception)
 {
  try
  {
   S.L(1034);
   S.L(a);
   S.Th<T>(8);
  }
  catch (E<T> e1039)
  {
   S.L(e1039.GetType().Name.Length);
   S.L(a);
  }
  if (S.Off)
  {
   a++;
   S.L(a);
   S.L(a);
  }
  if (S.Gt(0, 5))
  {
   S.L(1049);
   a++;
  }
 }
 S.L(1052);
} }
static class Program { public static bool T; static void Main(string[] args) { T = args.Length > 1; int rounds = args.Length > 0 ? int.Parse(args[0]) : 3;
 for (int r = 0; r < rounds; r++) { S.h = 17; S.n = 0; for (int k = 0; k < 6; k++) {
  try { C0<string>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C0<Version>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C0<int>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C1<string>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C1<Version>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C1<int>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C2<string>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C2<Version>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C2<int>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3<string>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3<Version>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3<int>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4<string>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4<Version>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4<int>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C5<string>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C5<Version>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C5<int>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
 } if (r == 0 || r == rounds - 1) Console.WriteLine(S.h); if (rounds > 3) Thread.Sleep(3); } } }
