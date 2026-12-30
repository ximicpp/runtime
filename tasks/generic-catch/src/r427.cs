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
  S.L(3);
 }
 catch (F<T, string>)
 {
  S.Th<T>(8);
  if (!S.On)
  {
   a++;
  }
  try
  {
  }
  finally
  {
   S.L(8);
  }
 }
 catch (E<T[]>)
 {
  S.L(9);
 }
 catch (E<T>)
 {
  a++;
 }
 if (S.On)
 {
  try
  {
   S.L(14);
   if (a > 3)
   {
    S.L(15);
    S.L(18);
   }
  }
  catch (F<T, T> e19) when (S.Gt(4, 5))
  {
   S.L(e19.GetType().Name.Length);
   if (S.Off)
   {
    S.L(21);
    S.L(23);
    S.L(24);
   }
   else
   {
    S.L(a);
    S.L(29);
    S.L(31);
   }
  }
  catch (Exception) { S.L(32); }
 }
 if (a > 3)
 {
  try
  {
   S.L(33);
  }
  catch (E<T> e35)
  {
   S.L(e35.GetType().Name.Length);
   for (int i36 = 0; i36 < 2; i36++)
   {
    S.L(37);
    S.L(a);
   }
   try
   {
    S.L(a);
   }
   catch (E<T> e43)
   {
    S.L(e43.GetType().Name.Length);
    S.L(45);
    S.L(46);
   }
   if (S.Off)
   {
    S.L(a);
    S.L(51);
   }
  }
  catch (E<string> e52)
  {
   S.L(e52.GetType().Name.Length);
   if (S.Off)
   {
    S.L(a);
    a++;
   }
   else
   {
    a++;
   }
   try
   {
    a++;
   }
   catch (F<T, string>)
   {
    S.Th<T>(0);
    S.L(a);
   }
   finally
   {
    S.L(65);
   }
   for (int i66 = 0; i66 < 2; i66++)
   {
    S.Th<T>(4);
   }
  }
  try
  {
   S.Th<T>(6);
   try
   {
    S.L(71);
   }
   catch (E<T>)
   {
   }
  }
  finally
  {
   S.L(73);
  }
  S.L(74);
 }
 else
 {
  S.L(76);
 }
 S.L(78);
 S.L(80);
 if (S.Gt(0, 5))
 {
  try
  {
   a++;
   S.L(84);
   a++;
  }
  catch (E<T>)
  {
   S.Th<T>(8);
  }
  catch (E<string> e90)
  {
   S.L(e90.GetType().Name.Length);
   a++;
   a++;
  }
 }
 else
 {
  if (a > 2)
  {
   a++;
   S.L(98);
  }
 }
} }
class C1<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(99);
 S.L(a);
 try
 {
  try
  {
   if (S.On)
   {
    S.Th<T>(4);
    a++;
    S.Th<T>(1);
   }
   try
   {
    S.L(109);
    S.L(111);
    a++;
   }
   catch (E<T>)
   {
    a++;
    S.L(a);
   }
   finally
   {
    S.L(118);
   }
  }
  finally
  {
   S.L(119);
  }
 }
 catch (E<T>)
 {
  try
  {
   try
   {
    a++;
    S.L(123);
    a++;
   }
   catch (F<T, string>)
   {
    S.L(a);
    S.Th<T>(5);
   }
   catch (Exception) when (S.Off)
   {
    a++;
   }
   if (S.Off2(a) != 0)
   {
    a++;
    S.L(134);
    a++;
   }
   for (int i138 = 0; i138 < 2; i138++)
   {
    S.Th<T>(5);
    S.L(a);
    S.Th<T>(5);
   }
  }
  catch (E0) when (S.Rt(1))
  {
   if (!S.On)
   {
    S.Th<T>(5);
   }
   S.L(148);
  }
  catch (Exception) { S.L(149); }
  S.Th<T>(4);
 }
 if (S.Off)
 {
  try
  {
   S.L(152);
   a++;
   S.L(a);
  }
  catch (E<T[]> e158)
  {
   S.L(e158.GetType().Name.Length);
   S.L(a);
  }
  S.L(a);
 }
 else
 {
  S.L(163);
  if (S.Gt(1, 5))
  {
   S.Th<T>(7);
   S.Th<T>(8);
  }
 }
 try
 {
  for (int i169 = 0; i169 < 2; i169++)
  {
   S.Th<T>(0);
   S.L(a);
   a++;
  }
  if (S.OffT<T>())
  {
   a++;
   S.Th<T>(8);
   S.Th<T>(3);
  }
  for (int i182 = 0; i182 < 2; i182++)
  {
   a++;
   S.L(a);
   S.Th<T>(2);
  }
 }
 finally
 {
  S.L(189);
 }
 if (!S.On)
 {
  try
  {
   S.L(190);
  }
  catch (E<T>)
  {
  }
  try
  {
   S.L(192);
   S.Th<T>(4);
   S.Th<T>(2);
  }
  catch (E<T> e198) when (S.Off2(a) != 0)
  {
   S.L(e198.GetType().Name.Length);
   S.L(199);
  }
  catch (Exception) { S.L(201); }
 }
 else
 {
  S.L(202);
  if (S.Rt(0))
  {
   S.Th<T>(5);
   a++;
   S.L(a);
  }
  else
  {
   S.L(a);
   S.L(a);
   S.L(215);
  }
  try
  {
   S.L(217);
   S.Th<T>(8);
   S.L(221);
  }
  catch (E<T> e222)
  {
   S.L(e222.GetType().Name.Length);
   a++;
  }
 }
} }
static class C2 { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<T>(int a)
{
 S.L(225);
 if (S.Off2(a) != 0)
 {
  a++;
  if (S.Off)
  {
   try
   {
   }
   catch (E<T> e228)
   {
    S.L(e228.GetType().Name.Length);
    S.L(229);
   }
   catch (E<string>) when (S.Off2(a) != 0)
   {
    S.L(a);
    S.L(234);
   }
   if (S.Gt(3, 5))
   {
    S.Th<T>(2);
    S.L(238);
   }
   if (S.Rt(0))
   {
    S.L(240);
    S.L(241);
    a++;
   }
  }
 }
 try
 {
  S.Th<T>(3);
  S.L(248);
 }
 catch (E<T[]>)
 {
  try
  {
   S.L(249);
  }
  catch (E<T>)
  {
   a++;
   a++;
  }
  catch (E<string>) when (S.Off)
  {
   a++;
   S.L(a);
   S.L(260);
  }
  finally
  {
   S.L(261);
  }
  try
  {
   S.L(a);
   S.L(a);
   S.Th<T>(0);
  }
  catch (Exception e268)
  {
   S.L(e268.GetType().Name.Length);
   S.Th<T>(4);
  }
  finally
  {
   S.L(271);
  }
 }
 catch (E<T> e272)
 {
  S.L(e272.GetType().Name.Length);
  if (S.Rt(5))
  {
   S.Th<T>(1);
   S.Th<T>(7);
  }
  if (a > 0)
  {
   S.L(278);
  }
 }
 if (S.On)
 {
  S.L(280);
  try
  {
   S.L(281);
   a++;
  }
  catch (E<T>)
  {
   S.L(286);
  }
  catch (E<T[]>) when (S.Gt(1, 5))
  {
   S.L(287);
  }
  try
  {
   S.L(290);
  }
  catch (Exception e291)
  {
   S.L(e291.GetType().Name.Length);
   a++;
   S.L(295);
   S.Th<T>(7);
  }
 }
} }
class C3<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<U>(int a)
{
 S.L(298);
 for (int i299 = 0; i299 < 2; i299++)
 {
  try
  {
   S.L(300);
   if (S.Off)
   {
    S.L(302);
    S.Th<U>(7);
   }
   S.Th<T>(8);
  }
  catch (E<T>)
  {
  }
  S.Th<T>(2);
 }
 if (S.Off)
 {
  for (int i310 = 0; i310 < 2; i310++)
  {
   if (a > 3)
   {
    S.L(a);
    S.Th<U>(8);
   }
  }
  if (S.Off)
  {
   try
   {
    a++;
   }
   catch (E<U> e317)
   {
    S.L(e317.GetType().Name.Length);
    S.Th<T>(6);
    S.L(320);
   }
  }
  else
  {
   a++;
  }
 }
 for (int i324 = 0; i324 < 2; i324++)
 {
  a++;
  if (S.Rt(2))
  {
   if (S.Gt(1, 5))
   {
    S.L(a);
    S.L(a);
    S.Th<T>(8);
   }
   else
   {
    S.L(a);
    S.Th<T>(2);
    a++;
   }
   try
   {
    S.L(a);
   }
   catch (E<T[]> e341)
   {
    S.L(e341.GetType().Name.Length);
    S.L(342);
    S.L(345);
   }
   catch (E0) when (S.On)
   {
   }
  }
 }
 if (S.Gt(2, 5))
 {
  if (S.Off)
  {
   S.L(346);
  }
  else
  {
   a++;
   S.L(351);
  }
 }
 try
 {
  try
  {
   S.L(352);
   S.L(355);
   S.L(a);
  }
  catch (E<string>)
  {
  }
 }
 catch (Exception e358)
 {
  S.L(e358.GetType().Name.Length);
  try
  {
   a++;
   a++;
   S.L(a);
  }
  catch (F<U, U>) when (S.Gt(0, 5))
  {
   S.L(a);
   S.L(367);
   S.Th<T>(3);
  }
  catch (Exception) when (S.Gt(0, 5))
  {
   S.L(371);
  }
  catch (Exception) { S.L(373); }
  try
  {
  }
  catch (E<T> e374)
  {
   S.L(e374.GetType().Name.Length);
   S.L(a);
   S.L(377);
   S.L(380);
  }
  finally
  {
   S.L(381);
  }
  if (S.On)
  {
   a++;
   S.L(384);
   a++;
  }
  else
  {
   S.Th<T>(6);
   S.Th<U>(1);
  }
 }
 try
 {
  for (int i392 = 0; i392 < 2; i392++)
  {
   S.Th<U>(5);
   S.Th<T>(8);
  }
  try
  {
   S.L(397);
   S.L(399);
  }
  catch (E<U[]> e401)
  {
   S.L(e401.GetType().Name.Length);
   S.L(a);
  }
 }
 catch (E<string>)
 {
  S.L(a);
 }
 catch (E<U>)
 {
 }
} }
static class C4 { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<T>(int a)
{
 S.L(406);
 try
 {
  try
  {
   if (S.Off)
   {
    S.L(407);
    S.L(410);
    a++;
   }
  }
  catch (E<T>)
  {
   if (S.Gt(3, 5))
   {
    S.L(413);
    a++;
    a++;
   }
   S.L(a);
   S.Th<T>(6);
  }
 }
 catch (F<T, string> e423) when (S.Gt(1, 5))
 {
  S.L(e423.GetType().Name.Length);
  try
  {
   S.L(a);
  }
  finally
  {
   S.L(426);
  }
 }
 catch (E<T>)
 {
  try
  {
   S.Th<T>(5);
   try
   {
    a++;
    S.L(431);
    S.L(433);
   }
   catch (E<T>)
   {
    S.Th<T>(6);
   }
  }
  catch (E<T>)
  {
   try
   {
    S.L(437);
    S.L(a);
    S.Th<T>(8);
   }
   catch (E<T> e443)
   {
    S.L(e443.GetType().Name.Length);
    a++;
    S.Th<T>(4);
   }
   catch (E0 e448)
   {
    S.L(e448.GetType().Name.Length);
    S.L(a);
    S.L(451);
   }
   catch (E<T[]>)
   {
    S.L(454);
    a++;
    S.Th<T>(6);
   }
   finally
   {
    S.L(459);
   }
  }
  for (int i460 = 0; i460 < 2; i460++)
  {
   try
   {
    S.Th<T>(5);
    S.Th<T>(4);
   }
   finally
   {
    S.L(465);
   }
  }
 }
 catch (E0)
 {
  if (!S.On)
  {
   for (int i466 = 0; i466 < 2; i466++)
   {
    a++;
    a++;
   }
  }
 }
 try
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
    S.L(a);
    S.L(a);
    S.L(a);
   }
   catch (E<string>)
   {
    a++;
   }
   finally
   {
    S.L(483);
   }
   a++;
   try
   {
    S.L(487);
    S.L(a);
   }
   catch (F<T, T> e490)
   {
   }
   catch (E<T>)
   {
    S.L(491);
    S.Th<T>(3);
    a++;
   }
  }
  catch (E<T> e497)
  {
   S.L(e497.GetType().Name.Length);
   S.L(498);
   try
   {
   }
   catch (E<T> e500)
   {
    S.L(e500.GetType().Name.Length);
    S.L(501);
    S.L(a);
    S.L(505);
   }
   catch (E<string>) when (S.Off)
   {
    S.Th<T>(7);
   }
   try
   {
    S.L(510);
    S.Th<T>(6);
   }
   finally
   {
    S.L(513);
   }
  }
  catch (E<string>)
  {
   S.Th<T>(7);
   S.Th<T>(4);
   try
   {
    S.L(519);
   }
   catch (E<T[]>) when (S.Gt(4, 5))
   {
   }
   catch (Exception) { S.L(520); }
  }
  try
  {
   try
   {
    S.L(521);
   }
   finally
   {
    S.L(523);
   }
   if (S.Rt(7))
   {
    a++;
   }
   try
   {
    S.L(526);
   }
   catch (F<T, T>)
   {
    S.L(528);
    a++;
    S.L(532);
   }
  }
  catch (E<T[]> e534)
  {
   S.L(e534.GetType().Name.Length);
   try
   {
    S.L(536);
   }
   catch (F<T, T>)
   {
    S.L(538);
   }
   catch (E<T> e539)
   {
    S.L(e539.GetType().Name.Length);
    S.L(541);
   }
   finally
   {
    S.L(542);
   }
  }
  catch (E<T> e543)
  {
   S.L(e543.GetType().Name.Length);
   if (S.On)
   {
    S.Th<T>(1);
    S.L(a);
   }
   try
   {
    S.Th<T>(7);
    S.L(551);
   }
   catch (F<T, T>)
   {
   }
   catch (E<T[]>)
   {
    a++;
   }
   for (int i554 = 0; i554 < 2; i554++)
   {
    S.Th<T>(1);
   }
  }
  finally
  {
   S.L(557);
  }
 }
 finally
 {
  S.L(558);
 }
 if (S.Off)
 {
  for (int i559 = 0; i559 < 2; i559++)
  {
   S.L(561);
   a++;
   S.Th<T>(7);
  }
  if (S.On)
  {
   S.L(a);
  }
  if (S.OffT<T>())
  {
   S.L(a);
  }
 }
 if (!S.On)
 {
  try
  {
  }
  catch (E<T[]>)
  {
   S.L(571);
  }
  catch (E<T> e572)
  {
   S.L(e572.GetType().Name.Length);
   S.L(574);
   a++;
   S.L(a);
  }
  catch (E<string>)
  {
   S.L(579);
  }
  finally
  {
   S.L(581);
  }
  if (S.Off2(a) != 0)
  {
   S.L(a);
  }
  try
  {
   S.L(584);
  }
  catch (E0)
  {
   S.Th<T>(8);
  }
 }
 else
 {
  try
  {
   S.L(a);
   S.L(a);
  }
  catch (E<string> e592)
  {
   S.L(e592.GetType().Name.Length);
   S.Th<T>(5);
   S.Th<T>(5);
  }
  finally
  {
   S.L(597);
  }
 }
 S.L(598);
} }
class C5<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<X>(int a) where X : Exception
{
 S.L(600);
 if (S.Gt(3, 5))
 {
  if (S.Off)
  {
   if (S.Rt(7))
   {
    S.L(a);
    S.L(604);
   }
   try
   {
    S.L(606);
   }
   catch (E<T> e607)
   {
   }
  }
  else
  {
   try
   {
    S.Th<T>(2);
   }
   catch (E<T>)
   {
    S.L(611);
    S.L(613);
    S.Th<T>(6);
   }
   catch (E<T[]>)
   {
    S.L(a);
    S.Th<T>(0);
   }
   finally
   {
    S.L(620);
   }
  }
 }
 if (S.Rt(8))
 {
  if (S.Off)
  {
   try
   {
   }
   catch (E<T>)
   {
    S.L(a);
   }
   catch (E0 e623) when (S.On)
   {
    S.L(e623.GetType().Name.Length);
    S.Th<T>(2);
    a++;
   }
  }
  else
  {
   for (int i628 = 0; i628 < 2; i628++)
   {
    S.L(630);
   }
   try
   {
    a++;
    S.L(633);
   }
   catch (E<T>)
   {
    S.L(636);
    S.L(638);
   }
  }
  try
  {
   for (int i639 = 0; i639 < 2; i639++)
   {
    S.Th<T>(8);
   }
   S.L(642);
  }
  catch (E<T>) when (S.Off2(a) != 0)
  {
   for (int i644 = 0; i644 < 2; i644++)
   {
    S.L(645);
   }
  }
  catch (Exception)
  {
   try
   {
    S.L(647);
    S.L(a);
   }
   catch (X)
   {
    a++;
   }
   if (S.Off2(a) != 0)
   {
    S.L(654);
   }
   if (S.On)
   {
    S.L(a);
    S.L(a);
   }
   else
   {
    S.Th<T>(6);
    S.Th<T>(1);
    S.L(664);
   }
  }
  try
  {
  }
  catch (E<T>)
  {
   if (a > 2)
   {
    S.Th<T>(2);
   }
  }
  catch (E<string> e667)
  {
   S.L(e667.GetType().Name.Length);
   if (!S.On)
   {
    S.L(a);
    S.L(670);
    S.L(a);
   }
   else
   {
    S.L(a);
    S.L(677);
   }
  }
  finally
  {
   S.L(678);
  }
 }
 else
 {
  if (S.Gt(2, 5))
  {
   try
   {
    S.L(a);
   }
   catch (E<T[]> e681)
   {
   }
   catch (E<string>)
   {
    S.L(683);
    S.L(685);
    S.L(686);
   }
  }
 }
 for (int i688 = 0; i688 < 2; i688++)
 {
  S.L(690);
 }
 try
 {
  a++;
  try
  {
   S.L(a);
   S.L(696);
   S.Th<T>(6);
  }
  catch (E<T>)
  {
   a++;
  }
  try
  {
   S.L(a);
  }
  catch (E<T[]>)
  {
   S.L(a);
  }
 }
 catch (E<T> e705)
 {
  S.L(e705.GetType().Name.Length);
  for (int i706 = 0; i706 < 2; i706++)
  {
   S.L(708);
  }
 }
 catch (E<string> e709)
 {
  S.L(e709.GetType().Name.Length);
  try
  {
   S.L(710);
  }
  catch (E<T>)
  {
  }
  try
  {
   S.Th<T>(5);
   a++;
   S.L(a);
  }
  catch (F<T, string>) when (!S.On)
  {
   S.L(718);
   S.L(a);
   a++;
  }
  catch (E<T[]> e724)
  {
   S.L(e724.GetType().Name.Length);
   S.Th<T>(1);
  }
 }
} }
static class Program { public static bool T; static void Main(string[] args) { T = args.Length > 1; int rounds = args.Length > 0 ? int.Parse(args[0]) : 3;
 for (int r = 0; r < rounds; r++) { S.h = 17; S.n = 0; for (int k = 0; k < 6; k++) {
  try { new C0<string>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C0<Version>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C0<int>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C1<string>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C1<Version>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C1<int>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C2.M<string>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C2.M<Version>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C2.M<int>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3<string>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3<Version>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3<int>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4.M<string>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4.M<Version>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4.M<int>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5<string>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5<Version>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5<int>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
 } if (r == 0 || r == rounds - 1) Console.WriteLine(S.h); if (rounds > 3) Thread.Sleep(3); } } }
