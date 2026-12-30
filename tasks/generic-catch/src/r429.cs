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
 if (S.Gt(1, 5))
 {
  if (S.OffT<T>())
  {
   for (int i2 = 0; i2 < 2; i2++)
   {
    S.L(3);
   }
   if (S.Gt(2, 5))
   {
    a++;
    S.Th<T>(7);
    S.L(10);
   }
   else
   {
    S.L(a);
    S.Th<T>(3);
   }
  }
  try
  {
   for (int i15 = 0; i15 < 2; i15++)
   {
    S.L(a);
    S.L(19);
    a++;
   }
  }
  catch (E<T>)
  {
   S.L(22);
   try
   {
    S.Th<T>(8);
   }
   catch (E<T> e26)
   {
    S.L(e26.GetType().Name.Length);
    S.L(a);
    a++;
    S.Th<T>(4);
   }
   if (S.Rt(4))
   {
    S.L(34);
    S.Th<T>(5);
   }
  }
 }
 if (!S.On)
 {
  for (int i37 = 0; i37 < 2; i37++)
  {
   S.L(38);
   S.L(a);
   S.L(42);
  }
  try
  {
  }
  catch (F<T, string>)
  {
   a++;
   a++;
   S.L(48);
  }
  catch (Exception e50)
  {
   S.L(e50.GetType().Name.Length);
   S.L(a);
   S.L(53);
  }
  if (!S.On)
  {
   S.L(a);
   S.L(57);
  }
 }
 try
 {
  for (int i59 = 0; i59 < 2; i59++)
  {
   S.L(61);
   S.Th<T>(8);
   S.L(65);
  }
 }
 catch (E<T> e66)
 {
  S.L(e66.GetType().Name.Length);
  for (int i67 = 0; i67 < 2; i67++)
  {
   S.L(69);
  }
  try
  {
   S.L(a);
   S.L(73);
   S.L(a);
  }
  catch (F<T, T> e76)
  {
   S.L(e76.GetType().Name.Length);
   a++;
   S.L(79);
  }
  catch (E<T[]> e81) when (S.Off)
  {
   S.L(e81.GetType().Name.Length);
   S.L(83);
   S.Th<T>(2);
  }
 }
 try
 {
  S.L(87);
 }
 catch (E<T> e88)
 {
  S.L(e88.GetType().Name.Length);
  for (int i89 = 0; i89 < 2; i89++)
  {
   S.L(91);
   a++;
  }
  try
  {
   S.L(a);
   S.Th<T>(5);
  }
  finally
  {
   S.L(98);
  }
  try
  {
   S.Th<T>(6);
   a++;
  }
  catch (E<T>)
  {
   S.L(a);
   S.L(a);
  }
  catch (E<T[]>) when (S.On)
  {
   S.L(108);
  }
 }
 finally
 {
  S.L(109);
 }
} }
class C1<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<U>(int a)
{
 S.L(110);
 for (int i111 = 0; i111 < 2; i111++)
 {
  if (S.Off)
  {
   if (!S.On)
   {
    S.Th<T>(5);
    S.L(115);
    a++;
   }
   S.L(119);
   try
   {
    S.L(a);
   }
   catch (E0 e122)
   {
   }
  }
  else
  {
   try
   {
    S.L(a);
    S.Th<U>(2);
    a++;
   }
   catch (F<T, string> e129)
   {
    S.L(e129.GetType().Name.Length);
    S.L(a);
   }
   catch (E0)
   {
    S.L(133);
   }
   S.Th<T>(7);
   if (!S.On)
   {
    S.Th<U>(2);
   }
  }
 }
 try
 {
 }
 catch (E<U>)
 {
  S.L(139);
  try
  {
   if (a > 3)
   {
    S.L(140);
    S.L(a);
   }
   if (S.On)
   {
    S.L(a);
    a++;
   }
   S.Th<U>(7);
  }
  finally
  {
   S.L(150);
  }
 }
 try
 {
  if (S.Off2(a) != 0)
  {
   try
   {
    S.Th<U>(0);
   }
   catch (E<string>)
   {
    S.L(a);
   }
   catch (E0 e155)
   {
    S.L(e155.GetType().Name.Length);
    S.Th<U>(0);
   }
   catch (E<T>)
   {
    S.L(158);
    a++;
   }
   try
   {
    S.L(162);
   }
   catch (F<U, T> e164)
   {
    S.L(e164.GetType().Name.Length);
    a++;
    a++;
   }
   catch (E<U> e169) when (S.Gt(0, 5))
   {
    S.L(e169.GetType().Name.Length);
    S.L(170);
   }
   catch (Exception)
   {
    S.Th<U>(6);
    S.L(a);
    S.L(176);
   }
  }
  if (S.Gt(0, 5))
  {
   try
   {
    S.Th<U>(0);
    S.L(a);
   }
   finally
   {
    S.L(182);
   }
   if (S.Rt(8))
   {
    a++;
    S.L(185);
    S.L(a);
   }
   else
   {
    S.L(a);
    a++;
    S.L(a);
   }
   for (int i195 = 0; i195 < 2; i195++)
   {
    a++;
    S.L(199);
   }
  }
  if (S.Off)
  {
   for (int i200 = 0; i200 < 2; i200++)
   {
    a++;
   }
   if (S.OffT<U>())
   {
    a++;
    a++;
    S.L(a);
   }
   try
   {
    S.L(210);
    S.L(a);
   }
   catch (Exception)
   {
    S.L(214);
    S.L(a);
   }
  }
 }
 catch (E<T> e217)
 {
  S.L(e217.GetType().Name.Length);
  S.Th<U>(0);
  try
  {
   try
   {
    S.Th<U>(1);
    S.L(223);
   }
   catch (E<T[]>) when (S.OffT<T>())
   {
   }
   catch (F<U, T>)
   {
    S.L(224);
    S.L(226);
   }
  }
  finally
  {
   S.L(228);
  }
  if (S.On)
  {
   try
   {
    S.L(a);
   }
   catch (E<string>)
   {
    a++;
    a++;
   }
   catch (E0)
   {
    S.L(236);
    S.L(a);
   }
   catch (E<T>)
   {
    S.L(239);
   }
   S.L(242);
   try
   {
    a++;
    S.L(246);
    S.L(248);
   }
   catch (F<T, T>)
   {
    S.L(250);
   }
   catch (E<U>) when (S.Gt(3, 5))
   {
    S.L(252);
   }
   finally
   {
    S.L(253);
   }
  }
 }
 if (S.Off2(a) != 0)
 {
  if (S.OffT<U>())
  {
   S.L(a);
   a++;
  }
  S.L(258);
 }
} }
static class C2 { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<T>(int a)
{
 S.L(260);
 if (S.Gt(3, 5))
 {
  if (a > 2)
  {
   a++;
   if (!S.On)
   {
    S.L(a);
    S.Th<T>(1);
    S.Th<T>(2);
   }
   else
   {
    S.L(a);
    S.L(271);
    S.L(274);
   }
  }
  for (int i275 = 0; i275 < 2; i275++)
  {
   if (S.OffT<T>())
   {
    S.Th<T>(3);
    S.Th<T>(6);
    S.L(280);
   }
   else
   {
    S.L(282);
   }
   S.L(a);
   S.L(a);
  }
  try
  {
   S.Th<T>(4);
   try
   {
    S.L(291);
   }
   catch (E<T>)
   {
    a++;
    S.L(294);
   }
   try
   {
    S.L(297);
   }
   catch (E<T>)
   {
    a++;
   }
  }
  catch (E<string>)
  {
   if (S.Rt(7))
   {
    S.L(301);
    a++;
   }
   try
   {
    a++;
    S.L(306);
   }
   catch (E<T>)
   {
    a++;
    S.Th<T>(6);
   }
   catch (E<T[]>) when (S.Gt(0, 5))
   {
    S.L(313);
   }
   try
   {
    S.L(314);
    S.L(a);
    S.L(a);
   }
   finally
   {
    S.L(320);
   }
  }
  catch (E<T[]>)
  {
   try
   {
    S.L(322);
   }
   catch (E<T>)
   {
    a++;
    S.L(a);
   }
  }
  catch (Exception e327)
  {
  }
 }
 for (int i328 = 0; i328 < 2; i328++)
 {
  try
  {
   S.Th<T>(6);
   S.L(332);
  }
  catch (E<T>)
  {
   S.L(334);
   if (S.Off2(a) != 0)
   {
    S.L(336);
    S.L(338);
   }
  }
  S.L(339);
  S.L(342);
 }
 if (!S.On)
 {
  try
  {
  }
  finally
  {
   S.L(343);
  }
 }
 S.L(345);
} }
class C3<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<U>(int a)
{
 S.L(346);
 for (int i347 = 0; i347 < 2; i347++)
 {
  try
  {
   if (S.Rt(7))
   {
    S.Th<T>(4);
    S.L(a);
    S.Th<U>(6);
   }
  }
  catch (E<T> e354)
  {
   S.L(e354.GetType().Name.Length);
   try
   {
    S.L(356);
   }
   catch (F<T, T>)
   {
    S.L(358);
   }
   if (!S.On)
   {
    S.L(a);
   }
  }
  try
  {
   if (S.Off2(a) != 0)
   {
    S.L(362);
   }
   else
   {
    a++;
    S.L(365);
   }
   try
   {
   }
   catch (F<U, string>)
   {
    a++;
    S.L(a);
   }
   catch (E<U[]>)
   {
    S.L(371);
    S.L(a);
    S.L(376);
   }
  }
  finally
  {
   S.L(377);
  }
 }
 S.L(379);
 S.L(381);
 for (int i382 = 0; i382 < 2; i382++)
 {
  try
  {
  }
  catch (F<U, T>) when (S.Off2(a) != 0)
  {
   a++;
   S.Th<T>(3);
  }
  finally
  {
   S.L(387);
  }
  try
  {
   S.Th<U>(4);
   a++;
  }
  catch (E0 e392) when (S.On)
  {
   S.L(e392.GetType().Name.Length);
   S.L(a);
  }
  catch (E<T> e395)
  {
   S.L(e395.GetType().Name.Length);
   S.Th<T>(6);
   S.Th<T>(4);
   S.Th<T>(5);
  }
 }
} }
class C4<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(402);
 for (int i403 = 0; i403 < 2; i403++)
 {
  if (a > 3)
  {
   S.L(a);
  }
  if (S.Off2(a) != 0)
  {
   try
   {
    a++;
   }
   catch (F<T, string> e408)
   {
    S.L(e408.GetType().Name.Length);
    S.L(a);
   }
   try
   {
    S.Th<T>(8);
   }
   catch (E<T[]>)
   {
    S.Th<T>(1);
    S.L(416);
   }
   catch (E<T>)
   {
    S.L(417);
    S.L(420);
   }
   if (S.On)
   {
    S.Th<T>(5);
    a++;
   }
   else
   {
    S.Th<T>(7);
    S.L(428);
   }
  }
 }
 try
 {
  try
  {
   try
   {
    S.L(429);
    S.L(431);
   }
   catch (E0 e433)
   {
    S.L(e433.GetType().Name.Length);
    S.L(434);
    S.Th<T>(5);
    S.L(439);
   }
  }
  catch (E<string> e440)
  {
   S.L(e440.GetType().Name.Length);
   for (int i441 = 0; i441 < 2; i441++)
   {
    a++;
    S.L(444);
    S.L(446);
   }
  }
  try
  {
   S.L(448);
  }
  catch (E<T> e450)
  {
   S.L(e450.GetType().Name.Length);
   S.L(a);
   S.L(a);
   try
   {
    S.Th<T>(7);
    S.L(a);
    S.L(459);
   }
   catch (E<T>)
   {
    a++;
    a++;
    S.L(465);
   }
  }
 }
 catch (E<T> e467)
 {
  S.L(e467.GetType().Name.Length);
  for (int i468 = 0; i468 < 2; i468++)
  {
   try
   {
    S.L(469);
    S.L(472);
    S.L(a);
   }
   catch (E<T>) when (S.On)
   {
    a++;
    S.L(478);
   }
   catch (E<T[]> e479)
   {
    S.L(e479.GetType().Name.Length);
    S.L(480);
    S.L(483);
   }
   catch (E<string>)
   {
    a++;
   }
  }
  S.L(487);
  if (S.On)
  {
   if (a > 2)
   {
    a++;
    S.Th<T>(2);
   }
   S.L(492);
   if (S.Gt(2, 5))
   {
    S.L(494);
    S.L(497);
   }
  }
 }
 S.L(498);
} }
static class C5 { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<T>(int a)
{
 S.L(500);
 try
 {
  if (!S.On)
  {
   try
   {
    S.Th<T>(3);
    a++;
    S.L(505);
   }
   catch (E0)
   {
    S.L(508);
   }
   catch (E<T>)
   {
    S.Th<T>(3);
    S.L(a);
    S.L(513);
   }
  }
 }
 catch (E<T> e515)
 {
  S.L(e515.GetType().Name.Length);
  a++;
  if (S.Off2(a) != 0)
  {
   a++;
   try
   {
    S.L(a);
    S.L(522);
   }
   catch (Exception e524)
   {
    S.L(e524.GetType().Name.Length);
    a++;
    a++;
    a++;
   }
  }
 }
 try
 {
  S.L(532);
  try
  {
   try
   {
    S.L(a);
   }
   catch (E<T[]>)
   {
    S.L(536);
   }
   catch (E<T>) when (S.Off)
   {
    S.L(538);
    S.L(540);
    a++;
   }
   catch (E<T> e543)
   {
   }
  }
  catch (E<T> e544)
  {
   S.L(e544.GetType().Name.Length);
   S.L(546);
   try
   {
    S.L(548);
    S.Th<T>(5);
    S.L(551);
   }
   catch (F<T, string>)
   {
    S.L(a);
    a++;
   }
   finally
   {
    S.L(557);
   }
  }
  try
  {
   if (!S.On)
   {
    S.L(558);
   }
   if (S.Off)
   {
    S.L(560);
    S.Th<T>(7);
    a++;
   }
  }
  catch (Exception)
  {
   try
   {
    S.L(567);
    S.L(568);
   }
   catch (E0)
   {
    S.Th<T>(2);
    S.L(a);
   }
   catch (E<T>)
   {
    S.Th<T>(8);
    a++;
   }
  }
 }
 catch (E<T> e578)
 {
  S.L(e578.GetType().Name.Length);
  try
  {
   try
   {
    S.L(580);
    a++;
   }
   catch (E<T>)
   {
    a++;
    S.L(585);
   }
   catch (Exception e587)
   {
    S.L(e587.GetType().Name.Length);
    a++;
    S.L(590);
   }
   finally
   {
    S.L(592);
   }
  }
  catch (E0 e593)
  {
   S.L(e593.GetType().Name.Length);
   if (S.Off)
   {
    S.L(a);
   }
   for (int i596 = 0; i596 < 2; i596++)
   {
    S.L(597);
   }
   for (int i599 = 0; i599 < 2; i599++)
   {
    S.L(600);
    S.Th<T>(4);
   }
  }
  catch (E<T> e604)
  {
   S.L(e604.GetType().Name.Length);
   try
   {
   }
   catch (F<T, string> e605)
   {
    S.L(e605.GetType().Name.Length);
    S.Th<T>(7);
    a++;
    S.L(a);
   }
   catch (E<T>)
   {
    a++;
   }
   if (S.On)
   {
    a++;
    S.Th<T>(0);
   }
  }
  try
  {
   for (int i618 = 0; i618 < 2; i618++)
   {
    S.L(620);
   }
   S.Th<T>(0);
   if (S.Off)
   {
    S.L(623);
   }
  }
  finally
  {
   S.L(625);
  }
  try
  {
   try
   {
    a++;
   }
   catch (E<T>)
   {
    S.L(a);
    S.Th<T>(1);
   }
   catch (Exception)
   {
   }
  }
  catch (E<T>)
  {
   try
   {
   }
   catch (E0)
   {
    a++;
   }
   catch (E<T> e634)
   {
   }
   finally
   {
    S.L(635);
   }
   try
   {
   }
   catch (F<T, T>)
   {
    S.L(a);
    a++;
   }
   catch (E<T>) when (S.Rt(0))
   {
    S.L(a);
    S.L(a);
    S.L(a);
   }
  }
 }
 try
 {
  if (a > 0)
  {
   a++;
   for (int i648 = 0; i648 < 2; i648++)
   {
    S.L(a);
    a++;
    a++;
   }
  }
  if (S.Off2(a) != 0)
  {
   a++;
   try
   {
    S.L(658);
    S.L(659);
   }
   catch (E<T> e661)
   {
    S.L(e661.GetType().Name.Length);
    S.L(663);
    S.Th<T>(7);
    S.L(a);
   }
   if (S.Gt(4, 5))
   {
    S.L(a);
    S.L(671);
   }
   else
   {
    a++;
    S.L(674);
    S.Th<T>(7);
   }
  }
  try
  {
   try
   {
    S.Th<T>(6);
    S.L(680);
   }
   catch (E<T>)
   {
   }
   catch (E<T[]>)
   {
    a++;
   }
   try
   {
    S.Th<T>(7);
    S.L(a);
    S.L(688);
   }
   catch (E<T> e690)
   {
   }
   catch (E<T[]> e691)
   {
    S.L(e691.GetType().Name.Length);
    S.L(a);
    S.L(695);
   }
   finally
   {
    S.L(696);
   }
   a++;
  }
  catch (E<T>)
  {
   S.L(699);
   for (int i701 = 0; i701 < 2; i701++)
   {
    S.L(702);
   }
  }
 }
 catch (E<T>) when (S.Rt(4))
 {
  S.L(a);
  S.Th<T>(4);
  a++;
 }
 catch (F<T, T>)
 {
  if (!S.On)
  {
   S.L(711);
   for (int i712 = 0; i712 < 2; i712++)
   {
    S.L(714);
    S.L(716);
   }
  }
 }
 catch (E<T[]> e717)
 {
  S.L(e717.GetType().Name.Length);
  S.Th<T>(2);
 }
 try
 {
  try
  {
   S.Th<T>(2);
   S.Th<T>(0);
  }
  finally
  {
   S.L(724);
  }
 }
 finally
 {
  S.L(725);
 }
} }
static class Program { public static bool T; static void Main(string[] args) { T = args.Length > 1; int rounds = args.Length > 0 ? int.Parse(args[0]) : 3;
 for (int r = 0; r < rounds; r++) { S.h = 17; S.n = 0; for (int k = 0; k < 6; k++) {
  try { C0.M<string>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C0.M<Version>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C0.M<int>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C1<string>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C1<Version>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C1<int>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C2.M<string>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C2.M<Version>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C2.M<int>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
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
