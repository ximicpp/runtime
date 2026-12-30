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
 S.L(3);
 if (S.Off)
 {
  for (int i4 = 0; i4 < 2; i4++)
  {
   a++;
   S.L(7);
  }
  if (S.Off)
  {
   S.L(9);
   S.L(12);
  }
  else
  {
   a++;
   S.L(a);
  }
 }
 else
 {
  if (S.Off)
  {
   S.L(a);
  }
  else
  {
   S.Th<T>(6);
  }
  if (S.Rt(6))
  {
   a++;
  }
 }
} }
class C1<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(23);
 try
 {
  try
  {
   a++;
  }
  catch (E<T> e26) when (S.Gt(3, 5))
  {
   S.L(e26.GetType().Name.Length);
   for (int i27 = 0; i27 < 2; i27++)
   {
    S.L(a);
    S.L(30);
    S.L(a);
   }
  }
  catch (E<T>)
  {
   if (S.Rt(4))
   {
    S.L(34);
    a++;
   }
   else
   {
    S.L(39);
    S.L(40);
   }
  }
  catch (Exception)
  {
   try
   {
   }
   catch (E<T>)
   {
    S.L(42);
    S.L(44);
    S.L(47);
   }
   a++;
  }
  try
  {
   S.L(50);
   try
   {
   }
   catch (F<T, T>)
   {
    S.Th<T>(4);
    a++;
   }
   catch (E<T>) when (S.OffT<T>())
   {
    S.Th<T>(2);
    S.Th<T>(4);
    S.L(61);
   }
   if (S.Rt(7))
   {
    S.L(62);
    S.L(64);
    S.L(67);
   }
  }
  catch (E<T> e68)
  {
   S.L(e68.GetType().Name.Length);
   if (!S.On)
   {
    S.Th<T>(5);
    S.L(71);
    S.L(73);
   }
   try
   {
    S.Th<T>(8);
   }
   catch (E<T[]>) when (S.Off)
   {
    S.L(77);
   }
   catch (Exception) { S.L(79); }
  }
  catch (E0)
  {
   try
   {
    S.L(81);
    S.L(82);
    S.L(a);
   }
   catch (E<T>)
   {
   }
   catch (E<T[]>)
   {
    a++;
    a++;
   }
  }
  finally
  {
   S.L(90);
  }
  try
  {
   try
   {
    S.L(a);
    S.Th<T>(3);
   }
   catch (E<T>)
   {
    S.L(96);
   }
   for (int i97 = 0; i97 < 2; i97++)
   {
    S.L(a);
    a++;
    S.L(103);
   }
   if (a > 3)
   {
    S.L(104);
    S.L(106);
   }
  }
  catch (E<T> e108)
  {
   S.L(e108.GetType().Name.Length);
   try
   {
    S.L(110);
    a++;
   }
   catch (E<T> e113) when (S.OffT<T>())
   {
    S.L(e113.GetType().Name.Length);
    S.L(114);
    S.L(116);
    S.L(a);
   }
   catch (Exception) { S.L(120); }
   try
   {
    S.L(122);
    S.L(a);
   }
   catch (F<T, string>)
   {
    S.Th<T>(3);
    S.L(a);
    S.L(a);
   }
   catch (E<T>)
   {
    S.L(132);
    a++;
    S.L(135);
   }
  }
 }
 catch (E<T> e137) when (S.Off)
 {
  S.L(e137.GetType().Name.Length);
  S.Th<T>(4);
  if (S.Off)
  {
   try
   {
    S.L(141);
    S.L(143);
   }
   catch (F<T, T>)
   {
   }
   catch (E<T>)
   {
    S.L(144);
   }
   catch (E0)
   {
    S.L(146);
    S.Th<T>(5);
    S.L(151);
   }
   finally
   {
    S.L(152);
   }
   S.L(154);
   try
   {
    a++;
   }
   catch (E<T>)
   {
    S.L(158);
   }
   finally
   {
    S.L(159);
   }
  }
  else
  {
   if (S.Off2(a) != 0)
   {
    a++;
    a++;
   }
   else
   {
    S.L(165);
    S.Th<T>(5);
    S.L(168);
   }
  }
 }
 catch (Exception) { S.L(170); }
 S.Th<T>(4);
 a++;
 S.L(176);
} }
class C2<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<X>(int a) where X : Exception
{
 S.L(177);
 try
 {
  if (S.Rt(2))
  {
   try
   {
    S.L(179);
    S.L(181);
   }
   catch (E<T[]>)
   {
    S.Th<T>(2);
    S.L(185);
   }
  }
 }
 catch (Exception)
 {
  try
  {
   S.L(187);
   S.Th<T>(0);
   if (S.Gt(3, 5))
   {
    S.L(a);
    S.Th<T>(0);
   }
  }
  catch (E<T>)
  {
   try
   {
    S.L(195);
    S.L(a);
   }
   catch (E<T[]>)
   {
    S.L(a);
    S.Th<T>(3);
    S.L(a);
   }
   catch (E<string>)
   {
    S.Th<T>(6);
   }
   catch (E<T>) when (!S.On)
   {
    S.L(207);
    S.Th<T>(5);
    S.L(210);
   }
   for (int i212 = 0; i212 < 2; i212++)
   {
    S.Th<T>(6);
    S.L(216);
    S.L(218);
   }
  }
  S.L(a);
  a++;
 }
 try
 {
  try
  {
   try
   {
    S.L(224);
    S.L(a);
   }
   catch (X)
   {
    S.L(228);
    S.L(229);
    S.L(232);
   }
  }
  catch (E<T[]>)
  {
   if (S.OffT<T>())
   {
    S.L(a);
   }
   else
   {
    S.Th<T>(5);
    S.L(238);
   }
   try
   {
   }
   catch (X) when (S.On)
   {
    a++;
    S.L(241);
    S.L(244);
   }
   catch (Exception) { S.L(245); }
  }
 }
 catch (E0 e246) when (S.Off)
 {
  S.L(e246.GetType().Name.Length);
  try
  {
   try
   {
    S.Th<T>(6);
    S.L(a);
    S.L(251);
   }
   catch (E<T> e253)
   {
    S.L(e253.GetType().Name.Length);
    S.Th<T>(0);
    S.Th<T>(1);
    a++;
   }
  }
  catch (F<T, string> e260) when (S.Rt(1))
  {
   S.L(e260.GetType().Name.Length);
   if (S.OffT<T>())
   {
    a++;
    S.Th<T>(2);
   }
   S.L(a);
  }
  catch (Exception) { S.L(267); }
 }
 catch (E<T[]>) when (S.Off2(a) != 0)
 {
  try
  {
   try
   {
    S.L(a);
    S.Th<T>(1);
    S.Th<T>(7);
   }
   catch (X)
   {
    S.L(275);
    S.L(276);
    S.L(278);
   }
   catch (E<T> e280) when (S.OffT<T>())
   {
    S.L(e280.GetType().Name.Length);
    S.L(281);
   }
   try
   {
    a++;
    a++;
   }
   catch (F<T, string> e287)
   {
   }
   catch (E<string>) when (S.On)
   {
    S.L(289);
   }
   catch (E<T>) when (S.On)
   {
    a++;
    a++;
    S.Th<T>(2);
   }
   try
   {
    S.L(296);
    S.L(298);
   }
   catch (F<T, T> e300)
   {
    S.L(e300.GetType().Name.Length);
    S.L(301);
   }
   catch (Exception)
   {
    S.Th<T>(8);
    a++;
    S.L(308);
   }
  }
  catch (E<T[]>)
  {
   a++;
  }
  catch (Exception)
  {
  }
  finally
  {
   S.L(311);
  }
 }
 finally
 {
  S.L(312);
 }
 for (int i313 = 0; i313 < 2; i313++)
 {
  try
  {
   if (!S.On)
   {
    S.Th<T>(4);
    S.Th<T>(7);
   }
   a++;
  }
  catch (E<T> e320) when (S.Gt(0, 5))
  {
   S.L(e320.GetType().Name.Length);
   S.L(322);
  }
  catch (E<T[]> e323)
  {
   S.L(e323.GetType().Name.Length);
   if (S.OffT<T>())
   {
    S.L(325);
    S.L(326);
   }
  }
  if (S.Gt(1, 5))
  {
   if (S.Gt(0, 5))
   {
    S.L(328);
    S.Th<T>(5);
   }
   else
   {
    S.L(332);
    S.L(a);
    S.L(a);
   }
  }
 }
 S.L(338);
 S.L(341);
} }
class C3<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<X>(int a) where X : Exception
{
 S.L(342);
 try
 {
  try
  {
  }
  catch (E<T>)
  {
   S.L(a);
   if (S.On)
   {
    S.Th<T>(2);
   }
   else
   {
    a++;
   }
   if (S.Rt(3))
   {
    S.Th<T>(4);
    S.L(352);
    S.L(354);
   }
   else
   {
    S.L(356);
   }
  }
 }
 catch (X) when (a > 0)
 {
  if (!S.On)
  {
   try
   {
    S.L(357);
    S.L(359);
    S.Th<T>(4);
   }
   catch (X e363)
   {
   }
   catch (E<T>) when (S.Gt(3, 5))
   {
   }
   catch (F<T, string> e364) when (a > 1)
   {
    S.L(e364.GetType().Name.Length);
    S.L(366);
    S.Th<T>(2);
    S.L(a);
   }
   try
   {
    S.L(371);
   }
   catch (F<T, T>) when (S.Rt(1))
   {
    S.L(373);
    a++;
   }
   catch (F<T, T>)
   {
    a++;
    S.L(380);
   }
   for (int i381 = 0; i381 < 2; i381++)
   {
    S.Th<T>(3);
   }
  }
  try
  {
   try
   {
    S.L(384);
   }
   catch (E<T>)
   {
    S.Th<T>(8);
    S.L(389);
    S.L(391);
   }
   for (int i392 = 0; i392 < 2; i392++)
   {
    S.Th<T>(6);
    S.L(395);
   }
  }
  catch (F<T, string> e397) when (S.Gt(0, 5))
  {
   S.L(e397.GetType().Name.Length);
   for (int i398 = 0; i398 < 2; i398++)
   {
    S.L(400);
    S.Th<T>(5);
   }
   S.L(404);
   try
   {
    S.L(a);
    S.L(407);
    S.L(410);
   }
   finally
   {
    S.L(411);
   }
  }
  catch (Exception) { S.L(412); }
  if (a > 1)
  {
   try
   {
    S.L(a);
   }
   catch (E<T>)
   {
    S.L(a);
    S.L(418);
    S.L(419);
   }
  }
 }
 catch (E<T>)
 {
  try
  {
   S.L(422);
   try
   {
    S.L(a);
    S.L(a);
   }
   catch (F<T, T> e427)
   {
    S.L(e427.GetType().Name.Length);
    S.L(429);
   }
   catch (Exception)
   {
    S.L(430);
    S.L(433);
   }
  }
  catch (F<T, T>) when (a > 3)
  {
   if (S.Gt(4, 5))
   {
    S.Th<T>(7);
    S.L(a);
    S.Th<T>(6);
   }
  }
  catch (X e440)
  {
   S.L(e440.GetType().Name.Length);
   S.L(441);
  }
  try
  {
   S.L(a);
   if (S.Gt(4, 5))
   {
    S.L(445);
   }
  }
  catch (E0)
  {
   for (int i447 = 0; i447 < 2; i447++)
   {
    a++;
   }
  }
  catch (Exception e450)
  {
  }
 }
 S.L(451);
} }
class C4<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<U>(int a)
{
 S.L(453);
 S.L(a);
 a++;
} }
class C5<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<X>(int a) where X : Exception
{
 S.L(458);
 if (a > 0)
 {
  try
  {
   if (a > 2)
   {
    S.Th<T>(3);
   }
   else
   {
    a++;
    S.L(464);
    a++;
   }
   for (int i467 = 0; i467 < 2; i467++)
   {
    S.L(468);
   }
  }
  catch (E0) when (S.Off)
  {
   S.L(470);
   try
   {
    a++;
   }
   catch (E<T>) when (a > 2)
   {
    S.L(474);
    a++;
   }
   catch (X e478)
   {
   }
  }
  catch (E<T> e479)
  {
   S.L(e479.GetType().Name.Length);
   if (S.Rt(8))
   {
    S.Th<T>(3);
   }
   else
   {
    S.Th<T>(1);
    S.L(485);
    S.L(487);
   }
  }
 }
 try
 {
  try
  {
   for (int i488 = 0; i488 < 2; i488++)
   {
    a++;
   }
   for (int i491 = 0; i491 < 2; i491++)
   {
    S.Th<T>(3);
   }
  }
  catch (E<string>)
  {
   try
   {
    S.Th<T>(3);
    S.L(497);
    S.L(498);
   }
   catch (E<T> e500)
   {
   }
   catch (E<string>)
   {
    S.L(501);
   }
   if (a > 2)
   {
    S.Th<T>(2);
    a++;
    S.L(a);
   }
   try
   {
    S.L(510);
    a++;
    S.L(514);
   }
   catch (X e515)
   {
    S.L(e515.GetType().Name.Length);
    S.Th<T>(5);
    S.L(518);
   }
   catch (E<T> e520)
   {
    S.L(e520.GetType().Name.Length);
    S.L(a);
   }
   finally
   {
    S.L(523);
   }
  }
  catch (E<T> e524)
  {
   S.L(e524.GetType().Name.Length);
   for (int i525 = 0; i525 < 2; i525++)
   {
    S.Th<T>(8);
    S.Th<T>(8);
   }
   try
   {
    S.Th<T>(3);
   }
   catch (F<T, string> e532) when (S.Off)
   {
    S.L(e532.GetType().Name.Length);
    a++;
    S.L(a);
    S.L(538);
   }
   catch (E<string> e539)
   {
    S.L(e539.GetType().Name.Length);
    S.Th<T>(7);
    S.L(543);
    S.L(545);
   }
  }
  finally
  {
   S.L(546);
  }
  S.L(548);
  if (S.On)
  {
   S.L(549);
   if (S.Off)
   {
    S.L(a);
    S.L(a);
    S.L(556);
   }
  }
  else
  {
   a++;
  }
 }
 catch (E<T[]>)
 {
  try
  {
   if (S.Off)
   {
    S.L(a);
    S.Th<T>(5);
    a++;
   }
  }
  catch (E0)
  {
   try
   {
    a++;
    a++;
   }
   catch (Exception e569)
   {
    S.L(e569.GetType().Name.Length);
    S.L(a);
    S.L(573);
   }
   S.Th<T>(2);
   try
   {
    S.L(a);
    S.Th<T>(2);
   }
   catch (E<T>) when (S.Rt(7))
   {
    S.L(580);
    S.Th<T>(6);
    a++;
   }
   finally
   {
    S.L(586);
   }
  }
  catch (F<T, T> e587)
  {
   S.L(e587.GetType().Name.Length);
   for (int i588 = 0; i588 < 2; i588++)
   {
    a++;
    S.Th<T>(6);
    S.L(a);
   }
  }
  a++;
  if (a > 3)
  {
   if (S.OffT<T>())
   {
    S.Th<T>(4);
    S.L(a);
   }
   try
   {
    a++;
    S.L(a);
    a++;
   }
   catch (X) when (S.Rt(4))
   {
    a++;
   }
   catch (F<T, T>)
   {
    S.L(a);
    a++;
   }
   finally
   {
    S.L(613);
   }
   for (int i614 = 0; i614 < 2; i614++)
   {
    S.L(616);
    a++;
   }
  }
 }
 catch (E<T>)
 {
  a++;
 }
 finally
 {
  S.L(621);
 }
 S.L(622);
 if (S.Rt(7))
 {
  S.L(625);
  a++;
  if (S.Off)
  {
   a++;
  }
 }
 S.L(631);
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
  try { C3<string>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3<Version>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3<int>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4<string>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4<Version>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4<int>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5<string>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5<Version>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5<int>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
 } if (r == 0 || r == rounds - 1) Console.WriteLine(S.h); if (rounds > 3) Thread.Sleep(3); } } }
