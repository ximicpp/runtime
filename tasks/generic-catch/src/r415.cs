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
   S.Th<U>(2);
   try
   {
    a++;
   }
   catch (E<U>)
   {
    S.Th<U>(7);
    S.Th<T>(7);
   }
   try
   {
    S.Th<U>(7);
    a++;
   }
   catch (E0 e14)
   {
    S.L(e14.GetType().Name.Length);
    S.Th<U>(8);
   }
   catch (Exception) when (S.OffT<T>())
   {
    S.L(18);
   }
   catch (E<T[]>)
   {
    S.L(20);
    S.L(21);
   }
  }
  catch (E<U>)
  {
   S.L(23);
   try
   {
    S.L(26);
   }
   catch (E<U[]> e27) when (S.Rt(1))
   {
    S.L(e27.GetType().Name.Length);
    a++;
    S.Th<T>(1);
   }
   catch (Exception) { S.L(32); }
   S.Th<U>(2);
  }
  if (S.OffT<U>())
  {
   if (a > 2)
   {
    S.L(a);
    S.Th<U>(5);
   }
  }
  try
  {
   if (S.On)
   {
    S.Th<T>(3);
   }
   try
   {
    a++;
   }
   catch (F<T, T>)
   {
    a++;
   }
   catch (E<U> e45)
   {
    S.L(e45.GetType().Name.Length);
    a++;
    S.Th<U>(7);
   }
   catch (E<string>)
   {
    S.L(51);
    a++;
    a++;
   }
  }
  catch (F<T, T> e56)
  {
   S.L(e56.GetType().Name.Length);
   try
   {
    S.L(58);
    S.Th<U>(3);
   }
   catch (E<T>)
   {
    a++;
    S.Th<T>(1);
    a++;
   }
   if (a > 0)
   {
    S.L(a);
   }
   else
   {
    S.L(a);
   }
   S.L(72);
  }
 }
 catch (E<U>)
 {
  if (S.Gt(3, 5))
  {
   a++;
  }
  else
  {
   if (!S.On)
   {
    S.L(75);
    S.L(77);
   }
  }
 }
 try
 {
  if (a > 2)
  {
   S.Th<T>(7);
   S.Th<U>(2);
   S.Th<U>(5);
  }
  try
  {
  }
  catch (E<T>)
  {
   a++;
   S.L(87);
   S.L(90);
  }
  catch (E<T[]>) when (S.Gt(0, 5))
  {
   S.L(92);
   S.Th<T>(6);
   S.L(a);
  }
  if (S.Rt(7))
  {
   a++;
   S.L(99);
   S.Th<U>(8);
  }
  else
  {
   a++;
   a++;
  }
 }
 catch (E<U> e107)
 {
  S.L(e107.GetType().Name.Length);
  try
  {
   S.Th<U>(5);
   a++;
  }
  finally
  {
   S.L(112);
  }
  S.L(a);
 }
 a++;
 try
 {
  if (S.On)
  {
   S.Th<U>(2);
  }
  try
  {
   S.L(119);
  }
  catch (E<U>) when (S.OffT<T>())
  {
   S.L(121);
   S.L(124);
  }
  catch (Exception) { S.L(125); }
 }
 catch (E<string> e126)
 {
  S.L(e126.GetType().Name.Length);
  if (!S.On)
  {
   S.Th<T>(8);
   S.L(130);
   a++;
  }
  try
  {
  }
  catch (E<T>)
  {
   S.L(a);
  }
  finally
  {
   S.L(135);
  }
 }
 catch (E<T>) when (S.On)
 {
  S.L(a);
 }
 finally
 {
  S.L(138);
 }
} }
class C1<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(139);
 try
 {
  try
  {
   if (!S.On)
   {
    a++;
    S.L(142);
   }
  }
  catch (E0)
  {
   try
   {
    S.L(144);
    S.L(a);
    S.L(148);
   }
   catch (E<T[]>)
   {
    S.L(a);
    S.L(a);
   }
   try
   {
    S.L(154);
    S.L(157);
   }
   catch (F<T, T>)
   {
   }
  }
  try
  {
   try
   {
    S.L(158);
    a++;
   }
   catch (E<T>)
   {
    S.L(a);
   }
   catch (Exception e164)
   {
    S.L(e164.GetType().Name.Length);
    a++;
    S.L(168);
    S.L(a);
   }
   try
   {
    S.L(a);
    S.L(174);
   }
   catch (E<T>)
   {
    S.L(a);
    S.L(a);
    S.L(179);
   }
  }
  catch (E<T> e181)
  {
   S.L(e181.GetType().Name.Length);
   if (S.Off2(a) != 0)
   {
    S.Th<T>(8);
    S.L(184);
   }
  }
  catch (E0)
  {
   S.L(187);
   if (S.Off)
   {
    a++;
   }
  }
 }
 catch (E<T> e190)
 {
  S.L(e190.GetType().Name.Length);
  try
  {
   for (int i191 = 0; i191 < 2; i191++)
   {
    a++;
   }
   S.Th<T>(3);
  }
  catch (E<T>)
  {
   try
   {
    S.L(197);
   }
   catch (E<T[]>)
   {
    S.Th<T>(8);
   }
   catch (E<T> e200) when (S.Rt(5))
   {
    S.L(e200.GetType().Name.Length);
    S.Th<T>(0);
   }
   catch (E<T>)
   {
    S.L(203);
    S.Th<T>(3);
    S.L(a);
   }
   try
   {
    S.L(210);
    S.L(211);
   }
   catch (F<T, string>)
   {
    S.L(a);
    S.Th<T>(6);
    S.Th<T>(1);
   }
   if (!S.On)
   {
    S.L(220);
    S.L(222);
    S.Th<T>(3);
   }
  }
  S.Th<T>(2);
 }
 if (S.Rt(6))
 {
  try
  {
  }
  catch (F<T, string> e227) when (S.On)
  {
   S.L(e227.GetType().Name.Length);
   a++;
   S.L(231);
   S.L(232);
  }
  catch (E<T>)
  {
   S.L(234);
   S.L(a);
  }
  catch (E<T[]>)
  {
   S.L(238);
   S.L(241);
  }
  if (S.Rt(6))
  {
   S.L(243);
  }
  S.L(244);
 }
 else
 {
  a++;
  try
  {
   S.L(248);
  }
  catch (F<T, T>)
  {
   S.L(250);
  }
 }
} }
class C2<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<U>(int a)
{
 S.L(252);
 try
 {
  S.L(253);
 }
 catch (E<U>)
 {
  if (S.OffT<U>())
  {
   if (S.Off2(a) != 0)
   {
    S.L(255);
    S.Th<T>(5);
   }
   for (int i259 = 0; i259 < 2; i259++)
   {
    S.Th<T>(6);
   }
   for (int i262 = 0; i262 < 2; i262++)
   {
    S.Th<T>(4);
    S.L(a);
   }
  }
  else
  {
   try
   {
   }
   catch (E<U> e267)
   {
    S.L(e267.GetType().Name.Length);
    a++;
    S.L(270);
   }
   catch (E<T[]>)
   {
    S.L(a);
   }
   finally
   {
    S.L(274);
   }
  }
  S.L(275);
 }
 if (S.On)
 {
  try
  {
   a++;
  }
  finally
  {
   S.L(279);
  }
  S.L(a);
  for (int i282 = 0; i282 < 2; i282++)
  {
   S.L(283);
   S.L(a);
  }
 }
} }
class C3<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(287);
 try
 {
  a++;
 }
 finally
 {
  S.L(290);
 }
 a++;
 a++;
 if (S.Off)
 {
  if (S.Rt(1))
  {
   a++;
   S.Th<T>(1);
   S.Th<T>(4);
  }
  else
  {
   S.L(a);
   a++;
  }
  try
  {
   a++;
   S.Th<T>(6);
   S.L(309);
  }
  finally
  {
   S.L(311);
  }
  try
  {
   S.L(a);
   S.L(315);
   S.L(a);
  }
  catch (F<T, T> e318)
  {
   S.L(e318.GetType().Name.Length);
   S.L(a);
   S.Th<T>(2);
   a++;
  }
  catch (E<T>)
  {
   S.Th<T>(8);
  }
  finally
  {
   S.L(327);
  }
 }
 else
 {
  for (int i328 = 0; i328 < 2; i328++)
  {
   S.Th<T>(5);
   S.L(a);
  }
 }
} }
class C4<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(333);
 S.L(334);
 try
 {
  for (int i336 = 0; i336 < 2; i336++)
  {
   try
   {
    S.L(338);
    S.L(339);
   }
   catch (F<T, string> e341) when (S.Gt(3, 5))
   {
    S.L(e341.GetType().Name.Length);
    S.L(342);
    S.L(a);
   }
   catch (F<T, string>) when (S.OffT<T>())
   {
    S.L(346);
    S.L(349);
   }
   catch (Exception) { S.L(350); }
   try
   {
    S.Th<T>(6);
   }
   catch (E<T> e353)
   {
    S.L(e353.GetType().Name.Length);
    a++;
    S.Th<T>(3);
    S.L(359);
   }
   catch (E<T[]>)
   {
    S.L(a);
    a++;
   }
   try
   {
    S.L(365);
   }
   catch (E<T[]>)
   {
    S.L(366);
   }
   catch (E<T> e368)
   {
    S.L(e368.GetType().Name.Length);
    S.Th<T>(5);
    S.L(a);
   }
  }
  try
  {
   S.L(373);
  }
  catch (F<T, T>)
  {
   try
   {
    S.L(375);
   }
   finally
   {
    S.L(377);
   }
   try
   {
   }
   finally
   {
    S.L(378);
   }
  }
  catch (F<T, string>) when (S.Rt(2))
  {
  }
  catch (F<T, string>)
  {
   S.L(380);
   a++;
   try
   {
    S.Th<T>(5);
    S.L(385);
    S.Th<T>(3);
   }
   finally
   {
    S.L(389);
   }
  }
  if (S.Off)
  {
   for (int i390 = 0; i390 < 2; i390++)
   {
    a++;
   }
  }
 }
 catch (F<T, T>)
 {
  S.L(393);
 }
 try
 {
  try
  {
   S.Th<T>(1);
   S.L(a);
   a++;
  }
  catch (E0 e401)
  {
   S.L(e401.GetType().Name.Length);
   S.L(a);
   a++;
   S.L(a);
  }
  catch (E<T[]> e408)
  {
  }
 }
 finally
 {
  S.L(409);
 }
 if (S.Rt(8))
 {
  if (!S.On)
  {
   S.L(410);
   S.L(413);
   S.L(415);
  }
 }
 else
 {
  if (S.OffT<T>())
  {
   a++;
  }
  else
  {
   S.Th<T>(3);
   S.Th<T>(5);
   S.L(a);
  }
  S.L(a);
 }
} }
class C5<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(426);
 try
 {
  for (int i427 = 0; i427 < 2; i427++)
  {
   try
   {
    a++;
   }
   catch (E<T> e430)
   {
    S.L(e430.GetType().Name.Length);
    S.L(a);
    S.L(433);
    a++;
   }
   catch (E<T[]> e437)
   {
    S.L(e437.GetType().Name.Length);
    S.L(a);
   }
   catch (Exception e440)
   {
   }
  }
  try
  {
   for (int i441 = 0; i441 < 2; i441++)
   {
    S.L(442);
    S.L(445);
   }
   try
   {
    S.L(447);
   }
   finally
   {
    S.L(448);
   }
  }
  catch (E<string>)
  {
   if (S.Off2(a) != 0)
   {
    a++;
   }
   else
   {
    S.L(451);
   }
   try
   {
    S.L(453);
    a++;
   }
   catch (F<T, T>) when (a > 2)
   {
    S.L(458);
   }
   catch (E<T>)
   {
    S.L(459);
    S.L(a);
    a++;
   }
   finally
   {
    S.L(465);
   }
  }
  catch (Exception e466)
  {
   S.L(e466.GetType().Name.Length);
   S.L(467);
   try
   {
    S.Th<T>(3);
    a++;
    a++;
   }
   catch (E<T>)
   {
   }
  }
 }
 catch (E<T>) when (S.OffT<T>())
 {
  a++;
  if (S.Rt(5))
  {
   try
   {
    S.Th<T>(3);
   }
   catch (F<T, T> e479)
   {
    S.L(e479.GetType().Name.Length);
    S.L(480);
    S.L(a);
   }
   catch (E<T[]>) when (S.OffT<T>())
   {
    S.L(a);
   }
   catch (E<T>)
   {
    S.L(487);
    S.Th<T>(8);
   }
   if (S.Off)
   {
    S.L(a);
   }
  }
  for (int i492 = 0; i492 < 2; i492++)
  {
   if (S.Gt(2, 5))
   {
    a++;
    S.L(a);
   }
   S.L(498);
   try
   {
    S.L(a);
    a++;
   }
   catch (E<string>)
   {
    S.Th<T>(1);
   }
  }
 }
 catch (E<string> e505)
 {
  S.L(e505.GetType().Name.Length);
  for (int i506 = 0; i506 < 2; i506++)
  {
   try
   {
    a++;
   }
   catch (E<string>)
   {
    S.L(510);
    S.L(512);
    S.L(514);
   }
  }
  try
  {
   try
   {
    S.Th<T>(0);
    S.L(517);
   }
   catch (E<T[]> e519) when (S.Off)
   {
    S.L(e519.GetType().Name.Length);
    S.L(521);
   }
   catch (E<T>)
   {
    S.L(523);
    S.L(a);
   }
  }
  catch (E<T> e526)
  {
   S.L(e526.GetType().Name.Length);
   try
   {
    a++;
    S.Th<T>(0);
   }
   catch (E<T>) when (S.Rt(7))
   {
    a++;
   }
   catch (Exception) { S.L(533); }
   for (int i534 = 0; i534 < 2; i534++)
   {
    S.L(a);
    S.Th<T>(8);
   }
  }
 }
 a++;
 try
 {
  try
  {
   try
   {
    S.L(541);
    S.L(a);
    S.L(545);
   }
   catch (F<T, T> e547)
   {
    S.L(e547.GetType().Name.Length);
    S.Th<T>(3);
   }
  }
  catch (E<string>) when (S.Off2(a) != 0)
  {
   try
   {
    S.L(550);
   }
   catch (F<T, T>)
   {
    a++;
    S.L(554);
   }
   catch (E<T> e556)
   {
    S.L(e556.GetType().Name.Length);
    S.Th<T>(2);
    S.L(a);
   }
   finally
   {
    S.L(561);
   }
   if (S.OffT<T>())
   {
    S.L(a);
    S.L(565);
    S.L(567);
   }
   try
   {
    S.L(a);
    S.L(a);
    S.L(a);
   }
   catch (F<T, string> e574)
   {
    S.L(e574.GetType().Name.Length);
    S.L(575);
   }
  }
  catch (Exception) { S.L(577); }
  S.L(579);
 }
 catch (E<string>) when (S.On)
 {
 }
 catch (E<T>)
 {
  if (S.Off)
  {
   if (S.Off)
   {
    S.Th<T>(6);
    S.L(a);
   }
  }
  else
  {
   if (S.Off2(a) != 0)
   {
    S.Th<T>(8);
    S.Th<T>(7);
    a++;
   }
   try
   {
   }
   catch (F<T, T>)
   {
    a++;
    S.L(a);
    S.L(594);
   }
   catch (E<T>)
   {
    S.L(596);
    S.L(599);
   }
   try
   {
    S.L(a);
    S.Th<T>(1);
    S.L(604);
   }
   catch (E<T> e606)
   {
    S.L(e606.GetType().Name.Length);
    S.L(607);
   }
   catch (E<string>)
   {
    S.L(610);
    S.L(612);
   }
  }
  try
  {
   try
   {
    S.L(614);
    S.L(616);
   }
   catch (F<T, string> e617) when (S.Rt(8))
   {
    S.L(e617.GetType().Name.Length);
    S.Th<T>(1);
    S.Th<T>(4);
    a++;
   }
   catch (E<T[]> e624) when (S.Gt(1, 5))
   {
    S.L(e624.GetType().Name.Length);
    a++;
    S.Th<T>(2);
    S.L(630);
   }
   catch (Exception) { S.L(631); }
   try
   {
    a++;
    S.L(a);
   }
   catch (E<T[]>)
   {
    S.L(637);
    S.L(a);
    S.L(640);
   }
  }
  catch (E<T>)
  {
   try
   {
    S.L(a);
    S.L(645);
    S.L(647);
   }
   catch (F<T, T>)
   {
    S.Th<T>(8);
    S.L(651);
    S.Th<T>(2);
   }
   catch (E<T[]>) when (S.On)
   {
    S.L(655);
    S.Th<T>(5);
   }
   catch (E<T>)
   {
    S.L(a);
    S.Th<T>(2);
   }
   if (S.Rt(8))
   {
    S.L(a);
    S.L(a);
   }
  }
 }
 finally
 {
  S.L(666);
 }
 a++;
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
  try { new C3<string>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C3<Version>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C3<int>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C4<string>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C4<Version>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C4<int>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C5<string>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C5<Version>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C5<int>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
 } if (r == 0 || r == rounds - 1) Console.WriteLine(S.h); if (rounds > 3) Thread.Sleep(3); } } }
