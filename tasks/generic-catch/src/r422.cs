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
 a++;
 try
 {
  try
  {
   if (S.Off)
   {
    S.L(4);
    S.L(6);
   }
   if (S.On)
   {
    S.L(8);
    S.L(11);
    S.L(13);
   }
  }
  catch (E<T>)
  {
   for (int i14 = 0; i14 < 2; i14++)
   {
    S.Th<T>(2);
    S.L(a);
   }
   try
   {
    a++;
   }
   catch (E<T> e21)
   {
    S.L(e21.GetType().Name.Length);
    S.Th<T>(0);
    a++;
    S.Th<T>(3);
   }
  }
  finally
  {
   S.L(28);
  }
  for (int i29 = 0; i29 < 2; i29++)
  {
   if (a > 1)
   {
    S.L(a);
   }
   else
   {
    a++;
   }
  }
 }
 catch (F<T, T>)
 {
  try
  {
   S.Th<T>(1);
  }
  catch (E<T>)
  {
   try
   {
    S.L(37);
    S.L(a);
    S.Th<T>(1);
   }
   catch (X) when (S.Off)
   {
    a++;
   }
   catch (F<T, string>)
   {
    S.L(a);
    S.L(a);
    S.L(48);
   }
   catch (E<T>)
   {
   }
  }
  if (!S.On)
  {
   try
   {
    S.L(50);
    S.L(a);
   }
   catch (F<T, T> e54) when (S.Gt(2, 5))
   {
    S.L(e54.GetType().Name.Length);
    S.L(a);
   }
   catch (E<T> e57)
   {
    S.L(e57.GetType().Name.Length);
    a++;
   }
   try
   {
    S.L(a);
   }
   finally
   {
    S.L(62);
   }
  }
 }
 try
 {
  try
  {
   a++;
  }
  catch (E<T[]>)
  {
  }
  catch (E<string>)
  {
   S.L(a);
  }
  catch (E<T>)
  {
   a++;
  }
  finally
  {
   S.L(69);
  }
 }
 catch (E<T> e70) when (a > 2)
 {
  S.L(e70.GetType().Name.Length);
  try
  {
   S.L(a);
  }
  catch (E<T> e73)
  {
  }
  S.L(a);
  S.L(a);
 }
 finally
 {
  S.L(78);
 }
 S.Th<T>(1);
 if (S.On)
 {
  try
  {
   S.L(82);
   S.L(84);
  }
  catch (E<T[]>)
  {
  }
 }
} }
class C1<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(85);
 try
 {
  try
  {
   if (S.Gt(1, 5))
   {
    S.L(87);
    S.Th<T>(6);
   }
  }
  catch (E<string> e90) when (a > 1)
  {
   S.L(e90.GetType().Name.Length);
   if (S.Gt(1, 5))
   {
    S.L(a);
    S.L(93);
    S.L(95);
   }
   if (S.On)
   {
    S.Th<T>(3);
    S.Th<T>(5);
    S.Th<T>(7);
   }
   else
   {
    S.L(a);
    S.Th<T>(3);
    S.Th<T>(0);
   }
   if (S.On)
   {
    S.L(110);
   }
  }
  catch (E<T[]> e111)
  {
   S.L(e111.GetType().Name.Length);
   if (S.Rt(2))
   {
    S.Th<T>(3);
    S.Th<T>(4);
   }
   try
   {
    S.L(117);
    S.L(118);
   }
   catch (E<T[]>)
   {
    S.L(121);
    S.Th<T>(1);
    S.L(124);
   }
   catch (Exception e126) when (S.Rt(7))
   {
    S.L(e126.GetType().Name.Length);
    S.L(128);
    S.L(129);
    S.L(131);
   }
   catch (E<string> e133)
   {
    S.L(e133.GetType().Name.Length);
    S.L(a);
   }
  }
  catch (E<T> e136)
  {
   S.L(e136.GetType().Name.Length);
   try
   {
    a++;
    S.L(140);
   }
   catch (F<T, string>)
   {
    S.L(142);
    S.Th<T>(8);
   }
   catch (E<T>) when (!S.On)
   {
   }
   catch (E<T> e145)
   {
    S.L(e145.GetType().Name.Length);
    S.L(146);
   }
   finally
   {
    S.L(148);
   }
   if (S.Gt(4, 5))
   {
    S.L(149);
   }
  }
  finally
  {
   S.L(151);
  }
  a++;
  try
  {
   if (S.Rt(3))
   {
    S.L(155);
    S.Th<T>(6);
   }
  }
  catch (Exception)
  {
   try
   {
    S.Th<T>(2);
    S.L(160);
   }
   catch (E<T>)
   {
    S.L(162);
    S.L(165);
    S.L(a);
   }
   for (int i168 = 0; i168 < 2; i168++)
   {
    S.Th<T>(4);
    S.L(a);
   }
  }
  finally
  {
   S.L(173);
  }
 }
 finally
 {
  S.L(174);
 }
 if (a > 0)
 {
  try
  {
   if (S.Off)
   {
    S.Th<T>(3);
    S.L(a);
   }
   try
   {
    a++;
    S.L(a);
    a++;
   }
   catch (F<T, string> e185)
   {
    S.L(e185.GetType().Name.Length);
    S.L(186);
   }
  }
  catch (E<T>)
  {
   try
   {
    S.L(188);
   }
   catch (E<T> e190)
   {
    S.L(e190.GetType().Name.Length);
    a++;
   }
  }
 }
 else
 {
  try
  {
   if (a > 3)
   {
    S.Th<T>(6);
    S.L(196);
   }
   try
   {
    S.L(198);
    S.L(199);
    S.L(a);
   }
   catch (E<T>) when (S.OffT<T>())
   {
   }
   catch (E<T>)
   {
    S.L(203);
    S.L(a);
    S.L(a);
   }
   try
   {
    a++;
    S.L(211);
   }
   catch (E<T[]>)
   {
    a++;
    S.L(216);
    S.Th<T>(8);
   }
  }
  catch (E<string> e219) when (S.Off)
  {
   S.L(e219.GetType().Name.Length);
   try
   {
    S.Th<T>(3);
   }
   catch (E<T[]> e222)
   {
    S.L(e222.GetType().Name.Length);
    S.Th<T>(4);
    a++;
   }
   finally
   {
    S.L(227);
   }
   S.L(a);
  }
  catch (E0)
  {
  }
  catch (E<T>)
  {
   try
   {
    S.L(231);
    S.Th<T>(0);
   }
   catch (E<T[]>)
   {
    S.L(a);
   }
   catch (E<T>) when (a > 3)
   {
    S.L(a);
    S.L(a);
   }
   S.L(a);
   if (S.Off)
   {
    a++;
    S.L(245);
   }
  }
  finally
  {
   S.L(246);
  }
  S.L(a);
  S.L(250);
 }
 S.L(a);
 try
 {
  try
  {
   S.L(254);
   a++;
   S.L(a);
  }
  catch (F<T, T>)
  {
   S.L(260);
  }
  a++;
 }
 catch (F<T, T> e263)
 {
  S.L(e263.GetType().Name.Length);
  if (S.Off2(a) != 0)
  {
   a++;
   S.Th<T>(5);
  }
  else
  {
   a++;
  }
  S.Th<T>(8);
 }
 catch (E<T> e272) when (S.Off)
 {
  S.L(e272.GetType().Name.Length);
  try
  {
   S.L(a);
   S.L(a);
  }
  catch (E<T>)
  {
  }
  catch (E<string> e277)
  {
   S.L(e277.GetType().Name.Length);
   S.Th<T>(0);
  }
  for (int i280 = 0; i280 < 2; i280++)
  {
   a++;
   S.L(284);
   S.L(286);
  }
 }
 catch (E<T[]>)
 {
  S.L(288);
  a++;
  try
  {
   S.Th<T>(4);
  }
  catch (E<T> e293)
  {
   S.L(e293.GetType().Name.Length);
   S.L(a);
   S.Th<T>(4);
  }
  finally
  {
   S.L(298);
  }
 }
 finally
 {
  S.L(299);
 }
 try
 {
  if (a > 3)
  {
   S.Th<T>(1);
   S.L(303);
   S.Th<T>(2);
  }
  S.L(a);
 }
 catch (E<T> e308)
 {
  S.L(e308.GetType().Name.Length);
  S.L(310);
  try
  {
   S.L(a);
   a++;
  }
  catch (F<T, string>)
  {
   S.L(316);
   S.L(317);
   S.L(320);
  }
  catch (E<T> e321)
  {
   S.L(e321.GetType().Name.Length);
   S.Th<T>(7);
   S.L(325);
   S.L(326);
  }
 }
 S.L(329);
} }
class C2<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<X>(int a) where X : Exception
{
 S.L(330);
 try
 {
  try
  {
   try
   {
    S.L(a);
   }
   catch (F<T, string>)
   {
    S.L(333);
    S.Th<T>(0);
    S.L(337);
   }
   catch (F<T, T> e339)
   {
    S.L(e339.GetType().Name.Length);
    S.L(340);
    S.L(343);
    S.L(a);
   }
   catch (X)
   {
    S.L(a);
   }
  }
  catch (E<T>)
  {
   if (S.Off)
   {
    S.L(348);
    S.Th<T>(7);
   }
  }
  catch (X) when (S.Rt(5))
  {
   for (int i352 = 0; i352 < 2; i352++)
   {
    S.L(354);
   }
  }
  try
  {
   if (S.Gt(0, 5))
   {
    a++;
   }
   else
   {
    S.Th<T>(1);
   }
   for (int i359 = 0; i359 < 2; i359++)
   {
    S.L(361);
   }
   for (int i362 = 0; i362 < 2; i362++)
   {
    S.Th<T>(0);
    S.Th<T>(6);
    a++;
   }
  }
  catch (F<T, string> e369)
  {
   S.L(e369.GetType().Name.Length);
   try
   {
    S.Th<T>(3);
   }
   catch (F<T, T>)
   {
    S.L(373);
    S.L(375);
   }
   catch (E<T>) when (a > 3)
   {
    S.Th<T>(1);
   }
   catch (Exception) when (S.Rt(5))
   {
    S.L(379);
    S.Th<T>(6);
   }
  }
  catch (F<T, T>) when (S.Off)
  {
   try
   {
    a++;
    S.Th<T>(3);
   }
   catch (Exception e386)
   {
    S.L(e386.GetType().Name.Length);
    a++;
   }
   finally
   {
    S.L(389);
   }
  }
  finally
  {
   S.L(390);
  }
  try
  {
   try
   {
    S.L(a);
    S.L(393);
   }
   catch (E<T> e395)
   {
    S.L(e395.GetType().Name.Length);
    S.L(396);
    a++;
   }
   if (!S.On)
   {
    a++;
   }
   else
   {
    S.Th<T>(3);
   }
   if (S.Gt(4, 5))
   {
    S.Th<T>(1);
    S.L(a);
   }
   else
   {
    S.Th<T>(7);
    S.L(410);
    S.L(412);
   }
  }
  finally
  {
   S.L(414);
  }
 }
 catch (E<T[]> e415)
 {
  S.L(e415.GetType().Name.Length);
  for (int i416 = 0; i416 < 2; i416++)
  {
   try
   {
    S.L(418);
    S.L(419);
   }
   catch (E<T>)
   {
    a++;
    S.Th<T>(0);
    S.L(426);
   }
   catch (X)
   {
    S.L(428);
   }
   S.L(a);
   if (S.Rt(6))
   {
    S.Th<T>(1);
    a++;
   }
  }
  try
  {
   try
   {
    S.L(436);
    S.L(437);
   }
   catch (E<T> e439)
   {
    S.L(e439.GetType().Name.Length);
    S.L(441);
   }
   a++;
   try
   {
    S.L(444);
    a++;
    a++;
   }
   catch (E0)
   {
    S.L(450);
    S.L(452);
   }
   catch (E<T>)
   {
    S.L(455);
    S.L(a);
   }
  }
  catch (E<T>)
  {
   if (!S.On)
   {
    a++;
   }
   else
   {
    a++;
   }
   if (S.Gt(2, 5))
   {
    S.L(a);
   }
   a++;
  }
 }
 S.L(467);
 try
 {
  try
  {
   S.L(468);
   S.L(a);
  }
  catch (Exception)
  {
   S.L(472);
  }
  finally
  {
   S.L(474);
  }
 }
 catch (E<T> e475)
 {
  S.L(e475.GetType().Name.Length);
  for (int i476 = 0; i476 < 2; i476++)
  {
   a++;
   S.Th<T>(6);
   S.L(a);
  }
 }
 if (S.Off)
 {
  try
  {
   S.Th<T>(2);
  }
  catch (E<string>) when (a > 1)
  {
   S.L(485);
   S.L(488);
   S.L(490);
  }
  catch (E<T> e491) when (S.Off)
  {
   S.L(e491.GetType().Name.Length);
   a++;
   S.Th<T>(6);
  }
  catch (E<T>) when (S.On)
  {
   S.L(a);
   S.L(498);
   a++;
  }
  catch (Exception) { S.L(502); }
 }
} }
class C3<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(503);
 try
 {
  try
  {
   try
   {
    S.L(505);
    S.L(a);
   }
   catch (E<T>) when (S.On)
   {
    a++;
   }
   catch (Exception) { S.L(510); }
   a++;
   try
   {
    S.L(514);
    S.Th<T>(3);
   }
   catch (E<T[]> e517) when (S.OffT<T>())
   {
    S.L(e517.GetType().Name.Length);
    S.L(518);
    S.L(520);
    S.L(a);
   }
   catch (E<string>)
   {
    S.L(524);
    S.Th<T>(0);
   }
  }
  catch (E<T>)
  {
   try
   {
    S.L(529);
   }
   catch (F<T, string> e530)
   {
    S.L(e530.GetType().Name.Length);
    S.L(a);
    S.L(534);
    S.L(536);
   }
   S.L(538);
   try
   {
    S.L(a);
    S.L(a);
   }
   catch (F<T, string> e543)
   {
    S.L(e543.GetType().Name.Length);
    S.L(545);
    a++;
    S.Th<T>(7);
   }
   catch (Exception)
   {
    S.L(550);
   }
  }
  finally
  {
   S.L(552);
  }
 }
 catch (E<T[]>)
 {
 }
 catch (E<T>)
 {
  for (int i553 = 0; i553 < 2; i553++)
  {
   if (S.Off)
   {
    S.Th<T>(8);
    S.L(a);
    S.L(559);
   }
   if (S.On)
   {
    a++;
    a++;
    S.L(a);
   }
   else
   {
    S.L(a);
   }
   a++;
  }
  S.L(571);
 }
 try
 {
  for (int i572 = 0; i572 < 2; i572++)
  {
   S.Th<T>(5);
   S.L(576);
   S.L(578);
  }
 }
 catch (E<string>)
 {
  for (int i579 = 0; i579 < 2; i579++)
  {
   S.Th<T>(3);
   S.L(583);
  }
  a++;
 }
 catch (E<T> e586)
 {
  S.L(e586.GetType().Name.Length);
  S.L(a);
  try
  {
  }
  catch (F<T, T>)
  {
   S.L(590);
   S.L(591);
   S.L(593);
  }
  try
  {
  }
  catch (F<T, T>)
  {
   S.Th<T>(5);
   S.L(a);
  }
 }
 if (a > 0)
 {
  if (S.Off)
  {
   S.L(600);
  }
 }
 if (S.Gt(3, 5))
 {
  a++;
  try
  {
   S.L(603);
  }
  catch (E<T>) when (!S.On)
  {
  }
  catch (E<T>)
  {
   S.Th<T>(3);
  }
  finally
  {
   S.L(607);
  }
 }
} }
class C4<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<X>(int a) where X : Exception
{
 S.L(608);
 if (S.Off)
 {
  try
  {
   try
   {
    a++;
   }
   catch (F<T, T>)
   {
    S.L(611);
    S.L(614);
   }
   finally
   {
    S.L(615);
   }
   if (S.On)
   {
    S.L(617);
   }
   a++;
  }
  catch (F<T, T>)
  {
   for (int i620 = 0; i620 < 2; i620++)
   {
    S.Th<T>(5);
    S.L(624);
    S.L(625);
   }
   S.L(a);
   try
   {
    a++;
   }
   finally
   {
    S.L(631);
   }
  }
  catch (E<T> e632)
  {
   S.L(e632.GetType().Name.Length);
   S.L(634);
   try
   {
    S.L(a);
    a++;
   }
   catch (E<T>)
   {
    S.Th<T>(2);
    S.Th<T>(8);
    S.L(644);
   }
  }
  catch (E<string>)
  {
   try
   {
   }
   catch (E<T[]> e645)
   {
   }
  }
  try
  {
   S.L(646);
   for (int i648 = 0; i648 < 2; i648++)
   {
    S.Th<T>(6);
    S.L(652);
    S.L(654);
   }
   for (int i655 = 0; i655 < 2; i655++)
   {
    a++;
    a++;
   }
  }
  catch (E<T>)
  {
  }
 }
 for (int i660 = 0; i660 < 2; i660++)
 {
  if (a > 3)
  {
   S.L(661);
   a++;
   S.L(a);
  }
  else
  {
   a++;
   S.L(670);
   S.L(a);
  }
  if (S.On)
  {
   S.L(a);
   a++;
  }
  else
  {
   a++;
  }
  S.L(a);
 }
} }
static class C5 { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<T>(int a)
{
 S.L(681);
 try
 {
  S.L(682);
  if (!S.On)
  {
   a++;
   if (S.On)
   {
    S.L(a);
    S.Th<T>(5);
    a++;
   }
   if (S.Rt(0))
   {
    a++;
   }
  }
  S.Th<T>(8);
 }
 catch (E<T[]> e696)
 {
  S.L(e696.GetType().Name.Length);
  try
  {
   try
   {
   }
   catch (E<T> e697)
   {
   }
  }
  catch (E<T>)
  {
   if (S.Off)
   {
    S.Th<T>(5);
    a++;
    S.L(702);
   }
   else
   {
    S.L(a);
   }
   if (S.Off)
   {
    S.Th<T>(3);
   }
   else
   {
    S.L(708);
    S.L(a);
   }
   try
   {
    a++;
   }
   finally
   {
    S.L(714);
   }
  }
  catch (E<T[]> e715)
  {
   S.L(e715.GetType().Name.Length);
   if (S.OffT<T>())
   {
    S.L(716);
    a++;
   }
   else
   {
    S.Th<T>(7);
    S.L(723);
   }
  }
 }
 for (int i724 = 0; i724 < 2; i724++)
 {
  S.L(726);
  try
  {
   S.L(a);
  }
  finally
  {
   S.L(729);
  }
 }
 if (S.Off)
 {
  try
  {
   S.L(a);
   S.Th<T>(2);
   S.Th<T>(6);
  }
  catch (F<T, string> e736)
  {
   S.L(e736.GetType().Name.Length);
   S.Th<T>(5);
   S.L(a);
   S.L(742);
  }
  catch (F<T, T> e743)
  {
   S.L(e743.GetType().Name.Length);
   S.L(a);
  }
 }
 else
 {
  a++;
 }
 if (S.Off)
 {
  try
  {
   S.L(a);
   S.L(750);
  }
  catch (E<T[]> e752)
  {
  }
  catch (E<string>)
  {
   S.L(a);
   S.L(a);
  }
  catch (E<T>)
  {
   a++;
   S.L(759);
  }
  try
  {
   a++;
  }
  finally
  {
   S.L(763);
  }
 }
} }
static class Program { public static bool T; static void Main(string[] args) { T = args.Length > 1; int rounds = args.Length > 0 ? int.Parse(args[0]) : 3;
 for (int r = 0; r < rounds; r++) { S.h = 17; S.n = 0; for (int k = 0; k < 6; k++) {
  try { C0<string>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C0<Version>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C0<int>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C1<string>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C1<Version>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C1<int>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C2<string>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C2<Version>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C2<int>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C3<string>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C3<Version>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C3<int>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4<string>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4<Version>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4<int>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5.M<string>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5.M<Version>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5.M<int>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
 } if (r == 0 || r == rounds - 1) Console.WriteLine(S.h); if (rounds > 3) Thread.Sleep(3); } } }
