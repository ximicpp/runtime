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
   S.L(3);
  }
  finally
  {
   S.L(4);
  }
  S.L(5);
  try
  {
   try
   {
    a++;
    a++;
   }
   catch (E<T> e11)
   {
    S.L(e11.GetType().Name.Length);
    S.L(a);
   }
   catch (Exception)
   {
    S.L(a);
    S.L(16);
    S.L(a);
   }
   S.Th<T>(4);
  }
  catch (E<T[]>)
  {
   S.L(a);
   if (S.Rt(6))
   {
    a++;
    S.Th<T>(4);
    S.Th<T>(6);
   }
   else
   {
    S.Th<T>(2);
    S.L(32);
    S.L(34);
   }
  }
 }
 catch (E<T>)
 {
  if (S.Off2(a) != 0)
  {
   try
   {
    S.L(a);
    S.L(39);
   }
   catch (E<string>)
   {
    S.L(a);
    S.L(42);
   }
   finally
   {
    S.L(44);
   }
  }
  else
  {
   for (int i45 = 0; i45 < 2; i45++)
   {
    S.Th<T>(7);
    S.L(a);
    S.L(51);
   }
   try
   {
    S.L(53);
    a++;
    S.L(a);
   }
   catch (E0 e58) when (S.OffT<T>())
   {
    S.L(e58.GetType().Name.Length);
    a++;
    a++;
   }
   catch (E<T[]>)
   {
    S.Th<T>(7);
   }
   try
   {
    S.L(66);
   }
   catch (Exception e67)
   {
   }
  }
  for (int i68 = 0; i68 < 2; i68++)
  {
   S.L(69);
  }
  try
  {
   a++;
   try
   {
    a++;
    a++;
   }
   catch (E<T>)
   {
   }
   try
   {
    S.Th<T>(1);
    a++;
    S.Th<T>(6);
   }
   catch (X) when (S.On)
   {
    a++;
    S.Th<T>(3);
   }
   catch (E<T> e87) when (a > 0)
   {
    S.L(e87.GetType().Name.Length);
    S.L(89);
   }
   catch (Exception) { S.L(90); }
  }
  catch (X)
  {
  }
 }
 catch (E0)
 {
  a++;
  a++;
  try
  {
   try
   {
    S.L(96);
    S.L(98);
   }
   catch (E<T>)
   {
    S.Th<T>(8);
    S.L(101);
    a++;
   }
   catch (Exception)
   {
    a++;
    a++;
    S.Th<T>(0);
   }
   try
   {
    a++;
   }
   catch (E<T[]> e113)
   {
    S.L(e113.GetType().Name.Length);
    a++;
    S.L(116);
    S.Th<T>(6);
   }
   for (int i120 = 0; i120 < 2; i120++)
   {
    a++;
    S.L(124);
    a++;
   }
  }
  catch (E<T> e127)
  {
   S.L(e127.GetType().Name.Length);
   S.L(a);
   try
   {
    S.Th<T>(8);
    a++;
    S.L(134);
   }
   catch (E<T>)
   {
    S.L(a);
    S.L(138);
    S.Th<T>(8);
   }
   finally
   {
    S.L(142);
   }
  }
  catch (E0)
  {
   for (int i143 = 0; i143 < 2; i143++)
   {
    a++;
    a++;
    S.L(148);
   }
   a++;
  }
  catch (X e152)
  {
   S.L(e152.GetType().Name.Length);
   if (S.OffT<T>())
   {
    S.L(153);
    S.L(156);
    S.L(158);
   }
   try
   {
    a++;
   }
   catch (E<T> e161)
   {
    S.L(e161.GetType().Name.Length);
    S.L(163);
    S.Th<T>(2);
   }
   try
   {
    S.L(a);
    S.L(169);
    S.L(a);
   }
   catch (E0 e172)
   {
    S.L(e172.GetType().Name.Length);
    S.L(174);
   }
  }
 }
 try
 {
  if (S.Gt(0, 5))
  {
   S.Th<T>(5);
   for (int i177 = 0; i177 < 2; i177++)
   {
    S.L(178);
   }
  }
  else
  {
   try
   {
    S.L(a);
   }
   catch (F<T, T>)
   {
    a++;
    S.Th<T>(1);
   }
  }
  for (int i186 = 0; i186 < 2; i186++)
  {
   try
   {
    a++;
   }
   catch (E<T>) when (S.Rt(4))
   {
    S.L(a);
    S.L(191);
   }
   catch (F<T, string> e193) when (S.Rt(2))
   {
    S.L(e193.GetType().Name.Length);
    S.L(194);
    S.L(a);
   }
   catch (E0 e198)
   {
    S.L(e198.GetType().Name.Length);
    S.L(200);
    S.L(202);
   }
   try
   {
    S.L(204);
    S.L(205);
    S.Th<T>(6);
   }
   finally
   {
    S.L(209);
   }
  }
 }
 catch (X)
 {
  if (S.Rt(6))
  {
   if (!S.On)
   {
    S.L(210);
    S.Th<T>(4);
    S.L(a);
   }
   else
   {
    a++;
    S.L(218);
   }
  }
  else
  {
   if (S.Off)
   {
    S.L(a);
    a++;
    S.L(a);
   }
   try
   {
    S.L(226);
    S.L(228);
   }
   catch (X)
   {
   }
   try
   {
    S.L(231);
    S.L(232);
   }
   catch (X) when (S.OffT<T>())
   {
    S.L(235);
   }
   catch (Exception) { S.L(236); }
  }
  S.L(238);
  if (a > 1)
  {
   S.L(a);
  }
 }
 S.L(a);
 try
 {
  S.L(243);
  if (S.Rt(4))
  {
   a++;
   S.Th<T>(0);
  }
  a++;
 }
 catch (Exception)
 {
 }
 S.L(251);
} }
class C1<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<X>(int a) where X : Exception
{
 S.L(253);
 a++;
 try
 {
  try
  {
   S.Th<T>(6);
  }
  catch (E<T>)
  {
   S.Th<T>(0);
   S.L(261);
  }
  catch (E<T[]> e262)
  {
   S.L(e262.GetType().Name.Length);
   S.L(a);
  }
 }
 catch (E0)
 {
  for (int i265 = 0; i265 < 2; i265++)
  {
   S.Th<T>(8);
  }
 }
 catch (F<T, T>) when (!S.On)
 {
  try
  {
   S.Th<T>(6);
  }
  catch (E<T> e270) when (!S.On)
  {
  }
  catch (E<T>)
  {
   S.L(272);
   S.Th<T>(5);
  }
  catch (E<T[]> e275)
  {
  }
 }
 catch (F<T, T>)
 {
  try
  {
   S.Th<T>(2);
  }
  finally
  {
   S.L(278);
  }
 }
 a++;
 S.L(282);
} }
class C2<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<U>(int a)
{
 S.L(283);
 if (S.Gt(2, 5))
 {
  S.L(284);
  try
  {
   a++;
   try
   {
    S.Th<U>(2);
    S.L(291);
    a++;
   }
   catch (E0)
   {
    S.L(295);
   }
  }
  catch (Exception)
  {
   if (!S.On)
   {
    S.Th<U>(4);
    a++;
   }
   else
   {
    S.L(a);
    S.L(302);
    S.Th<U>(7);
   }
   for (int i306 = 0; i306 < 2; i306++)
   {
    a++;
    S.Th<T>(0);
    S.L(311);
   }
  }
  finally
  {
   S.L(313);
  }
 }
 try
 {
  try
  {
  }
  catch (F<T, T>)
  {
   S.Th<T>(7);
   S.L(316);
  }
  catch (E<T>)
  {
   S.L(318);
  }
  a++;
  if (S.Rt(3))
  {
   S.L(323);
   S.L(a);
   S.L(326);
  }
 }
 catch (E<U[]> e328)
 {
  S.L(e328.GetType().Name.Length);
  try
  {
   a++;
   S.L(a);
  }
  catch (E<T[]>) when (S.On)
  {
   S.Th<T>(2);
   S.L(a);
   S.L(337);
  }
  catch (E<T> e339)
  {
  }
  try
  {
   a++;
   S.L(a);
  }
  catch (F<T, T>)
  {
   S.L(345);
   S.L(346);
   S.L(a);
  }
  catch (E<U[]>)
  {
   a++;
   a++;
  }
  if (S.Gt(1, 5))
  {
   S.L(354);
   S.Th<T>(5);
   S.L(358);
  }
 }
 catch (E<U> e360) when (S.Gt(1, 5))
 {
  S.L(e360.GetType().Name.Length);
  if (S.OffT<U>())
  {
   S.Th<U>(0);
  }
  else
  {
   S.L(364);
   a++;
  }
 }
 try
 {
  try
  {
   S.L(367);
   S.L(a);
  }
  catch (E<U>)
  {
   S.L(372);
   a++;
  }
  catch (E<T> e375) when (S.Gt(1, 5))
  {
   S.L(e375.GetType().Name.Length);
   S.L(376);
   S.Th<U>(3);
  }
  catch (E<T>)
  {
   S.L(381);
  }
  try
  {
   a++;
   S.L(a);
   S.L(387);
  }
  catch (E<T> e388)
  {
   S.L(e388.GetType().Name.Length);
   S.L(390);
  }
  try
  {
   S.Th<T>(4);
   a++;
   S.L(396);
  }
  catch (E<string>)
  {
   S.L(a);
   S.L(399);
   S.Th<T>(2);
  }
 }
 catch (E<U[]>)
 {
  S.L(a);
 }
} }
class C3<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<U>(int a)
{
 S.L(405);
 if (S.Gt(3, 5))
 {
  try
  {
   S.L(407);
   for (int i408 = 0; i408 < 2; i408++)
   {
    a++;
   }
   S.Th<U>(4);
  }
  catch (Exception e413) when (S.On)
  {
   S.L(e413.GetType().Name.Length);
   try
   {
    a++;
    S.L(416);
   }
   finally
   {
    S.L(418);
   }
   try
   {
    S.Th<U>(4);
    S.Th<U>(2);
   }
   catch (Exception)
   {
    S.L(423);
   }
  }
  catch (E<U>)
  {
  }
 }
 S.L(426);
 try
 {
  if (S.Off)
  {
   a++;
   try
   {
    S.L(a);
    S.Th<T>(6);
   }
   catch (F<T, U> e433)
   {
    S.L(e433.GetType().Name.Length);
    a++;
    S.L(a);
   }
   try
   {
    S.L(438);
   }
   catch (F<U, string> e440) when (S.Off2(a) != 0)
   {
    S.L(e440.GetType().Name.Length);
    S.L(441);
    S.Th<U>(4);
   }
   catch (E<U> e445)
   {
    S.L(e445.GetType().Name.Length);
    S.L(446);
    S.L(a);
   }
  }
  try
  {
  }
  catch (F<U, string> e450)
  {
   S.L(e450.GetType().Name.Length);
   try
   {
    S.L(452);
    S.L(454);
   }
   catch (E<U[]>)
   {
    S.L(455);
    S.L(458);
   }
   catch (E<T> e459)
   {
    S.L(e459.GetType().Name.Length);
    a++;
    S.L(462);
    S.Th<U>(6);
   }
  }
  catch (E<T>)
  {
   S.L(467);
  }
 }
 catch (E<U[]> e468)
 {
  S.L(e468.GetType().Name.Length);
  S.L(a);
  if (S.Off)
  {
   a++;
  }
  try
  {
   if (S.Rt(2))
   {
    S.L(473);
    a++;
    S.L(477);
   }
   try
   {
    a++;
    S.L(482);
    S.L(483);
   }
   catch (E<T>)
   {
    S.Th<U>(6);
    S.L(a);
   }
   catch (E<U> e489)
   {
    S.L(e489.GetType().Name.Length);
    a++;
   }
   try
   {
    S.L(493);
   }
   catch (E<T[]> e494)
   {
   }
   catch (E<T>)
   {
    S.L(495);
    a++;
    a++;
   }
  }
  catch (Exception)
  {
   try
   {
    S.Th<T>(2);
   }
   catch (E<U> e503)
   {
    S.L(e503.GetType().Name.Length);
    S.L(505);
   }
   catch (E<T[]> e506)
   {
    S.L(e506.GetType().Name.Length);
    S.L(507);
   }
   finally
   {
    S.L(509);
   }
   try
   {
    S.L(510);
   }
   catch (Exception e512) when (S.Off)
   {
    S.L(e512.GetType().Name.Length);
    S.Th<T>(1);
    a++;
   }
   catch (Exception) { S.L(517); }
  }
 }
 try
 {
  if (S.Gt(2, 5))
  {
   S.L(519);
   a++;
  }
  if (!S.On)
  {
   S.L(523);
   a++;
   S.L(526);
  }
  else
  {
   S.L(528);
   a++;
   S.L(533);
  }
 }
 catch (E0)
 {
  try
  {
   S.L(535);
  }
  catch (E<U>)
  {
   S.L(a);
   a++;
  }
  catch (E<T[]> e540) when (S.Off)
  {
   S.L(e540.GetType().Name.Length);
   S.L(a);
   S.Th<U>(7);
  }
  if (S.Gt(1, 5))
  {
   S.Th<U>(4);
   S.L(547);
  }
  S.Th<T>(8);
 }
 catch (E<T> e551)
 {
  S.L(e551.GetType().Name.Length);
  if (S.Off2(a) != 0)
  {
   S.L(552);
   a++;
   a++;
  }
  else
  {
   S.L(a);
   S.L(561);
  }
  for (int i562 = 0; i562 < 2; i562++)
  {
   S.L(564);
   S.L(566);
  }
 }
 try
 {
  try
  {
   S.L(567);
  }
  catch (E<string> e569)
  {
   S.L(e569.GetType().Name.Length);
   S.L(571);
   a++;
   S.L(575);
  }
  catch (E<T>)
  {
   a++;
   S.L(578);
   S.L(580);
  }
 }
 catch (F<U, string>)
 {
  try
  {
   S.L(582);
   a++;
   S.Th<U>(1);
  }
  catch (F<U, T> e588)
  {
   S.L(e588.GetType().Name.Length);
   a++;
   a++;
  }
  catch (F<U, U> e593)
  {
   S.L(e593.GetType().Name.Length);
   S.L(a);
  }
  if (S.Off)
  {
   S.Th<U>(3);
   S.L(599);
   a++;
  }
  else
  {
   S.Th<U>(4);
  }
  try
  {
   S.L(605);
  }
  catch (E<U>)
  {
   S.Th<U>(3);
   a++;
   S.Th<T>(1);
  }
 }
 catch (E<T>)
 {
  try
  {
   S.L(a);
   S.L(615);
   S.L(617);
  }
  catch (F<U, U> e618) when (S.OffT<T>())
  {
   S.L(e618.GetType().Name.Length);
   S.Th<T>(1);
   S.L(621);
  }
  catch (Exception) { S.L(623); }
  S.Th<T>(2);
  try
  {
   a++;
   S.L(628);
   S.L(631);
  }
  catch (E0 e632)
  {
   S.L(e632.GetType().Name.Length);
   S.L(633);
  }
 }
 finally
 {
  S.L(635);
 }
 a++;
} }
class C4<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(638);
 try
 {
  for (int i639 = 0; i639 < 2; i639++)
  {
   try
   {
    S.L(a);
    S.L(a);
    S.Th<T>(4);
   }
   catch (F<T, T>) when (S.On)
   {
    a++;
    S.L(a);
   }
   catch (Exception e650)
   {
    S.L(e650.GetType().Name.Length);
    S.L(652);
    a++;
   }
   finally
   {
    S.L(655);
   }
   S.Th<T>(2);
   try
   {
    S.Th<T>(0);
   }
   catch (E<T>) when (S.Rt(1))
   {
   }
   catch (E<T>)
   {
    S.L(660);
   }
  }
  S.Th<T>(5);
 }
 catch (F<T, T>) when (S.Gt(1, 5))
 {
 }
 catch (Exception e664)
 {
  S.L(e664.GetType().Name.Length);
  if (S.Off)
  {
   S.L(a);
  }
  if (S.Off)
  {
   try
   {
    S.L(a);
   }
   finally
   {
    S.L(669);
   }
   S.L(671);
  }
  else
  {
   try
   {
    S.L(673);
    S.L(a);
    S.Th<T>(7);
   }
   catch (E<T> e678)
   {
    S.L(e678.GetType().Name.Length);
    S.L(a);
    S.Th<T>(5);
    a++;
   }
   finally
   {
    S.L(685);
   }
   a++;
  }
  S.Th<T>(4);
 }
 if (S.Off2(a) != 0)
 {
  a++;
  if (S.Off2(a) != 0)
  {
   if (S.Off2(a) != 0)
   {
    a++;
    a++;
    S.Th<T>(4);
   }
   if (S.OffT<T>())
   {
    S.L(a);
    S.L(701);
    a++;
   }
   else
   {
    S.L(704);
    S.Th<T>(0);
    S.L(a);
   }
  }
  try
  {
   if (S.Gt(4, 5))
   {
    S.L(711);
    S.L(713);
    S.L(a);
   }
   try
   {
    a++;
    S.Th<T>(7);
    S.Th<T>(8);
   }
   catch (F<T, string> e722)
   {
    S.L(e722.GetType().Name.Length);
    a++;
    S.Th<T>(3);
   }
   catch (E<T>)
   {
    S.L(a);
    a++;
   }
  }
  catch (E<T> e731) when (S.Rt(4))
  {
  }
  catch (Exception e732)
  {
   S.L(e732.GetType().Name.Length);
   S.L(734);
   S.Th<T>(5);
   S.L(a);
  }
 }
 else
 {
  S.L(739);
 }
 if (S.Off2(a) != 0)
 {
  S.L(741);
  for (int i743 = 0; i743 < 2; i743++)
  {
   a++;
   S.L(746);
  }
 }
 else
 {
  S.Th<T>(7);
  try
  {
   S.L(750);
   S.L(752);
  }
  finally
  {
   S.L(754);
  }
  try
  {
   S.L(a);
   a++;
   S.L(759);
  }
  catch (E<T[]>) when (S.Rt(5))
  {
   a++;
   a++;
  }
  catch (E<T>)
  {
   a++;
   S.L(a);
  }
 }
 if (!S.On)
 {
  if (S.Gt(2, 5))
  {
   S.Th<T>(3);
   S.L(772);
   S.L(774);
  }
  if (S.OffT<T>())
  {
   S.L(a);
   S.L(778);
  }
  else
  {
   S.L(779);
   S.L(a);
  }
 }
 try
 {
  S.L(783);
  S.L(785);
  try
  {
   a++;
   a++;
   a++;
  }
  finally
  {
   S.L(793);
  }
 }
 catch (E<T>)
 {
 }
 finally
 {
  S.L(794);
 }
} }
static class C5 { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<T>(int a)
{
 S.L(795);
 S.L(a);
 S.L(798);
 S.Th<T>(3);
} }
static class Program { public static bool T; static void Main(string[] args) { T = args.Length > 1; int rounds = args.Length > 0 ? int.Parse(args[0]) : 3;
 for (int r = 0; r < rounds; r++) { S.h = 17; S.n = 0; for (int k = 0; k < 6; k++) {
  try { C0<string>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C0<Version>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C0<int>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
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
  try { C5.M<string>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5.M<Version>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5.M<int>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
 } if (r == 0 || r == rounds - 1) Console.WriteLine(S.h); if (rounds > 3) Thread.Sleep(3); } } }
