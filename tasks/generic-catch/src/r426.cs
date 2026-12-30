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
  try
  {
   try
   {
    a++;
    S.L(4);
   }
   catch (Exception)
   {
    S.Th<T>(5);
   }
   try
   {
    a++;
    S.L(10);
    S.L(12);
   }
   catch (E0) when (S.OffT<T>())
   {
    S.L(14);
   }
   catch (E<T>) when (S.Gt(1, 5))
   {
    S.Th<T>(6);
    S.Th<T>(2);
   }
   catch (Exception) { S.L(20); }
  }
  catch (E<T[]>)
  {
   try
   {
    S.L(21);
    S.Th<T>(8);
    a++;
   }
   catch (F<T, string>)
   {
    S.L(28);
   }
   catch (E<T> e29)
   {
   }
  }
  catch (E<T>)
  {
   try
   {
    S.Th<T>(2);
   }
   catch (E<T> e32)
   {
    S.L(e32.GetType().Name.Length);
    S.Th<T>(8);
    S.L(36);
    S.Th<T>(6);
   }
   try
   {
    a++;
    a++;
   }
   catch (E<T> e43) when (S.Off)
   {
   }
   catch (Exception) { S.L(44); }
  }
 }
 catch (E<T>)
 {
  try
  {
   if (S.Gt(3, 5))
   {
    a++;
    S.L(47);
   }
   else
   {
    a++;
    S.Th<T>(8);
   }
   try
   {
    S.Th<T>(6);
   }
   catch (F<T, string>)
   {
    S.Th<T>(7);
   }
   catch (E0)
   {
    S.L(58);
   }
   catch (F<T, T>)
   {
    S.L(60);
   }
  }
  catch (E<T>) when (S.Off2(a) != 0)
  {
   S.L(61);
   if (S.Rt(3))
   {
    S.L(64);
    S.L(a);
    S.L(67);
   }
   a++;
  }
  catch (Exception) { S.L(71); }
  try
  {
   if (S.Gt(0, 5))
   {
    S.L(a);
   }
   for (int i74 = 0; i74 < 2; i74++)
   {
    S.L(a);
    S.Th<T>(4);
    S.L(a);
   }
  }
  catch (Exception e81)
  {
   S.L(e81.GetType().Name.Length);
   try
   {
    S.Th<T>(5);
    S.L(84);
   }
   catch (E0 e86)
   {
    S.L(e86.GetType().Name.Length);
    S.Th<T>(7);
    a++;
    S.L(92);
   }
   a++;
  }
 }
 S.L(a);
 for (int i97 = 0; i97 < 2; i97++)
 {
  S.Th<T>(5);
  try
  {
   S.L(100);
   a++;
   a++;
  }
  catch (E<string>)
  {
   S.L(a);
  }
 }
} }
class C1<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(108);
 for (int i109 = 0; i109 < 2; i109++)
 {
  S.Th<T>(8);
  if (S.Off)
  {
   S.L(a);
   S.L(115);
  }
  if (S.Off2(a) != 0)
  {
   if (S.On)
   {
    S.L(a);
    a++;
    a++;
   }
  }
 }
 try
 {
 }
 finally
 {
  S.L(122);
 }
 S.L(123);
} }
class C2<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<X>(int a) where X : Exception
{
 S.L(125);
 S.Th<T>(0);
 if (S.Off)
 {
  try
  {
  }
  catch (X)
  {
   try
   {
    S.L(128);
    S.Th<T>(5);
   }
   catch (F<T, string>)
   {
    S.L(a);
   }
   catch (E<T>)
   {
   }
   catch (X)
   {
    S.L(134);
    S.L(136);
   }
   try
   {
    a++;
   }
   catch (E0) when (S.Off2(a) != 0)
   {
    S.L(141);
    S.L(142);
   }
   catch (F<T, string> e144) when (S.Rt(3))
   {
    S.L(e144.GetType().Name.Length);
    S.Th<T>(4);
    S.L(147);
   }
   catch (E<T>) when (S.Rt(7))
   {
    S.L(150);
    S.Th<T>(7);
   }
   finally
   {
    S.L(153);
   }
   S.L(a);
  }
 }
 else
 {
  if (a > 3)
  {
   try
   {
   }
   catch (F<T, T> e156)
   {
    S.L(e156.GetType().Name.Length);
    S.L(158);
    S.L(159);
   }
   catch (E<T> e161) when (S.On)
   {
    S.L(e161.GetType().Name.Length);
    S.L(a);
   }
   catch (E<string>)
   {
    S.L(164);
    a++;
    S.L(168);
   }
   try
   {
    S.L(171);
    S.L(a);
    S.L(175);
   }
   catch (E<string> e176)
   {
   }
   catch (E<T[]> e177)
   {
    S.L(e177.GetType().Name.Length);
    a++;
   }
  }
  try
  {
   if (S.Gt(3, 5))
   {
    S.L(a);
    a++;
   }
   else
   {
    S.L(184);
    S.L(187);
   }
   try
   {
    a++;
    S.L(191);
    S.L(a);
   }
   catch (E<T[]>)
   {
    S.L(195);
    a++;
   }
   catch (E<T> e198) when (S.Off)
   {
    S.L(e198.GetType().Name.Length);
    S.L(200);
    S.Th<T>(0);
    S.L(a);
   }
   finally
   {
    S.L(205);
   }
  }
  catch (X)
  {
   try
   {
    S.L(207);
    S.L(209);
   }
   catch (E<T[]>)
   {
    S.L(a);
   }
   catch (E<T>)
   {
    S.Th<T>(2);
    S.L(a);
   }
   if (S.Rt(3))
   {
    S.L(a);
    S.L(a);
    S.Th<T>(1);
   }
  }
  catch (Exception e222)
  {
   S.L(e222.GetType().Name.Length);
   S.Th<T>(4);
  }
  finally
  {
   S.L(225);
  }
  S.L(227);
 }
 if (S.Gt(1, 5))
 {
  if (S.Rt(4))
  {
   if (S.Gt(3, 5))
   {
    a++;
    S.L(a);
    S.L(232);
   }
  }
  try
  {
   if (S.Off)
   {
    S.L(a);
   }
  }
  catch (F<T, string> e236)
  {
   S.L(e236.GetType().Name.Length);
   S.Th<T>(7);
   try
   {
    S.L(239);
    S.Th<T>(7);
    S.L(244);
   }
   catch (E<T>)
   {
    a++;
    S.L(a);
    S.L(250);
   }
   catch (E0) when (S.Off)
   {
   }
  }
  catch (X e251)
  {
   S.L(e251.GetType().Name.Length);
   try
   {
    S.L(252);
   }
   catch (F<T, T> e254)
   {
    S.L(e254.GetType().Name.Length);
    S.L(255);
   }
  }
  catch (E<T> e257)
  {
   S.L(e257.GetType().Name.Length);
   try
   {
    S.Th<T>(5);
    S.L(a);
    S.L(262);
   }
   catch (E<T[]>)
   {
    S.L(a);
    S.L(267);
    S.Th<T>(4);
   }
   catch (E0 e270)
   {
    S.L(e270.GetType().Name.Length);
    a++;
   }
   S.L(274);
   if (S.Off)
   {
    S.L(a);
    S.L(a);
    S.L(280);
   }
   else
   {
    S.L(281);
   }
  }
  if (S.Rt(1))
  {
   S.L(283);
   try
   {
    S.L(a);
    S.L(a);
    S.L(290);
   }
   catch (E<T>)
   {
    S.Th<T>(7);
    S.Th<T>(5);
   }
   catch (X)
   {
    S.Th<T>(5);
    S.L(a);
    S.L(299);
   }
   S.L(301);
  }
  else
  {
   S.L(304);
  }
 }
 S.L(305);
 if (S.Gt(2, 5))
 {
  try
  {
   S.L(307);
   a++;
  }
  catch (E<T>)
  {
  }
  finally
  {
   S.L(311);
  }
 }
 else
 {
  for (int i312 = 0; i312 < 2; i312++)
  {
   S.L(a);
   S.Th<T>(3);
   S.Th<T>(2);
  }
  if (S.Gt(1, 5))
  {
   S.L(319);
   S.L(321);
  }
  else
  {
   S.Th<T>(7);
   S.L(325);
   a++;
  }
 }
} }
static class C3 { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<T>(int a)
{
 S.L(329);
 if (!S.On)
 {
  S.Th<T>(8);
  if (S.Off2(a) != 0)
  {
   try
   {
    S.L(a);
   }
   catch (E<T> e334)
   {
    S.L(e334.GetType().Name.Length);
    S.L(a);
    S.L(337);
   }
   finally
   {
    S.L(339);
   }
  }
 }
 try
 {
  for (int i340 = 0; i340 < 2; i340++)
  {
   try
   {
    a++;
    S.L(343);
    S.L(a);
   }
   catch (F<T, T>) when (S.Off)
   {
    S.L(a);
    S.Th<T>(2);
    S.L(352);
   }
   catch (E<T>) when (a > 3)
   {
    S.L(353);
    S.L(355);
    S.L(357);
   }
   catch (Exception) { S.L(359); }
   try
   {
    S.Th<T>(5);
    S.L(363);
   }
   catch (E<T> e364)
   {
    S.L(e364.GetType().Name.Length);
    S.L(365);
    S.L(a);
   }
  }
 }
 catch (E<T> e369)
 {
  S.L(e369.GetType().Name.Length);
  S.L(370);
  for (int i372 = 0; i372 < 2; i372++)
  {
   try
   {
    S.L(374);
    S.L(375);
   }
   finally
   {
    S.L(377);
   }
  }
 }
 catch (E0)
 {
  try
  {
   try
   {
    S.L(378);
    a++;
    a++;
   }
   catch (E<T> e384)
   {
   }
  }
  catch (Exception) when (S.OffT<T>())
  {
   if (S.Gt(3, 5))
   {
    S.Th<T>(7);
   }
   if (a > 2)
   {
    S.Th<T>(6);
    S.L(390);
    S.L(a);
   }
  }
  catch (E<string> e393)
  {
   S.L(e393.GetType().Name.Length);
   if (S.Gt(3, 5))
   {
    S.L(a);
    S.L(396);
    S.Th<T>(5);
   }
   else
   {
    S.L(400);
   }
   try
   {
    a++;
    S.L(404);
    S.L(a);
   }
   catch (E<T[]> e408)
   {
    S.L(e408.GetType().Name.Length);
    S.L(409);
   }
   catch (E<T>)
   {
    S.L(412);
   }
   try
   {
    S.L(414);
    S.Th<T>(3);
   }
   catch (F<T, string>)
   {
    a++;
    S.L(a);
    a++;
   }
   catch (E<T> e423)
   {
    S.L(e423.GetType().Name.Length);
    S.L(a);
   }
  }
 }
 S.Th<T>(8);
 try
 {
  try
  {
   S.L(429);
  }
  catch (E<T> e430)
  {
  }
 }
 catch (E<T>) when (S.Rt(3))
 {
  S.L(431);
  for (int i433 = 0; i433 < 2; i433++)
  {
   a++;
  }
 }
 finally
 {
  S.L(436);
 }
} }
class C4<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<X>(int a) where X : Exception
{
 S.L(437);
 a++;
 if (S.Off)
 {
  a++;
  if (S.Off2(a) != 0)
  {
   try
   {
    S.Th<T>(4);
   }
   catch (E<T>)
   {
    a++;
    a++;
    S.L(448);
   }
   try
   {
    S.Th<T>(0);
    a++;
    S.L(454);
   }
   catch (E<T>)
   {
    a++;
   }
   if (S.Gt(1, 5))
   {
    S.L(458);
   }
   else
   {
    a++;
    S.L(462);
   }
  }
  S.L(464);
 }
 if (S.On)
 {
  try
  {
   S.L(466);
  }
  finally
  {
   S.L(468);
  }
  if (S.Gt(2, 5))
  {
   S.L(470);
  }
 }
} }
class C5<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(471);
 S.L(a);
 try
 {
  if (!S.On)
  {
   try
   {
    S.L(a);
    S.Th<T>(0);
   }
   catch (F<T, T> e478)
   {
    S.L(e478.GetType().Name.Length);
    S.L(a);
   }
   a++;
  }
  try
  {
   if (S.Off2(a) != 0)
   {
    S.L(483);
    S.L(a);
   }
  }
  finally
  {
   S.L(487);
  }
 }
 finally
 {
  S.L(488);
 }
 for (int i489 = 0; i489 < 2; i489++)
 {
  try
  {
   if (S.Off)
   {
    S.L(490);
   }
   else
   {
    a++;
   }
   try
   {
    S.L(495);
    S.L(496);
    S.L(498);
   }
   catch (Exception e500)
   {
    S.L(e500.GetType().Name.Length);
    S.L(a);
    S.L(503);
   }
   finally
   {
    S.L(505);
   }
  }
  catch (F<T, T>)
  {
  }
  catch (E<T> e506) when (S.Gt(0, 5))
  {
   S.L(e506.GetType().Name.Length);
   if (a > 0)
   {
    S.L(508);
    S.L(509);
   }
   try
   {
    S.Th<T>(5);
    S.L(513);
   }
   catch (E<T[]> e515)
   {
   }
   catch (Exception e516)
   {
    S.L(e516.GetType().Name.Length);
    S.Th<T>(3);
   }
   try
   {
    S.Th<T>(3);
    S.L(a);
    S.Th<T>(7);
   }
   catch (E<T[]>)
   {
    S.L(526);
    S.Th<T>(1);
   }
   catch (E<T> e529)
   {
    S.L(e529.GetType().Name.Length);
    a++;
   }
   finally
   {
    S.L(532);
   }
  }
  finally
  {
   S.L(533);
  }
  try
  {
   a++;
  }
  finally
  {
   S.L(536);
  }
  if (!S.On)
  {
   S.L(537);
   a++;
  }
  else
  {
   try
   {
    S.L(542);
   }
   catch (E<T>)
   {
    a++;
    S.L(546);
    S.L(a);
   }
   try
   {
    S.L(550);
   }
   catch (E<string> e551)
   {
    S.L(e551.GetType().Name.Length);
    S.L(552);
    S.L(554);
   }
   try
   {
    S.L(557);
    S.L(559);
   }
   catch (E<T[]>)
   {
   }
  }
 }
 for (int i560 = 0; i560 < 2; i560++)
 {
  if (S.Gt(2, 5))
  {
   a++;
   S.L(a);
   S.L(a);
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
  try { C2<string>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C2<Version>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C2<int>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3.M<string>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3.M<Version>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3.M<int>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4<string>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4<Version>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4<int>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C5<string>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C5<Version>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C5<int>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
 } if (r == 0 || r == rounds - 1) Console.WriteLine(S.h); if (rounds > 3) Thread.Sleep(3); } } }
