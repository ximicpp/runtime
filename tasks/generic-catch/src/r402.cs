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
  for (int i2 = 0; i2 < 2; i2++)
  {
   try
   {
    S.L(a);
    S.Th<T>(2);
    S.L(7);
   }
   catch (F<T, T>)
   {
    S.L(10);
    S.L(12);
    S.L(14);
   }
   try
   {
    S.Th<T>(3);
    S.L(18);
   }
   catch (E<T>) when (a > 1)
   {
   }
   catch (X) when (S.Gt(3, 5))
   {
   }
   catch (Exception) { S.L(19); }
  }
  if (S.OffT<T>())
  {
   a++;
   if (a > 2)
   {
    S.L(22);
    S.L(24);
    S.Th<T>(2);
   }
  }
 }
 catch (X e28)
 {
  S.L(e28.GetType().Name.Length);
  S.Th<T>(0);
  try
  {
   try
   {
    S.L(a);
    S.L(34);
    a++;
   }
   catch (F<T, T> e37)
   {
   }
   catch (X e38)
   {
    S.L(e38.GetType().Name.Length);
    S.L(a);
   }
   catch (F<T, string> e41)
   {
    S.L(e41.GetType().Name.Length);
    S.L(43);
    a++;
    S.L(a);
   }
   S.L(49);
  }
  catch (F<T, string>)
  {
   try
   {
    S.L(51);
   }
   catch (F<T, T>)
   {
    S.L(53);
    S.L(a);
   }
   catch (X e56) when (S.Gt(4, 5))
   {
    S.L(e56.GetType().Name.Length);
    a++;
    S.L(60);
    S.L(62);
   }
   try
   {
    S.L(a);
   }
   catch (E<T> e65) when (S.On)
   {
    S.L(e65.GetType().Name.Length);
    S.L(a);
   }
   catch (Exception)
   {
    S.Th<T>(5);
    S.Th<T>(0);
    a++;
   }
  }
 }
 try
 {
  a++;
  S.L(76);
 }
 catch (E<T[]>)
 {
  try
  {
   S.L(a);
  }
  catch (E<string> e80)
  {
  }
 }
 catch (E<T>) when (S.OffT<T>())
 {
  if (S.Off2(a) != 0)
  {
   S.L(82);
   S.Th<T>(2);
   S.L(85);
  }
  else
  {
   S.L(a);
  }
 }
 a++;
} }
class C1<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<X>(int a) where X : Exception
{
 S.L(91);
 S.L(93);
 if (S.Gt(4, 5))
 {
  if (S.Gt(0, 5))
  {
   S.L(94);
   a++;
  }
  S.L(98);
 }
 S.L(a);
} }
class C2<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<U>(int a)
{
 S.L(102);
 try
 {
  for (int i103 = 0; i103 < 2; i103++)
  {
   try
   {
    S.Th<U>(6);
    S.L(a);
   }
   catch (E<U[]>)
   {
    S.L(109);
   }
   catch (E<T> e110)
   {
    S.L(e110.GetType().Name.Length);
    S.L(112);
    S.L(a);
    S.L(a);
   }
   catch (E0 e117)
   {
    S.L(e117.GetType().Name.Length);
    a++;
   }
   finally
   {
    S.L(120);
   }
   try
   {
    S.L(a);
   }
   catch (F<U, T> e123)
   {
    S.L(e123.GetType().Name.Length);
    S.L(a);
   }
   catch (E<T> e126)
   {
    S.L(e126.GetType().Name.Length);
    a++;
   }
  }
 }
 catch (E0)
 {
  try
  {
   if (S.Gt(2, 5))
   {
    S.Th<U>(0);
    a++;
    S.L(134);
   }
   if (S.Rt(4))
   {
    S.L(136);
   }
   else
   {
    S.L(a);
    S.Th<U>(1);
   }
   if (S.On)
   {
    S.L(142);
    S.Th<T>(4);
   }
   else
   {
    S.L(146);
   }
  }
  catch (E0 e147)
  {
  }
  if (S.Off)
  {
   S.L(148);
  }
  else
  {
   if (S.Off2(a) != 0)
   {
    S.L(151);
    S.L(152);
    S.L(154);
   }
   else
   {
    S.L(157);
    S.L(a);
   }
  }
  S.L(161);
 }
 catch (E<T> e162)
 {
  S.L(e162.GetType().Name.Length);
  try
  {
   if (S.Rt(1))
   {
    S.L(164);
    S.L(166);
    a++;
   }
   else
   {
    S.L(a);
    S.L(a);
   }
   if (S.Gt(1, 5))
   {
    S.L(a);
   }
   try
   {
    a++;
   }
   catch (E<U>)
   {
    a++;
    S.Th<U>(5);
    S.L(181);
   }
   catch (E<string> e183)
   {
    S.L(e183.GetType().Name.Length);
    S.L(184);
    S.L(186);
    S.L(188);
   }
  }
  catch (E<U>)
  {
   try
   {
    a++;
    S.L(a);
   }
   catch (F<U, T> e194) when (S.Off)
   {
    S.L(e194.GetType().Name.Length);
    S.L(195);
    S.Th<T>(5);
   }
   catch (F<U, T>)
   {
    S.Th<T>(8);
   }
   catch (E<U>)
   {
    a++;
    S.Th<U>(8);
    a++;
   }
   finally
   {
    S.L(207);
   }
   try
   {
    S.L(209);
    a++;
    S.Th<T>(2);
   }
   catch (F<T, U>) when (S.On)
   {
    S.L(a);
   }
   catch (Exception) { S.L(216); }
   try
   {
    S.L(a);
    S.L(220);
    S.L(222);
   }
   catch (F<T, string>) when (S.Off2(a) != 0)
   {
    S.L(224);
    a++;
   }
   catch (E0)
   {
    a++;
    S.Th<U>(4);
    S.Th<U>(8);
   }
   catch (F<T, U> e233) when (S.On)
   {
    S.L(e233.GetType().Name.Length);
    S.L(a);
    a++;
    S.Th<U>(5);
   }
  }
  catch (E<T> e240)
  {
  }
  S.Th<U>(6);
  S.L(244);
 }
 if (S.On)
 {
  try
  {
   S.Th<T>(0);
   S.L(a);
   a++;
  }
  catch (F<T, U> e251)
  {
   S.L(e251.GetType().Name.Length);
   S.L(253);
   S.L(254);
   S.L(256);
  }
  catch (F<U, T>)
  {
   S.Th<T>(0);
  }
  finally
  {
   S.L(260);
  }
 }
} }
class C3<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(261);
 try
 {
  if (S.Rt(8))
  {
   a++;
   try
   {
    S.L(264);
   }
   catch (E<T> e266)
   {
    S.L(e266.GetType().Name.Length);
    S.L(a);
   }
   for (int i269 = 0; i269 < 2; i269++)
   {
    S.Th<T>(6);
   }
  }
 }
 catch (E<T> e272)
 {
  S.L(e272.GetType().Name.Length);
  if (S.Off)
  {
   try
   {
    S.L(a);
    S.L(275);
    S.L(277);
   }
   catch (F<T, T>)
   {
    S.L(279);
    S.Th<T>(8);
    S.Th<T>(7);
   }
  }
  S.L(286);
 }
 a++;
 if (a > 1)
 {
  if (!S.On)
  {
   S.L(a);
   S.Th<T>(8);
  }
  else
  {
   a++;
   S.L(a);
   S.Th<T>(8);
  }
  if (a > 3)
  {
   S.Th<T>(8);
   S.L(301);
   S.L(a);
  }
  else
  {
   S.L(a);
   S.L(a);
  }
 }
 a++;
} }
class C4<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<U>(int a)
{
 S.L(311);
 a++;
 if (S.Gt(3, 5))
 {
  try
  {
   if (S.Off2(a) != 0)
   {
    S.L(314);
   }
   for (int i316 = 0; i316 < 2; i316++)
   {
    a++;
    S.L(a);
   }
  }
  catch (F<T, U> e321) when (!S.On)
  {
   S.L(e321.GetType().Name.Length);
   try
   {
    S.L(a);
    S.Th<U>(2);
   }
   catch (E<T>)
   {
    a++;
   }
   catch (E<U[]> e328) when (S.Gt(2, 5))
   {
    S.L(e328.GetType().Name.Length);
    S.Th<T>(8);
   }
   catch (Exception)
   {
    S.L(331);
    a++;
    S.Th<U>(0);
   }
   try
   {
    S.L(337);
    S.Th<T>(1);
    S.L(341);
   }
   catch (E<T>)
   {
    S.Th<U>(2);
   }
  }
  catch (E<T>)
  {
   if (S.Gt(4, 5))
   {
    S.Th<U>(3);
    S.Th<T>(7);
    S.L(a);
   }
   else
   {
    S.L(a);
   }
   for (int i353 = 0; i353 < 2; i353++)
   {
    S.L(355);
   }
   if (a > 3)
   {
    S.L(357);
    S.L(a);
    S.L(361);
   }
  }
 }
 S.L(362);
 try
 {
  S.L(364);
  try
  {
   a++;
   S.L(369);
   S.L(a);
  }
  catch (E<string>)
  {
   S.Th<T>(4);
  }
  catch (E<U>)
  {
   S.L(a);
   S.L(a);
   S.L(378);
  }
  catch (E<T> e380)
  {
   S.L(e380.GetType().Name.Length);
   S.L(382);
   S.L(383);
  }
  finally
  {
   S.L(385);
  }
  try
  {
   S.L(387);
   a++;
  }
  catch (F<T, T>)
  {
  }
  catch (E<string>)
  {
   S.Th<U>(0);
  }
  catch (E<T>)
  {
   S.Th<T>(7);
   S.L(395);
   S.L(a);
  }
 }
 catch (E<T> e398)
 {
 }
 catch (E<string>)
 {
  for (int i399 = 0; i399 < 2; i399++)
  {
   S.Th<T>(3);
   S.L(403);
  }
  try
  {
   S.Th<U>(7);
   S.L(407);
   S.Th<T>(0);
  }
  catch (F<T, U>)
  {
   S.L(a);
   S.Th<U>(6);
  }
 }
} }
class C5<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<X>(int a) where X : Exception
{
 S.L(414);
 try
 {
  try
  {
   try
   {
    S.L(416);
    a++;
   }
   finally
   {
    S.L(419);
   }
  }
  catch (E<T>) when (S.On)
  {
  }
  catch (F<T, string> e420)
  {
   S.L(e420.GetType().Name.Length);
   try
   {
    S.Th<T>(0);
   }
   catch (E<T>) when (S.Gt(4, 5))
   {
    S.L(a);
   }
   catch (F<T, string> e425)
   {
    S.L(e425.GetType().Name.Length);
    a++;
    S.Th<T>(1);
   }
   finally
   {
    S.L(430);
   }
   for (int i431 = 0; i431 < 2; i431++)
   {
    S.L(432);
   }
   try
   {
    a++;
   }
   catch (F<T, string>)
   {
    S.L(a);
   }
   catch (Exception e438)
   {
    S.L(e438.GetType().Name.Length);
    S.L(a);
   }
  }
 }
 catch (E<T[]>)
 {
  if (S.Rt(5))
  {
   try
   {
    a++;
    S.L(444);
   }
   catch (Exception e445)
   {
    S.L(e445.GetType().Name.Length);
    S.Th<T>(7);
    a++;
    S.L(a);
   }
   if (S.On)
   {
    S.L(452);
    S.L(a);
    a++;
   }
   else
   {
    S.L(459);
   }
   try
   {
    a++;
    S.L(463);
    S.Th<T>(4);
   }
   catch (E<T[]>)
   {
    S.L(467);
   }
   catch (E<T> e468) when (S.Gt(3, 5))
   {
    S.L(e468.GetType().Name.Length);
    S.L(469);
   }
  }
  else
  {
   if (a > 2)
   {
    S.Th<T>(7);
    a++;
   }
   for (int i475 = 0; i475 < 2; i475++)
   {
    S.L(476);
    a++;
   }
   if (a > 1)
   {
    S.L(480);
   }
  }
  for (int i482 = 0; i482 < 2; i482++)
  {
   try
   {
    a++;
   }
   catch (E<T>)
   {
    S.L(486);
    S.Th<T>(8);
    S.L(489);
   }
  }
 }
 catch (E<T>) when (S.Rt(4))
 {
  if (S.Off)
  {
   try
   {
    a++;
    S.L(494);
   }
   catch (E<T>)
   {
    S.L(a);
    S.Th<T>(7);
    S.L(a);
   }
   try
   {
   }
   catch (X) when (S.OffT<T>())
   {
    a++;
    S.L(a);
    S.L(506);
   }
   catch (Exception) { S.L(507); }
  }
  if (S.OffT<T>())
  {
   if (S.Rt(0))
   {
    S.L(509);
   }
   S.L(a);
  }
  else
  {
   try
   {
    S.L(512);
   }
   catch (Exception e514) when (a > 0)
   {
    S.L(e514.GetType().Name.Length);
    S.L(515);
    S.L(a);
    S.Th<T>(7);
   }
   catch (E<T>)
   {
    S.L(a);
    S.L(523);
    S.L(526);
   }
   catch (X)
   {
    S.L(528);
    S.L(530);
    a++;
   }
   try
   {
    S.Th<T>(2);
    S.Th<T>(6);
   }
   catch (E<string>)
   {
    a++;
    S.Th<T>(7);
    S.Th<T>(8);
   }
  }
 }
 catch (Exception)
 {
  for (int i543 = 0; i543 < 2; i543++)
  {
   try
   {
    S.L(545);
    S.L(a);
   }
   catch (E<T> e548) when (S.OffT<T>())
   {
    S.L(e548.GetType().Name.Length);
    S.Th<T>(5);
   }
   catch (E<string> e551)
   {
    S.L(e551.GetType().Name.Length);
    a++;
    a++;
    a++;
   }
  }
  if (S.Rt(4))
  {
   for (int i558 = 0; i558 < 2; i558++)
   {
    S.L(a);
    S.Th<T>(2);
    S.L(563);
   }
  }
  try
  {
   for (int i565 = 0; i565 < 2; i565++)
   {
    a++;
    S.L(a);
    S.L(570);
   }
  }
  catch (E<T>)
  {
   try
   {
    S.Th<T>(7);
   }
   catch (X)
   {
    S.L(575);
    S.L(576);
   }
   catch (E<T> e578)
   {
    S.L(e578.GetType().Name.Length);
    a++;
    S.L(581);
   }
  }
  finally
  {
   S.L(583);
  }
 }
 try
 {
  S.L(584);
  for (int i586 = 0; i586 < 2; i586++)
  {
   if (S.Rt(2))
   {
    S.L(a);
    S.L(a);
   }
   if (S.Off)
   {
    S.L(592);
   }
   else
   {
    S.L(a);
   }
   try
   {
    S.L(a);
   }
   catch (E<T>)
   {
    S.L(597);
    S.L(599);
   }
  }
 }
 catch (Exception)
 {
  S.Th<T>(4);
  try
  {
   try
   {
    S.L(603);
   }
   catch (E<T> e605)
   {
    S.L(e605.GetType().Name.Length);
    S.Th<T>(2);
    S.L(609);
   }
   catch (X e610)
   {
    S.L(e610.GetType().Name.Length);
    S.Th<T>(5);
   }
  }
  catch (E<T[]>)
  {
   try
   {
    S.Th<T>(5);
   }
   catch (E<string>)
   {
    S.L(a);
   }
   catch (E<T>)
   {
    S.L(617);
    S.L(619);
    a++;
   }
   if (S.Gt(4, 5))
   {
    S.L(a);
    S.L(626);
    a++;
   }
   try
   {
    S.L(629);
    S.L(632);
    S.L(a);
   }
   catch (E<T>)
   {
    a++;
    a++;
   }
   catch (E<T[]>)
   {
    S.L(640);
    S.L(642);
   }
  }
  finally
  {
   S.L(643);
  }
 }
 try
 {
  for (int i644 = 0; i644 < 2; i644++)
  {
   a++;
  }
 }
 catch (X e647)
 {
  S.L(e647.GetType().Name.Length);
  S.L(a);
  if (S.Gt(2, 5))
  {
   a++;
   S.L(a);
   a++;
  }
  S.L(657);
 }
 if (!S.On)
 {
  try
  {
   S.L(658);
   S.L(660);
  }
  finally
  {
   S.L(662);
  }
  if (S.Gt(4, 5))
  {
   S.Th<T>(8);
   S.Th<T>(7);
   S.L(667);
  }
  else
  {
   S.L(a);
   S.L(671);
  }
 }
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
  try { new C3<string>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C3<Version>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C3<int>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4<string>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4<Version>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4<int>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5<string>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5<Version>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5<int>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
 } if (r == 0 || r == rounds - 1) Console.WriteLine(S.h); if (rounds > 3) Thread.Sleep(3); } } }
