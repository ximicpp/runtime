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
 try
 {
  try
  {
   try
   {
   }
   catch (E<T>) when (S.Gt(2, 5))
   {
    S.Th<T>(2);
    S.Th<T>(4);
    S.L(a);
   }
   catch (X)
   {
    S.L(8);
   }
   catch (E0)
   {
   }
   S.Th<T>(2);
  }
  catch (E<T> e12)
  {
   S.L(e12.GetType().Name.Length);
   try
   {
    S.L(14);
    S.L(a);
   }
   catch (X e17)
   {
    S.L(e17.GetType().Name.Length);
    S.Th<T>(2);
   }
   catch (E<T>)
   {
   }
   try
   {
   }
   catch (E<T>)
   {
    S.L(a);
    a++;
    S.L(25);
   }
   finally
   {
    S.L(26);
   }
   S.L(28);
  }
  catch (X) when (S.OffT<T>())
  {
   S.Th<T>(2);
   try
   {
    S.Th<T>(1);
    a++;
    S.L(35);
   }
   catch (E<T>) when (S.OffT<T>())
   {
    S.L(38);
   }
   catch (X)
   {
    S.L(a);
   }
   catch (E<T> e41)
   {
    S.L(e41.GetType().Name.Length);
    S.Th<T>(8);
    S.L(44);
    S.L(46);
   }
  }
  catch (E<string> e48)
  {
   S.L(e48.GetType().Name.Length);
   try
   {
   }
   catch (E<T[]>)
   {
    a++;
    S.L(52);
   }
  }
 }
 catch (F<T, string>)
 {
 }
 if (S.Gt(2, 5))
 {
  try
  {
   S.L(a);
   if (S.Off2(a) != 0)
   {
    S.L(55);
    S.L(57);
   }
   S.L(59);
  }
  catch (E0)
  {
   try
   {
    S.L(62);
    a++;
    S.L(66);
   }
   catch (X e67)
   {
    S.L(e67.GetType().Name.Length);
    S.Th<T>(3);
   }
   a++;
  }
 }
 try
 {
  try
  {
   a++;
   S.L(74);
   S.Th<T>(6);
  }
  catch (Exception e78) when (S.Rt(8))
  {
   S.L(e78.GetType().Name.Length);
   a++;
  }
  catch (E<T>)
  {
   S.L(a);
   S.L(83);
  }
  try
  {
   S.L(85);
  }
  catch (E0 e87)
  {
   S.L(e87.GetType().Name.Length);
   S.L(a);
   S.L(90);
  }
 }
 catch (E<T[]> e92)
 {
  S.L(e92.GetType().Name.Length);
  try
  {
   a++;
   S.L(95);
   S.L(98);
  }
  catch (E<T>)
  {
   S.L(a);
   S.L(a);
   S.L(103);
  }
  catch (Exception e105)
  {
   S.L(e105.GetType().Name.Length);
   S.L(a);
   S.L(a);
  }
 }
 catch (X e110)
 {
  S.L(e110.GetType().Name.Length);
  try
  {
   S.L(a);
   S.Th<T>(7);
  }
  catch (E<T[]>)
  {
   S.Th<T>(5);
   a++;
  }
  catch (E<T> e119)
  {
   S.L(e119.GetType().Name.Length);
   S.L(a);
   S.L(a);
  }
  if (S.On)
  {
   S.L(125);
  }
  else
  {
   a++;
   S.L(129);
   S.L(a);
  }
 }
 for (int i132 = 0; i132 < 2; i132++)
 {
  if (a > 3)
  {
   S.L(134);
   S.L(136);
   S.Th<T>(7);
  }
 }
 if (S.Off)
 {
  try
  {
   S.L(a);
   S.L(141);
  }
  catch (E<T>)
  {
   S.Th<T>(2);
  }
  if (S.OffT<T>())
  {
   S.L(a);
   S.L(a);
   S.Th<T>(4);
  }
 }
 else
 {
  if (a > 2)
  {
   S.L(151);
  }
  else
  {
   S.L(154);
   S.L(156);
  }
  try
  {
   S.Th<T>(2);
   S.L(a);
  }
  catch (E<T>)
  {
   S.L(a);
   a++;
   S.L(166);
  }
  catch (E0)
  {
  }
  catch (E<string>)
  {
   S.L(168);
   S.Th<T>(7);
  }
  finally
  {
   S.L(171);
  }
  S.L(a);
 }
} }
class C1<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<U>(int a)
{
 S.L(174);
 try
 {
  if (!S.On)
  {
   for (int i175 = 0; i175 < 2; i175++)
   {
    S.L(a);
   }
  }
  else
  {
   if (S.Gt(3, 5))
   {
    S.Th<T>(7);
    S.L(181);
    S.L(183);
   }
   else
   {
    S.L(185);
    S.L(186);
   }
  }
 }
 catch (E<U>) when (S.Gt(2, 5))
 {
 }
 catch (E<U[]>)
 {
  if (a > 0)
  {
   if (S.OffT<T>())
   {
    S.L(a);
    a++;
   }
   if (S.Gt(4, 5))
   {
    S.Th<T>(7);
    a++;
   }
   S.L(a);
  }
  try
  {
   for (int i198 = 0; i198 < 2; i198++)
   {
    a++;
    S.L(202);
    S.Th<U>(7);
   }
   for (int i205 = 0; i205 < 2; i205++)
   {
    S.L(207);
   }
   try
   {
    S.L(208);
    a++;
   }
   catch (E<U[]>)
   {
    a++;
   }
   catch (E<T>)
   {
    a++;
    S.Th<U>(3);
   }
   finally
   {
    S.L(218);
   }
  }
  catch (E<T>)
  {
   try
   {
    a++;
    a++;
   }
   catch (E<T> e223)
   {
    S.L(e223.GetType().Name.Length);
    S.L(a);
    a++;
   }
   finally
   {
    S.L(228);
   }
   if (S.Rt(5))
   {
    S.L(a);
   }
   S.L(231);
  }
  finally
  {
   S.L(233);
  }
 }
 a++;
 if (S.On)
 {
  try
  {
   if (S.Gt(0, 5))
   {
    a++;
    S.L(a);
   }
  }
  catch (E<T>)
  {
  }
  catch (E<T[]>)
  {
   try
   {
   }
   catch (Exception) when (S.Off)
   {
   }
   catch (Exception) { S.L(240); }
  }
 }
 else
 {
  S.Th<U>(7);
 }
 try
 {
 }
 catch (Exception)
 {
  if (S.Off)
  {
   S.L(a);
   S.L(246);
   a++;
  }
  else
  {
   S.L(249);
   S.Th<U>(2);
   S.L(254);
  }
  if (S.Off2(a) != 0)
  {
   S.L(256);
   S.L(258);
   S.L(260);
  }
  try
  {
  }
  catch (E<U>) when (S.Rt(3))
  {
   S.L(261);
   S.L(264);
  }
  catch (E<T> e265)
  {
   S.L(e265.GetType().Name.Length);
   S.Th<U>(5);
   S.L(268);
   S.Th<T>(0);
  }
  catch (E<U>)
  {
   S.Th<U>(3);
  }
 }
} }
class C2<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(274);
 a++;
 S.L(278);
 for (int i279 = 0; i279 < 2; i279++)
 {
  if (S.Gt(3, 5))
  {
   S.L(280);
   S.L(a);
   S.L(284);
  }
  else
  {
   S.L(a);
   S.L(289);
  }
  S.L(290);
  S.L(a);
 }
} }
class C3<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<X>(int a) where X : Exception
{
 S.L(294);
 if (!S.On)
 {
  if (S.Off)
  {
   if (S.Off)
   {
    S.L(296);
   }
  }
  try
  {
   try
   {
    S.L(a);
    S.Th<T>(1);
   }
   catch (E<T> e301)
   {
    S.L(e301.GetType().Name.Length);
    S.L(303);
    a++;
    S.Th<T>(2);
   }
   a++;
   try
   {
    S.L(a);
   }
   catch (F<T, string>)
   {
    S.Th<T>(6);
    a++;
   }
   finally
   {
    S.L(316);
   }
  }
  catch (Exception)
  {
   if (S.Off)
   {
    S.Th<T>(7);
    a++;
   }
   S.L(322);
  }
  S.L(324);
 }
 else
 {
  try
  {
   for (int i325 = 0; i325 < 2; i325++)
   {
    S.L(327);
   }
  }
  catch (E<T>)
  {
   try
   {
    S.Th<T>(3);
   }
   catch (E<T[]>)
   {
    S.L(331);
   }
   catch (X e332)
   {
    S.L(e332.GetType().Name.Length);
    S.L(333);
    S.L(336);
    S.L(338);
   }
  }
  finally
  {
   S.L(339);
  }
 }
 try
 {
  try
  {
   S.L(a);
   S.Th<T>(7);
  }
  catch (F<T, string> e344)
  {
   S.L(e344.GetType().Name.Length);
   S.L(a);
   S.L(a);
  }
  catch (X)
  {
   S.L(350);
   S.L(351);
  }
  catch (E<T>)
  {
   S.Th<T>(5);
   a++;
  }
  if (!S.On)
  {
   S.L(358);
  }
 }
 catch (E<T>)
 {
  if (S.Rt(4))
  {
   S.Th<T>(4);
  }
  S.L(361);
  try
  {
   S.Th<T>(6);
  }
  catch (E<T>) when (S.Off)
  {
   a++;
  }
  catch (E<T[]> e367) when (S.OffT<T>())
  {
   S.L(e367.GetType().Name.Length);
   a++;
   S.L(370);
  }
  catch (F<T, T>)
  {
   S.Th<T>(0);
  }
 }
 catch (X e374)
 {
  S.L(e374.GetType().Name.Length);
  try
  {
   S.L(a);
   S.L(378);
   S.L(a);
  }
  catch (Exception e381)
  {
   S.L(e381.GetType().Name.Length);
   S.L(382);
   S.Th<T>(3);
  }
  try
  {
   S.Th<T>(7);
   S.L(388);
  }
  catch (E<T> e390) when (a > 1)
  {
   S.L(e390.GetType().Name.Length);
   S.Th<T>(5);
   S.L(393);
  }
  catch (Exception) { S.L(395); }
  try
  {
  }
  catch (E<string>)
  {
  }
 }
 if (S.Rt(1))
 {
  a++;
 }
 S.L(a);
} }
class C4<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(400);
 if (!S.On)
 {
  try
  {
   try
   {
    S.Th<T>(7);
    S.L(404);
    S.L(406);
   }
   catch (E<T> e407)
   {
    S.L(e407.GetType().Name.Length);
    S.Th<T>(6);
    S.L(a);
    S.L(413);
   }
   finally
   {
    S.L(414);
   }
   if (S.Rt(4))
   {
    S.L(a);
    S.L(418);
    S.L(420);
   }
   else
   {
    S.Th<T>(4);
   }
  }
  catch (E<T>) when (S.Off)
  {
  }
  catch (Exception) { S.L(423); }
 }
 if (S.Gt(4, 5))
 {
  S.L(424);
 }
 for (int i426 = 0; i426 < 2; i426++)
 {
  try
  {
   S.L(427);
   a++;
  }
  catch (E0) when (S.Off)
  {
   S.L(432);
   S.L(434);
  }
  catch (E<T>)
  {
   a++;
   S.L(a);
   S.L(a);
  }
  if (S.Off2(a) != 0)
  {
   a++;
   S.L(443);
  }
  else
  {
   S.L(445);
  }
  try
  {
   a++;
  }
  catch (E<T>)
  {
   S.L(a);
   S.L(452);
  }
 }
 a++;
} }
class C5<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<X>(int a) where X : Exception
{
 S.L(455);
 S.Th<T>(1);
 for (int i458 = 0; i458 < 2; i458++)
 {
  if (S.Rt(2))
  {
   try
   {
    a++;
   }
   catch (F<T, T>)
   {
    S.L(461);
    S.L(464);
   }
   S.L(465);
  }
  if (S.Off2(a) != 0)
  {
   if (a > 0)
   {
    S.Th<T>(2);
    S.L(469);
    S.Th<T>(5);
   }
   else
   {
    S.Th<T>(2);
    S.L(a);
   }
   try
   {
    a++;
    S.L(480);
   }
   catch (E<T[]> e481) when (S.Gt(1, 5))
   {
    S.L(e481.GetType().Name.Length);
    S.L(a);
    S.L(484);
   }
   catch (X e486)
   {
    S.L(e486.GetType().Name.Length);
    S.L(487);
    S.L(489);
    a++;
   }
   catch (Exception)
   {
    S.L(494);
    a++;
   }
  }
  try
  {
   S.L(498);
   try
   {
    a++;
    S.L(a);
   }
   catch (E<string> e503)
   {
    S.L(e503.GetType().Name.Length);
    a++;
    S.L(506);
   }
   finally
   {
    S.L(508);
   }
  }
  catch (Exception)
  {
  }
 }
 try
 {
  for (int i509 = 0; i509 < 2; i509++)
  {
   if (S.Gt(4, 5))
   {
    S.L(510);
    S.Th<T>(6);
   }
  }
 }
 catch (E<T> e514)
 {
  S.L(e514.GetType().Name.Length);
  try
  {
   a++;
   for (int i517 = 0; i517 < 2; i517++)
   {
    S.Th<T>(5);
    a++;
    a++;
   }
   for (int i524 = 0; i524 < 2; i524++)
   {
    S.L(525);
   }
  }
  catch (F<T, T> e527)
  {
   S.L(e527.GetType().Name.Length);
   if (S.Rt(7))
   {
    S.Th<T>(7);
    S.L(531);
   }
   S.L(533);
  }
  catch (X)
  {
   for (int i534 = 0; i534 < 2; i534++)
   {
    S.L(536);
    S.L(538);
    S.L(a);
   }
   if (S.Off)
   {
    S.L(541);
   }
  }
  try
  {
   try
   {
    S.L(544);
    S.Th<T>(7);
    S.Th<T>(3);
   }
   catch (Exception e549)
   {
    S.L(e549.GetType().Name.Length);
    a++;
   }
   if (a > 2)
   {
    S.L(552);
    a++;
    S.L(557);
   }
   if (S.Rt(2))
   {
    S.L(559);
   }
  }
  catch (F<T, string>)
  {
   a++;
  }
  catch (F<T, T> e562) when (S.Off2(a) != 0)
  {
   S.L(e562.GetType().Name.Length);
   S.L(a);
   try
   {
    S.L(566);
   }
   catch (E<T[]> e567)
   {
    S.L(e567.GetType().Name.Length);
    S.L(a);
    a++;
   }
   finally
   {
    S.L(572);
   }
   S.Th<T>(8);
  }
  catch (E<T>) when (a > 3)
  {
   if (S.OffT<T>())
   {
    S.Th<T>(2);
   }
   S.L(577);
   try
   {
    S.L(580);
    S.L(581);
   }
   finally
   {
    S.L(583);
   }
  }
  try
  {
   a++;
   try
   {
    a++;
   }
   catch (X e588)
   {
    S.L(e588.GetType().Name.Length);
    S.L(590);
    S.Th<T>(0);
   }
   catch (E0 e593) when (S.Gt(4, 5))
   {
    S.L(e593.GetType().Name.Length);
    S.L(594);
    S.Th<T>(5);
   }
  }
  catch (E0)
  {
   try
   {
    a++;
    S.L(601);
    a++;
   }
   catch (E<T>) when (S.Off)
   {
    a++;
    S.L(a);
    S.L(608);
   }
   catch (F<T, T>)
   {
    S.L(611);
    S.L(612);
    a++;
   }
   S.L(616);
   if (!S.On)
   {
    S.L(a);
   }
  }
 }
 catch (E0 e620)
 {
  S.L(e620.GetType().Name.Length);
  if (!S.On)
  {
   try
   {
    S.L(622);
    a++;
   }
   catch (Exception)
   {
    S.L(625);
   }
   a++;
   S.L(630);
  }
  else
  {
   try
   {
    S.L(a);
    S.L(633);
    a++;
   }
   catch (E<T[]> e637)
   {
    S.L(e637.GetType().Name.Length);
    a++;
   }
   catch (E<T>)
   {
    a++;
    S.L(643);
    S.L(a);
   }
   catch (X) when (S.On)
   {
    S.L(647);
    S.L(649);
    S.Th<T>(3);
   }
   try
   {
    S.L(653);
   }
   catch (E<T>) when (S.OffT<T>())
   {
    a++;
   }
   catch (Exception) { S.L(656); }
   for (int i657 = 0; i657 < 2; i657++)
   {
    a++;
    S.L(660);
    S.L(a);
   }
  }
  try
  {
   try
   {
    S.L(665);
    a++;
   }
   catch (F<T, T>)
   {
    S.Th<T>(1);
    a++;
   }
   catch (E0)
   {
    S.L(a);
    S.Th<T>(4);
    S.L(a);
   }
   try
   {
   }
   catch (F<T, string> e678)
   {
   }
   if (S.Gt(2, 5))
   {
    a++;
    S.L(681);
    S.L(a);
   }
  }
  catch (F<T, T>)
  {
   if (a > 0)
   {
    a++;
    S.Th<T>(0);
    S.Th<T>(2);
   }
   else
   {
    S.L(692);
    a++;
    S.L(696);
   }
   try
   {
    a++;
    S.L(a);
   }
   catch (X)
   {
    S.L(a);
    S.L(a);
    S.L(a);
   }
   catch (F<T, T>)
   {
   }
   catch (E<T>)
   {
    a++;
    a++;
   }
   finally
   {
    S.L(711);
   }
   try
   {
    S.L(a);
    S.Th<T>(1);
    S.L(717);
   }
   catch (E<T>)
   {
    S.L(718);
   }
  }
  catch (E<T>)
  {
   try
   {
    S.Th<T>(6);
    a++;
    S.L(724);
   }
   catch (E<T>)
   {
    a++;
   }
   if (S.On)
   {
    S.L(729);
    S.L(730);
    S.L(732);
   }
  }
  catch (X)
  {
   if (S.Off)
   {
    a++;
    a++;
    S.L(739);
   }
   S.Th<T>(8);
  }
  S.L(743);
 }
 catch (E<T[]> e744)
 {
  S.L(e744.GetType().Name.Length);
  S.L(746);
  if (S.OffT<T>())
  {
   S.Th<T>(0);
   S.Th<T>(6);
  }
  else
  {
   if (S.Off)
   {
    S.L(a);
    a++;
   }
   else
   {
    S.Th<T>(6);
   }
  }
 }
 finally
 {
  S.L(757);
 }
 a++;
 try
 {
  S.L(761);
 }
 catch (X e762)
 {
  S.L(e762.GetType().Name.Length);
  if (S.Off2(a) != 0)
  {
   a++;
  }
  else
  {
   S.L(a);
  }
  try
  {
   S.Th<T>(8);
   S.L(a);
  }
  finally
  {
   S.L(771);
  }
  for (int i772 = 0; i772 < 2; i772++)
  {
   S.L(774);
   S.L(776);
   S.L(778);
  }
 }
 catch (E<T>)
 {
  if (S.Gt(4, 5))
  {
   S.L(780);
   S.L(782);
   S.L(a);
  }
  else
  {
   S.L(786);
   S.L(787);
  }
  try
  {
   S.L(790);
  }
  catch (E<T[]>) when (S.On)
  {
   S.L(a);
   S.L(793);
  }
  catch (Exception) { S.L(795); }
  try
  {
   S.Th<T>(0);
  }
  catch (F<T, string>)
  {
   S.L(799);
   S.L(800);
   S.Th<T>(8);
  }
 }
} }
static class Program { public static bool T; static void Main(string[] args) { T = args.Length > 1; int rounds = args.Length > 0 ? int.Parse(args[0]) : 3;
 for (int r = 0; r < rounds; r++) { S.h = 17; S.n = 0; for (int k = 0; k < 6; k++) {
  try { C0<string>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C0<Version>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C0<int>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C1<string>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C1<Version>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C1<int>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C2<string>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C2<Version>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C2<int>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3<string>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3<Version>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3<int>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C4<string>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C4<Version>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C4<int>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5<string>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5<Version>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5<int>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
 } if (r == 0 || r == rounds - 1) Console.WriteLine(S.h); if (rounds > 3) Thread.Sleep(3); } } }
