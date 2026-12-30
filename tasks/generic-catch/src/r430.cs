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
 S.L(a);
 if (a > 1)
 {
  try
  {
   S.L(a);
  }
  finally
  {
   S.L(6);
  }
  try
  {
   S.L(a);
   S.Th<U>(4);
   try
   {
    S.L(11);
    S.L(13);
   }
   catch (E<T> e15) when (S.Off2(a) != 0)
   {
    S.L(e15.GetType().Name.Length);
    S.Th<T>(7);
    S.L(19);
   }
   catch (Exception) { S.L(20); }
  }
  catch (E<T[]>)
  {
   try
   {
    S.L(a);
   }
   catch (E<T>)
   {
    S.L(a);
    a++;
    S.L(27);
   }
   try
   {
    a++;
    S.L(a);
   }
   catch (Exception)
   {
    a++;
   }
   finally
   {
    S.L(35);
   }
   S.L(a);
  }
  catch (E<T> e38)
  {
   S.L(e38.GetType().Name.Length);
   try
   {
    S.Th<U>(6);
   }
   catch (E<U[]>)
   {
    S.L(42);
   }
  }
  S.L(a);
 }
 S.L(46);
 S.Th<U>(3);
} }
class C1<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(49);
 a++;
 a++;
 S.L(54);
 if (S.OffT<T>())
 {
  try
  {
   a++;
   S.Th<T>(6);
  }
  catch (E<T>)
  {
   S.L(a);
   S.L(63);
  }
  a++;
  try
  {
   S.Th<T>(1);
   a++;
  }
  catch (Exception) when (a > 2)
  {
   S.Th<T>(0);
  }
  catch (E<T> e72)
  {
   S.L(e72.GetType().Name.Length);
   S.L(73);
   S.Th<T>(7);
  }
  finally
  {
   S.L(77);
  }
 }
} }
class C2<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<U>(int a)
{
 S.L(78);
 try
 {
  try
  {
   S.L(79);
   try
   {
    S.L(a);
    S.L(83);
    a++;
   }
   catch (E<T[]> e87) when (S.Off)
   {
    S.L(e87.GetType().Name.Length);
    a++;
    S.Th<U>(7);
   }
   catch (Exception) { S.L(92); }
  }
  catch (E<T> e93)
  {
   S.L(e93.GetType().Name.Length);
   try
   {
    a++;
    S.Th<T>(8);
    a++;
   }
   catch (F<T, U> e100)
   {
   }
  }
  finally
  {
   S.L(101);
  }
 }
 catch (F<U, U>)
 {
  try
  {
   try
   {
    S.L(103);
    a++;
   }
   catch (E<T[]>)
   {
    S.Th<T>(2);
    S.L(108);
    S.Th<T>(0);
   }
   catch (E<T>)
   {
    S.L(a);
    S.L(115);
    S.L(117);
   }
   for (int i118 = 0; i118 < 2; i118++)
   {
    S.L(120);
   }
   if (S.Off)
   {
    S.Th<U>(3);
    S.L(a);
    S.L(125);
   }
  }
  catch (E<T>)
  {
   try
   {
    S.L(128);
    a++;
   }
   catch (E<U> e131)
   {
    S.L(e131.GetType().Name.Length);
    S.L(132);
    S.L(135);
   }
   a++;
  }
  try
  {
   if (S.Rt(1))
   {
    S.L(a);
   }
   if (S.Rt(6))
   {
    S.L(141);
   }
   else
   {
    S.L(a);
    S.L(144);
    S.L(146);
   }
  }
  finally
  {
   S.L(148);
  }
  S.L(a);
 }
 catch (E<U>)
 {
  if (S.On)
  {
   S.L(a);
   a++;
  }
 }
 try
 {
  for (int i155 = 0; i155 < 2; i155++)
  {
   try
   {
    a++;
   }
   catch (E<T>) when (S.Off2(a) != 0)
   {
    S.L(a);
    S.Th<T>(3);
    S.L(a);
   }
   catch (F<U, string> e164)
   {
    S.L(e164.GetType().Name.Length);
    S.Th<U>(1);
    a++;
    S.Th<U>(1);
   }
  }
  try
  {
  }
  catch (E0)
  {
  }
  catch (E<T>)
  {
   try
   {
    S.L(a);
   }
   catch (E<T[]>)
   {
    S.L(a);
   }
   catch (E<U>)
   {
   }
   try
   {
    a++;
   }
   catch (E<T> e177)
   {
    S.L(e177.GetType().Name.Length);
    a++;
    S.L(a);
   }
   try
   {
    S.Th<T>(5);
    S.L(a);
    S.L(a);
   }
   catch (F<U, T> e188)
   {
    S.L(e188.GetType().Name.Length);
    S.L(a);
    S.L(191);
    a++;
   }
   catch (F<T, string> e195)
   {
   }
  }
  if (a > 2)
  {
   if (S.On)
   {
    S.L(197);
    a++;
   }
   else
   {
    a++;
   }
   try
   {
    S.L(a);
   }
   catch (Exception)
   {
    S.Th<T>(6);
    S.L(207);
    S.Th<U>(8);
   }
  }
 }
 catch (F<U, U> e210) when (S.Off)
 {
  S.L(e210.GetType().Name.Length);
  try
  {
   S.L(211);
  }
  catch (E<U[]>)
  {
   if (!S.On)
   {
    S.Th<U>(2);
   }
   S.L(216);
   try
   {
    S.L(217);
   }
   catch (F<T, U> e219)
   {
   }
  }
  for (int i220 = 0; i220 < 2; i220++)
  {
   if (S.Gt(3, 5))
   {
    S.L(222);
    S.L(223);
   }
   else
   {
    S.L(225);
    S.L(227);
   }
   if (a > 1)
   {
    S.L(230);
    S.L(a);
    S.L(233);
   }
   try
   {
    S.L(a);
   }
   catch (Exception)
   {
   }
  }
  S.L(237);
 }
 catch (E<T[]> e239)
 {
  S.L(e239.GetType().Name.Length);
  try
  {
   if (S.OffT<T>())
   {
    S.Th<U>(3);
   }
   S.L(243);
   try
   {
    S.Th<U>(7);
   }
   catch (E<U> e246)
   {
    S.L(e246.GetType().Name.Length);
    S.Th<T>(3);
    S.L(249);
    S.L(251);
   }
   catch (E<string> e253)
   {
   }
  }
  catch (E0)
  {
  }
  catch (E<string>)
  {
   try
   {
    S.Th<T>(2);
   }
   catch (E<U>)
   {
    S.L(256);
   }
   catch (E<U[]> e258) when (S.Rt(5))
   {
    S.L(e258.GetType().Name.Length);
    S.L(a);
    S.Th<U>(3);
   }
   if (S.Off)
   {
    S.L(a);
    a++;
   }
   try
   {
    S.L(a);
    S.Th<T>(3);
   }
   finally
   {
    S.L(271);
   }
  }
  finally
  {
   S.L(272);
  }
  try
  {
   try
   {
    S.L(274);
   }
   catch (E<U[]>)
   {
    S.L(a);
    S.L(a);
    S.L(279);
   }
   try
   {
    S.Th<U>(5);
   }
   catch (F<T, T> e283)
   {
    S.L(e283.GetType().Name.Length);
    S.L(284);
    a++;
   }
   catch (E0)
   {
    S.L(a);
    S.L(a);
   }
   catch (F<U, T> e292)
   {
    S.L(e292.GetType().Name.Length);
    a++;
   }
   S.L(295);
  }
  catch (E0 e297)
  {
   S.L(e297.GetType().Name.Length);
   try
   {
    a++;
    S.L(301);
    S.L(303);
   }
   catch (E<U>)
   {
    S.Th<U>(2);
    S.L(306);
    S.L(a);
   }
   catch (E<T[]> e310)
   {
    S.L(e310.GetType().Name.Length);
    a++;
   }
   finally
   {
    S.L(313);
   }
   if (S.On)
   {
    S.Th<T>(5);
   }
   else
   {
    S.Th<T>(3);
    S.L(a);
    S.L(a);
   }
   if (S.Gt(4, 5))
   {
    a++;
    S.L(324);
    S.L(a);
   }
  }
  catch (E<T[]>)
  {
   try
   {
    S.L(a);
   }
   catch (E<T> e330)
   {
    S.L(e330.GetType().Name.Length);
    S.Th<U>(6);
    S.Th<U>(8);
   }
   catch (E<U> e335)
   {
    S.L(e335.GetType().Name.Length);
    S.L(337);
   }
   catch (E<T[]>) when (S.Gt(0, 5))
   {
   }
   S.L(338);
   try
   {
    S.L(a);
    S.Th<T>(7);
    a++;
   }
   catch (F<U, string>)
   {
    S.L(a);
    S.L(349);
   }
   catch (E<T> e350)
   {
    S.L(e350.GetType().Name.Length);
    S.L(352);
    S.L(354);
   }
   finally
   {
    S.L(355);
   }
  }
  catch (E<T> e356)
  {
   S.L(e356.GetType().Name.Length);
   if (a > 1)
   {
    S.L(a);
   }
   else
   {
    a++;
    S.L(a);
    S.L(363);
   }
   try
   {
    a++;
    S.Th<T>(4);
   }
   finally
   {
    S.L(369);
   }
  }
 }
 catch (E<T> e370)
 {
  S.L(e370.GetType().Name.Length);
  try
  {
   for (int i371 = 0; i371 < 2; i371++)
   {
    S.L(372);
    S.L(375);
   }
   try
   {
    S.Th<U>(4);
    a++;
    S.L(380);
   }
   finally
   {
    S.L(382);
   }
  }
  catch (F<U, T>)
  {
   a++;
  }
  if (S.Rt(5))
  {
   a++;
   try
   {
    S.L(387);
    S.L(389);
    S.L(a);
   }
   catch (E<string> e393)
   {
   }
   catch (E<T> e394)
   {
    S.L(e394.GetType().Name.Length);
    S.L(395);
   }
   try
   {
    S.L(397);
    S.Th<T>(0);
   }
   catch (F<T, T> e401) when (S.Off2(a) != 0)
   {
    S.L(e401.GetType().Name.Length);
    S.L(a);
    S.L(404);
    S.L(407);
   }
   catch (F<U, string> e408)
   {
    S.L(e408.GetType().Name.Length);
    a++;
    S.L(412);
   }
  }
  if (!S.On)
  {
   try
   {
    S.L(a);
   }
   finally
   {
    S.L(415);
   }
   if (S.OffT<T>())
   {
    a++;
   }
   try
   {
    S.L(a);
    S.L(421);
   }
   catch (Exception e422)
   {
   }
  }
 }
 if (S.Rt(6))
 {
  try
  {
   S.L(a);
   S.Th<T>(6);
  }
  catch (Exception e427) when (S.Rt(5))
  {
   S.L(e427.GetType().Name.Length);
   S.L(429);
   S.Th<T>(2);
   S.L(433);
  }
  catch (E<U> e434)
  {
   S.L(e434.GetType().Name.Length);
   S.L(436);
  }
  try
  {
   a++;
   S.Th<T>(1);
   a++;
  }
  catch (F<U, T>)
  {
   a++;
   S.L(a);
   a++;
  }
  try
  {
   S.Th<T>(2);
   S.Th<T>(3);
   S.L(453);
  }
  catch (E<T[]>)
  {
   S.Th<T>(1);
   S.Th<T>(4);
   S.L(a);
  }
  catch (E<string> e461)
  {
   S.L(e461.GetType().Name.Length);
   S.L(463);
   a++;
  }
 }
 else
 {
  S.L(a);
  try
  {
   S.L(469);
   S.Th<T>(1);
  }
  catch (E<T>)
  {
   S.L(473);
  }
  catch (Exception)
  {
   S.Th<T>(7);
  }
  finally
  {
   S.L(476);
  }
 }
} }
class C3<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<X>(int a) where X : Exception
{
 S.L(477);
 if (!S.On)
 {
  if (S.Off2(a) != 0)
  {
   if (S.OffT<T>())
   {
    S.L(479);
    a++;
    S.Th<T>(1);
   }
   else
   {
    S.L(485);
    S.Th<T>(3);
    S.L(489);
   }
  }
  else
  {
   try
   {
    S.L(490);
    a++;
    S.Th<T>(6);
   }
   catch (F<T, T>)
   {
    S.L(496);
   }
   catch (E<string> e498)
   {
    S.L(e498.GetType().Name.Length);
    S.L(500);
    S.L(a);
    a++;
   }
   catch (E<T> e505)
   {
    S.L(e505.GetType().Name.Length);
    S.Th<T>(0);
    a++;
    S.L(510);
   }
  }
 }
 try
 {
  try
  {
   if (!S.On)
   {
    S.L(512);
    S.L(515);
    a++;
   }
   if (S.On)
   {
    S.Th<T>(1);
    S.L(a);
   }
   else
   {
    S.L(522);
    S.L(524);
   }
  }
  catch (F<T, T> e526) when (S.Off)
  {
   S.L(e526.GetType().Name.Length);
   S.Th<T>(7);
   try
   {
    a++;
    S.L(531);
   }
   catch (E0 e533)
   {
    S.L(e533.GetType().Name.Length);
    S.L(a);
    S.L(537);
   }
   try
   {
    S.L(a);
    S.L(541);
    S.L(542);
   }
   catch (E<T> e544) when (S.OffT<T>())
   {
    S.L(e544.GetType().Name.Length);
    S.L(545);
    S.L(a);
   }
   catch (Exception) { S.L(549); }
  }
  catch (Exception) { S.L(550); }
 }
 catch (E<T>) when (S.Off)
 {
  if (a > 3)
  {
   if (S.Gt(3, 5))
   {
    S.L(552);
    a++;
   }
  }
  try
  {
   S.L(556);
   try
   {
    S.L(557);
    a++;
    S.L(561);
   }
   catch (Exception e563)
   {
    S.L(e563.GetType().Name.Length);
    S.L(a);
   }
  }
  catch (E<T[]>) when (S.Off)
  {
   try
   {
    S.L(566);
    a++;
    S.L(570);
   }
   catch (F<T, T> e572)
   {
    S.L(e572.GetType().Name.Length);
    S.L(a);
    a++;
    S.Th<T>(7);
   }
   catch (E<T>)
   {
    S.Th<T>(7);
   }
  }
  catch (E<T>) when (S.Rt(8))
  {
   try
   {
    S.L(582);
    a++;
    a++;
   }
   catch (F<T, string>)
   {
    a++;
   }
   catch (F<T, T> e589)
   {
    S.L(e589.GetType().Name.Length);
    S.L(591);
   }
   catch (E<T>) when (S.OffT<T>())
   {
    S.L(593);
   }
   S.L(594);
   if (S.Gt(4, 5))
   {
    S.L(596);
    a++;
   }
  }
  catch (X)
  {
   a++;
  }
  try
  {
  }
  catch (E<T>)
  {
  }
 }
 catch (E<T[]>)
 {
  S.L(602);
 }
 catch (E<T> e604)
 {
  S.L(e604.GetType().Name.Length);
  if (S.Gt(0, 5))
  {
   if (S.Off)
   {
    a++;
    S.L(608);
   }
  }
  S.L(a);
  S.Th<T>(5);
 }
 for (int i613 = 0; i613 < 2; i613++)
 {
  S.L(615);
 }
} }
static class C4 { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<T>(int a)
{
 S.L(616);
 try
 {
  try
  {
   if (a > 2)
   {
    S.Th<T>(2);
   }
   else
   {
    S.L(620);
   }
   S.L(621);
  }
  catch (E<T[]> e623)
  {
   S.L(e623.GetType().Name.Length);
   try
   {
    a++;
    S.L(627);
   }
   catch (E<T[]>)
   {
    S.L(628);
    S.L(a);
   }
   catch (Exception)
   {
    S.L(633);
   }
   try
   {
    S.L(635);
    S.L(637);
   }
   catch (F<T, T> e638) when (S.Off)
   {
    S.L(e638.GetType().Name.Length);
    S.Th<T>(8);
    S.L(a);
    S.L(644);
   }
   catch (E0) when (S.Off2(a) != 0)
   {
   }
   catch (Exception) { S.L(645); }
   try
   {
    S.L(a);
    S.Th<T>(2);
   }
   catch (E<T>)
   {
    S.Th<T>(8);
    S.L(653);
    S.L(654);
   }
   catch (Exception e656)
   {
    S.L(e656.GetType().Name.Length);
    S.L(a);
    S.Th<T>(8);
    a++;
   }
  }
  try
  {
   if (S.Off2(a) != 0)
   {
    S.Th<T>(4);
   }
   else
   {
    S.L(666);
    S.L(668);
    S.L(670);
   }
  }
  catch (E<T> e671)
  {
   S.L(e671.GetType().Name.Length);
   try
   {
    S.L(672);
    S.L(675);
    S.L(676);
   }
   catch (E<T> e678)
   {
    S.L(e678.GetType().Name.Length);
    a++;
    a++;
    S.L(683);
   }
  }
  if (a > 2)
  {
   S.L(a);
   if (S.On)
   {
    S.L(688);
    a++;
    S.Th<T>(8);
   }
  }
  else
  {
   try
   {
    a++;
   }
   catch (F<T, T> e695)
   {
    S.L(e695.GetType().Name.Length);
    S.L(697);
   }
   catch (E<T> e698) when (S.Gt(3, 5))
   {
   }
   try
   {
    S.L(700);
    S.Th<T>(1);
   }
   catch (E<T> e703)
   {
    S.L(e703.GetType().Name.Length);
    S.Th<T>(7);
    a++;
   }
   catch (E<T[]>) when (S.Rt(2))
   {
    S.L(709);
    S.L(a);
   }
   try
   {
    S.L(712);
    S.L(a);
   }
   catch (E<T>)
   {
    S.L(a);
   }
   catch (E<string>)
   {
    S.L(718);
   }
   finally
   {
    S.L(720);
   }
  }
 }
 catch (Exception e721)
 {
  S.L(e721.GetType().Name.Length);
  try
  {
   for (int i722 = 0; i722 < 2; i722++)
   {
    S.L(724);
   }
   if (S.Gt(3, 5))
   {
    S.L(726);
   }
   else
   {
    S.L(727);
    a++;
    S.L(732);
   }
   S.L(733);
  }
  catch (E<T>)
  {
   S.L(736);
  }
  catch (E0)
  {
   try
   {
    S.Th<T>(6);
    S.L(740);
   }
   catch (E<T>)
   {
    S.L(a);
   }
   try
   {
   }
   catch (F<T, string>)
   {
    a++;
    S.L(a);
   }
   catch (E0)
   {
    S.Th<T>(2);
    S.Th<T>(5);
   }
   catch (F<T, T>)
   {
    S.L(751);
   }
   finally
   {
    S.L(753);
   }
   a++;
  }
  catch (Exception e756)
  {
   S.L(e756.GetType().Name.Length);
   try
   {
    a++;
   }
   finally
   {
    S.L(759);
   }
   for (int i760 = 0; i760 < 2; i760++)
   {
    S.L(a);
    S.L(764);
    S.L(766);
   }
   a++;
  }
  S.Th<T>(6);
  try
  {
   try
   {
    S.Th<T>(4);
    S.Th<T>(0);
   }
   catch (E<T>) when (S.Off)
   {
   }
   catch (E<T>)
   {
    S.L(775);
    S.Th<T>(0);
    a++;
   }
   a++;
  }
  catch (E<T>)
  {
   if (S.OffT<T>())
   {
    S.L(783);
    S.Th<T>(2);
    S.L(787);
   }
  }
  catch (E<T[]> e789)
  {
   S.L(e789.GetType().Name.Length);
   if (S.Gt(1, 5))
   {
    a++;
   }
   S.L(792);
   S.Th<T>(6);
  }
 }
 finally
 {
  S.L(796);
 }
 S.L(798);
 try
 {
 }
 finally
 {
  S.L(799);
 }
} }
class C5<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<X>(int a) where X : Exception
{
 S.L(800);
 S.Th<T>(4);
 try
 {
  if (S.Gt(0, 5))
  {
   try
   {
    S.L(804);
    S.L(806);
    S.Th<T>(6);
   }
   catch (X)
   {
    S.L(810);
   }
   catch (Exception e811) when (S.Rt(5))
   {
    S.L(e811.GetType().Name.Length);
    S.Th<T>(6);
   }
   S.L(814);
  }
  else
  {
   try
   {
    S.L(a);
    S.L(819);
    S.L(a);
   }
   catch (E<T[]>) when (a > 3)
   {
    S.Th<T>(2);
   }
   catch (E<T>)
   {
    a++;
    a++;
   }
  }
  S.L(828);
 }
 catch (E<T>)
 {
  try
  {
   try
   {
    S.Th<T>(3);
   }
   catch (E<T[]> e832)
   {
    S.L(e832.GetType().Name.Length);
    S.Th<T>(2);
    S.L(835);
   }
   catch (X)
   {
    S.L(837);
   }
  }
  catch (E<T> e839)
  {
   S.L(e839.GetType().Name.Length);
   try
   {
    S.L(841);
   }
   catch (E<T>) when (!S.On)
   {
    S.L(843);
   }
   catch (F<T, T>) when (S.On)
   {
   }
   catch (X) when (S.Gt(1, 5))
   {
   }
   catch (Exception) { S.L(844); }
   S.Th<T>(1);
   for (int i847 = 0; i847 < 2; i847++)
   {
    S.Th<T>(2);
   }
  }
  catch (X)
  {
   if (S.Gt(2, 5))
   {
    a++;
    S.Th<T>(7);
    S.Th<T>(7);
   }
   S.Th<T>(0);
  }
  if (S.On)
  {
   for (int i858 = 0; i858 < 2; i858++)
   {
    S.Th<T>(1);
    a++;
   }
   if (S.Rt(3))
   {
    S.L(a);
    S.L(865);
   }
   try
   {
    S.L(867);
    S.Th<T>(2);
   }
   catch (E<string>)
   {
    S.L(872);
   }
   finally
   {
    S.L(873);
   }
  }
 }
 catch (X e874)
 {
 }
 if (S.Gt(1, 5))
 {
  try
  {
   try
   {
   }
   catch (E<T>)
   {
    S.L(a);
    a++;
   }
   finally
   {
    S.L(879);
   }
   try
   {
    S.L(881);
    a++;
   }
   catch (E<T[]> e884)
   {
    S.L(e884.GetType().Name.Length);
    S.L(886);
    S.L(a);
    S.L(a);
   }
   catch (E<T> e891)
   {
   }
   finally
   {
    S.L(892);
   }
  }
  catch (E<string> e893)
  {
   S.L(e893.GetType().Name.Length);
   try
   {
    S.L(895);
   }
   catch (F<T, string> e896)
   {
    S.L(e896.GetType().Name.Length);
    S.Th<T>(7);
    S.Th<T>(0);
    S.L(a);
   }
   catch (E<T>) when (S.Rt(0))
   {
    S.Th<T>(7);
    S.L(905);
    S.L(908);
   }
  }
  try
  {
   try
   {
    S.Th<T>(0);
    S.L(a);
    S.L(913);
   }
   catch (X)
   {
    a++;
    S.Th<T>(4);
    S.L(a);
   }
   finally
   {
    S.L(921);
   }
  }
  catch (F<T, string>)
  {
   for (int i922 = 0; i922 < 2; i922++)
   {
    S.L(923);
    S.Th<T>(6);
   }
   S.Th<T>(2);
  }
  catch (X) when (!S.On)
  {
   try
   {
    S.L(a);
    S.Th<T>(5);
    S.L(a);
   }
   catch (X)
   {
    a++;
   }
   S.L(937);
   try
   {
    S.L(940);
   }
   catch (E<T>)
   {
    S.L(a);
    S.L(a);
    a++;
   }
  }
  for (int i947 = 0; i947 < 2; i947++)
  {
   if (S.OffT<T>())
   {
    S.L(a);
    S.Th<T>(5);
   }
   try
   {
    S.L(953);
    S.L(954);
   }
   catch (E<string> e956)
   {
    S.L(e956.GetType().Name.Length);
    a++;
   }
   catch (E<T>) when (S.OffT<T>())
   {
    S.L(960);
    S.Th<T>(2);
   }
   try
   {
    S.Th<T>(2);
    a++;
    S.L(968);
   }
   catch (E<T> e969)
   {
    S.L(e969.GetType().Name.Length);
    S.L(971);
   }
   catch (E<T[]>)
   {
   }
  }
 }
 try
 {
  try
  {
   S.L(972);
   S.L(975);
   S.L(976);
  }
  catch (F<T, string> e978)
  {
   S.L(e978.GetType().Name.Length);
   S.L(980);
  }
  catch (E<T[]>)
  {
  }
  catch (E<T>) when (S.OffT<T>())
  {
   S.L(982);
   S.Th<T>(8);
   S.L(985);
  }
  a++;
 }
 catch (E<T>)
 {
  if (S.Gt(4, 5))
  {
   S.L(989);
   a++;
   S.L(a);
  }
  else
  {
   S.L(995);
   S.L(998);
   S.Th<T>(0);
  }
  S.Th<T>(5);
  try
  {
   S.L(a);
   a++;
  }
  catch (F<T, string> e1007) when (S.Gt(3, 5))
  {
   S.L(e1007.GetType().Name.Length);
   a++;
   S.L(a);
   S.Th<T>(5);
  }
  catch (Exception) { S.L(1014); }
 }
 S.L(a);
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
  try { C3<string>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3<Version>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3<int>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4.M<string>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4.M<Version>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4.M<int>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5<string>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5<Version>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5<int>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
 } if (r == 0 || r == rounds - 1) Console.WriteLine(S.h); if (rounds > 3) Thread.Sleep(3); } } }
