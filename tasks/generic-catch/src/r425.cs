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
 try
 {
  try
  {
   S.L(5);
   S.L(7);
   S.L(a);
  }
  finally
  {
   S.L(10);
  }
 }
 finally
 {
  S.L(11);
 }
} }
class C1<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<X>(int a) where X : Exception
{
 S.L(12);
 if (S.Off)
 {
  try
  {
   try
   {
    S.L(13);
    S.Th<T>(2);
    S.Th<T>(6);
   }
   finally
   {
    S.L(19);
   }
   if (S.Off)
   {
    S.L(20);
    a++;
   }
   else
   {
    S.L(a);
   }
  }
  catch (X e26)
  {
   S.L(e26.GetType().Name.Length);
   for (int i27 = 0; i27 < 2; i27++)
   {
    S.L(28);
   }
  }
  catch (E<T> e30)
  {
   S.L(e30.GetType().Name.Length);
   if (S.Off2(a) != 0)
   {
    S.L(a);
   }
   else
   {
    S.Th<T>(8);
    S.L(a);
    a++;
   }
  }
  for (int i39 = 0; i39 < 2; i39++)
  {
   if (a > 3)
   {
    S.L(40);
    S.Th<T>(2);
    S.L(a);
   }
   else
   {
    S.L(47);
    S.L(49);
    S.L(a);
   }
   try
   {
    S.L(52);
    S.L(55);
    S.Th<T>(0);
   }
   catch (E<T>)
   {
    S.L(59);
    S.L(a);
    S.L(63);
   }
   try
   {
    S.Th<T>(8);
   }
   catch (E<T[]>) when (S.Off)
   {
    a++;
    a++;
   }
   catch (E0)
   {
    S.Th<T>(2);
   }
   catch (E<T> e72)
   {
    S.L(e72.GetType().Name.Length);
    S.L(73);
    S.L(a);
   }
  }
 }
 S.L(a);
} }
class C2<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<U>(int a)
{
 S.L(79);
 try
 {
  if (S.Off2(a) != 0)
  {
   try
   {
    S.L(a);
    S.L(82);
    S.Th<T>(4);
   }
   catch (E<U[]>)
   {
    S.L(87);
    S.Th<T>(6);
   }
  }
 }
 catch (F<T, T> e90) when (S.OffT<T>())
 {
  S.L(e90.GetType().Name.Length);
  try
  {
   if (S.Off)
   {
    a++;
    S.L(94);
   }
   try
   {
    a++;
    S.Th<T>(4);
   }
   catch (E<string>)
   {
    S.Th<T>(4);
    S.Th<U>(6);
   }
  }
  catch (E<U> e103) when (S.Gt(2, 5))
  {
   S.L(e103.GetType().Name.Length);
   if (S.Gt(0, 5))
   {
    S.L(a);
    S.Th<T>(3);
   }
   else
   {
    S.Th<T>(0);
   }
   try
   {
    S.L(a);
    S.L(112);
    a++;
   }
   catch (E<T>) when (S.Off2(a) != 0)
   {
    a++;
   }
   catch (Exception)
   {
    S.Th<U>(1);
   }
  }
  catch (E0)
  {
   if (S.Gt(3, 5))
   {
    a++;
    S.L(123);
   }
   a++;
   a++;
  }
  a++;
 }
 catch (E0 e130)
 {
  S.L(e130.GetType().Name.Length);
  S.L(a);
  try
  {
   if (S.Rt(7))
   {
    S.Th<T>(5);
    S.L(a);
   }
   S.L(137);
   S.L(139);
  }
  catch (E<U> e141)
  {
   S.L(e141.GetType().Name.Length);
   try
   {
    S.L(a);
    S.L(144);
    S.L(146);
   }
   catch (F<U, U> e148)
   {
    S.L(e148.GetType().Name.Length);
    S.L(149);
   }
   catch (F<U, string> e151)
   {
    S.L(e151.GetType().Name.Length);
    S.L(a);
    S.L(155);
    S.L(a);
   }
   S.Th<T>(3);
  }
  try
  {
  }
  catch (E<T>) when (S.Rt(7))
  {
  }
  catch (Exception) { S.L(160); }
 }
 try
 {
  for (int i161 = 0; i161 < 2; i161++)
  {
   S.Th<U>(0);
   if (S.Off2(a) != 0)
   {
    S.Th<T>(0);
   }
   else
   {
    a++;
    S.Th<U>(1);
   }
  }
  try
  {
   try
   {
    a++;
    a++;
   }
   catch (E<string>)
   {
    S.L(174);
    S.L(177);
   }
  }
  finally
  {
   S.L(178);
  }
  try
  {
   if (S.Off)
   {
    a++;
    S.L(a);
    S.L(184);
   }
   if (S.Off)
   {
    S.L(186);
    a++;
   }
   else
   {
    S.L(a);
    S.L(191);
   }
  }
  catch (Exception) when (S.Off)
  {
   try
   {
    a++;
   }
   finally
   {
    S.L(195);
   }
  }
  catch (Exception e196)
  {
   S.L(e196.GetType().Name.Length);
   try
   {
    S.L(198);
    a++;
   }
   catch (E<string>)
   {
   }
   catch (E<T[]> e201)
   {
    S.L(e201.GetType().Name.Length);
    S.L(202);
    a++;
   }
   S.L(a);
  }
 }
 catch (E<U>)
 {
 }
 catch (E<T>)
 {
 }
 for (int i208 = 0; i208 < 2; i208++)
 {
  try
  {
   try
   {
    S.L(209);
   }
   catch (E<T>) when (a > 1)
   {
    S.L(a);
   }
   catch (Exception) { S.L(213); }
   try
   {
    a++;
    a++;
    S.L(218);
   }
   catch (E<T[]>) when (S.Off)
   {
    S.L(a);
   }
   catch (Exception) { S.L(222); }
   try
   {
    S.L(223);
    a++;
    S.L(a);
   }
   catch (E<T> e229)
   {
    S.L(e229.GetType().Name.Length);
    a++;
    S.L(232);
   }
   catch (E<U[]> e234)
   {
   }
  }
  catch (Exception) when (S.Rt(3))
  {
  }
  catch (Exception) { S.L(235); }
 }
 try
 {
  for (int i236 = 0; i236 < 2; i236++)
  {
   S.L(237);
   S.Th<U>(5);
  }
  try
  {
   S.Th<T>(2);
   S.L(243);
   S.L(246);
  }
  catch (F<U, U> e247)
  {
   S.L(e247.GetType().Name.Length);
   a++;
   S.Th<U>(6);
   S.Th<T>(2);
  }
  catch (E<T>)
  {
  }
  catch (E<T[]>)
  {
   a++;
   a++;
   S.L(259);
  }
  finally
  {
   S.L(260);
  }
  for (int i261 = 0; i261 < 2; i261++)
  {
   S.L(262);
   S.L(265);
   S.Th<T>(6);
  }
 }
 catch (E<U> e268)
 {
  S.L(e268.GetType().Name.Length);
  if (S.Off)
  {
   a++;
   a++;
   S.L(a);
  }
  try
  {
   a++;
   S.L(278);
   S.L(279);
  }
  catch (F<U, string> e281)
  {
   S.L(e281.GetType().Name.Length);
   S.L(282);
  }
  catch (E<U[]> e284)
  {
   S.L(e284.GetType().Name.Length);
   S.L(286);
  }
  finally
  {
   S.L(287);
  }
  try
  {
   S.L(288);
   S.L(291);
   a++;
  }
  catch (E<T> e294)
  {
  }
  catch (E0 e295)
  {
  }
  catch (E<U[]> e296) when (S.Gt(3, 5))
  {
   S.L(e296.GetType().Name.Length);
   a++;
  }
 }
 for (int i299 = 0; i299 < 2; i299++)
 {
  S.L(301);
  try
  {
   a++;
  }
  finally
  {
   S.L(304);
  }
 }
 S.L(305);
} }
class C3<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<U>(int a)
{
 S.L(307);
 if (S.Gt(1, 5))
 {
  try
  {
   try
   {
    a++;
   }
   catch (E<string>)
   {
    S.L(310);
    S.L(313);
    a++;
   }
   if (a > 1)
   {
    S.L(a);
   }
   if (!S.On)
   {
    S.L(a);
    a++;
   }
  }
  catch (F<T, T>)
  {
   try
   {
    S.Th<T>(7);
   }
   catch (E<T> e324)
   {
    S.L(e324.GetType().Name.Length);
    S.Th<T>(1);
    a++;
    a++;
   }
   finally
   {
    S.L(331);
   }
   try
   {
    S.L(a);
   }
   catch (E<T>) when (S.Rt(0))
   {
    S.L(335);
    S.L(337);
    S.Th<T>(4);
   }
   catch (E<U> e340) when (!S.On)
   {
    S.L(e340.GetType().Name.Length);
    S.Th<T>(2);
    S.L(343);
    S.Th<T>(3);
   }
   catch (Exception) { S.L(347); }
   for (int i348 = 0; i348 < 2; i348++)
   {
    S.L(a);
    a++;
   }
  }
  S.Th<T>(3);
 }
 else
 {
  if (a > 1)
  {
   a++;
   try
   {
    a++;
    S.L(359);
   }
   catch (E<U> e361)
   {
    S.L(e361.GetType().Name.Length);
    a++;
    S.Th<T>(4);
   }
   catch (E0)
   {
    S.L(a);
    S.L(a);
   }
   catch (E<T>) when (S.On)
   {
    S.Th<T>(6);
   }
  }
  S.L(372);
 }
 if (a > 0)
 {
  if (a > 3)
  {
   a++;
  }
 }
} }
class C4<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<U>(int a)
{
 S.L(376);
 S.L(377);
 if (a > 2)
 {
  if (S.Gt(1, 5))
  {
   try
   {
    S.Th<T>(0);
    S.L(381);
   }
   finally
   {
    S.L(383);
   }
   if (S.On)
   {
    a++;
    a++;
   }
   try
   {
    S.L(a);
    S.L(391);
    S.L(393);
   }
   catch (E<T[]>)
   {
    S.L(394);
    S.Th<T>(2);
   }
   catch (E<U> e398)
   {
   }
   finally
   {
    S.L(399);
   }
  }
  try
  {
   try
   {
    S.L(400);
   }
   catch (E<T> e402) when (!S.On)
   {
    S.L(e402.GetType().Name.Length);
    S.L(403);
   }
   catch (Exception) { S.L(405); }
   if (S.Off)
   {
    S.L(a);
    S.L(a);
    S.L(410);
   }
  }
  finally
  {
   S.L(412);
  }
  if (S.OffT<T>())
  {
   if (S.Rt(3))
   {
    S.L(413);
    a++;
    S.L(418);
   }
   try
   {
    S.Th<T>(4);
    S.L(421);
   }
   catch (F<T, U>)
   {
    a++;
    a++;
   }
   catch (Exception)
   {
    S.L(a);
    a++;
    a++;
   }
  }
 }
 S.Th<U>(2);
} }
class C5<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(435);
 if (S.Gt(4, 5))
 {
  for (int i436 = 0; i436 < 2; i436++)
  {
   if (S.Off)
   {
    S.L(438);
    S.L(a);
    S.L(a);
   }
   S.L(443);
  }
 }
 try
 {
  if (S.Off)
  {
   if (S.On)
   {
    S.L(446);
    S.L(448);
   }
   S.Th<T>(0);
   try
   {
    S.L(451);
    S.L(a);
   }
   catch (F<T, string>)
   {
   }
  }
 }
 catch (E<T[]> e455)
 {
  S.L(e455.GetType().Name.Length);
  if (S.Gt(3, 5))
  {
   try
   {
    S.L(a);
    S.Th<T>(4);
    S.Th<T>(4);
   }
   catch (E<T>)
   {
    S.L(a);
    S.L(464);
    S.L(467);
   }
   finally
   {
    S.L(468);
   }
   try
   {
    S.L(470);
    S.L(471);
   }
   catch (Exception)
   {
    S.L(473);
    S.L(475);
    a++;
   }
  }
  for (int i479 = 0; i479 < 2; i479++)
  {
   try
   {
    S.L(a);
   }
   catch (E<T>) when (S.Rt(7))
   {
    S.L(482);
    S.Th<T>(5);
    S.L(486);
   }
   catch (E<T>)
   {
    S.L(a);
    S.L(491);
    S.L(a);
   }
  }
  try
  {
   try
   {
   }
   catch (E<T>) when (S.Off)
   {
   }
   catch (Exception) { S.L(494); }
  }
  catch (E<T>) when (S.Off2(a) != 0)
  {
   a++;
   try
   {
    a++;
   }
   catch (E<T[]>)
   {
    S.L(a);
    a++;
    S.L(a);
   }
   S.Th<T>(0);
  }
  catch (Exception)
  {
   for (int i507 = 0; i507 < 2; i507++)
   {
    S.Th<T>(4);
    S.Th<T>(6);
    S.L(a);
   }
   try
   {
    S.L(514);
    S.Th<T>(5);
    S.L(a);
   }
   catch (E<T> e520) when (!S.On)
   {
    S.L(e520.GetType().Name.Length);
    S.L(522);
    S.L(a);
    S.Th<T>(3);
   }
   catch (Exception) { S.L(527); }
   try
   {
    a++;
   }
   catch (E<T>)
   {
    S.L(530);
    S.L(533);
   }
  }
 }
 catch (E<T>)
 {
  S.L(535);
  try
  {
   try
   {
    S.L(536);
   }
   catch (F<T, T>)
   {
    S.Th<T>(6);
    S.Th<T>(2);
   }
  }
  catch (E<T> e542)
  {
   S.L(e542.GetType().Name.Length);
   if (S.OffT<T>())
   {
    a++;
    S.L(546);
    S.L(a);
   }
   try
   {
    S.L(549);
    S.L(551);
   }
   catch (E<T[]>)
   {
   }
   if (S.Rt(2))
   {
    S.L(a);
   }
   else
   {
    S.Th<T>(1);
    a++;
   }
  }
  if (S.Rt(5))
  {
   S.L(559);
   try
   {
    S.L(562);
    S.L(564);
    a++;
   }
   finally
   {
    S.L(567);
   }
  }
 }
 catch (Exception)
 {
  S.Th<T>(6);
  try
  {
   try
   {
    S.L(a);
    S.Th<T>(0);
   }
   finally
   {
    S.L(574);
   }
   try
   {
    a++;
   }
   catch (E0) when (!S.On)
   {
    S.Th<T>(4);
   }
   catch (E<T> e579)
   {
    S.L(e579.GetType().Name.Length);
    a++;
   }
   S.L(583);
  }
  catch (E0)
  {
   for (int i584 = 0; i584 < 2; i584++)
   {
    S.L(a);
    a++;
   }
   if (S.Gt(4, 5))
   {
    a++;
    a++;
    S.L(593);
   }
  }
  catch (E<T> e595)
  {
   S.L(e595.GetType().Name.Length);
   S.Th<T>(5);
   for (int i598 = 0; i598 < 2; i598++)
   {
    a++;
   }
  }
  try
  {
   if (S.Off)
   {
    S.L(a);
    S.Th<T>(5);
   }
   a++;
  }
  catch (F<T, string>)
  {
   if (S.Rt(4))
   {
    S.L(a);
    S.L(609);
   }
   try
   {
    S.L(612);
   }
   catch (F<T, T> e613)
   {
    S.L(e613.GetType().Name.Length);
    S.Th<T>(2);
    S.L(617);
    a++;
   }
   for (int i620 = 0; i620 < 2; i620++)
   {
    S.L(622);
    S.L(624);
    S.L(626);
   }
  }
  finally
  {
   S.L(627);
  }
 }
 S.L(629);
 S.Th<T>(1);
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
  try { C4<string>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4<Version>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4<int>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C5<string>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C5<Version>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C5<int>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
 } if (r == 0 || r == rounds - 1) Console.WriteLine(S.h); if (rounds > 3) Thread.Sleep(3); } } }
