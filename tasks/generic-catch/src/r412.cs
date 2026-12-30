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
  S.L(a);
 }
 catch (E<U[]>)
 {
  if (S.On)
  {
   try
   {
    S.Th<U>(2);
    S.L(7);
   }
   finally
   {
    S.L(8);
   }
   try
   {
    S.Th<T>(7);
   }
   catch (Exception)
   {
    a++;
    S.L(a);
   }
  }
  S.Th<U>(4);
 }
 catch (E<U> e17)
 {
  S.L(e17.GetType().Name.Length);
  S.L(a);
 }
 finally
 {
  S.L(20);
 }
 if (S.Gt(3, 5))
 {
  S.L(22);
 }
 a++;
 try
 {
  S.L(26);
 }
 catch (E<T>)
 {
  try
  {
   S.L(27);
  }
  catch (F<U, U>)
  {
   S.L(29);
   S.Th<T>(1);
   S.Th<T>(5);
  }
  catch (E<T[]>)
  {
   a++;
   S.L(37);
  }
  finally
  {
   S.L(39);
  }
 }
 catch (E<string>)
 {
  for (int i40 = 0; i40 < 2; i40++)
  {
   S.L(41);
   S.Th<U>(1);
  }
 }
 try
 {
 }
 catch (F<U, U> e45)
 {
  S.L(e45.GetType().Name.Length);
  try
  {
   a++;
   S.L(48);
   S.L(50);
  }
  catch (E<U> e52) when (a > 2)
  {
   S.L(e52.GetType().Name.Length);
   S.L(54);
   S.L(56);
  }
  catch (F<U, string>)
  {
   S.Th<T>(3);
  }
  catch (E<U> e59) when (S.Off)
  {
   S.L(e59.GetType().Name.Length);
   S.Th<T>(8);
   S.Th<T>(8);
  }
  if (S.Gt(0, 5))
  {
   S.L(65);
   a++;
   S.Th<T>(3);
  }
  S.L(a);
 }
 catch (F<U, string> e72)
 {
  S.L(e72.GetType().Name.Length);
  try
  {
   S.Th<U>(1);
   S.Th<T>(4);
   S.Th<T>(8);
  }
  catch (E0 e79)
  {
   S.L(e79.GetType().Name.Length);
   S.L(a);
  }
  try
  {
  }
  catch (E<T> e82)
  {
   S.L(e82.GetType().Name.Length);
   S.L(83);
   a++;
   a++;
  }
  catch (E<T[]>)
  {
  }
  catch (E<U> e89)
  {
   S.L(e89.GetType().Name.Length);
   S.L(90);
   a++;
  }
 }
 S.L(95);
} }
class C1<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(96);
 try
 {
  try
  {
   try
   {
    S.L(98);
    S.L(99);
    a++;
   }
   catch (E<T>)
   {
    S.Th<T>(6);
    S.L(a);
    S.L(107);
   }
   try
   {
    S.Th<T>(5);
    S.L(a);
    S.Th<T>(6);
   }
   catch (E<T[]>)
   {
   }
   if (!S.On)
   {
    S.Th<T>(3);
    a++;
   }
   else
   {
    S.L(a);
    a++;
    S.L(124);
   }
  }
  catch (E<T>)
  {
   try
   {
    S.L(125);
    S.L(a);
    S.L(129);
   }
   catch (F<T, string> e131)
   {
    S.L(e131.GetType().Name.Length);
    S.L(132);
    S.L(134);
    S.L(136);
   }
   catch (E<T> e138)
   {
    S.L(e138.GetType().Name.Length);
    a++;
   }
   finally
   {
    S.L(141);
   }
  }
  if (S.Rt(3))
  {
   S.L(a);
   try
   {
    a++;
    S.Th<T>(8);
    a++;
   }
   catch (F<T, string> e150)
   {
    S.L(e150.GetType().Name.Length);
    S.L(152);
   }
   try
   {
   }
   catch (E<T>)
   {
    a++;
    S.Th<T>(0);
    S.L(a);
   }
  }
  try
  {
   try
   {
    S.Th<T>(0);
    S.L(161);
    a++;
   }
   catch (E<T>)
   {
    S.L(a);
   }
   catch (E<string> e167)
   {
    S.L(e167.GetType().Name.Length);
    S.L(169);
    S.Th<T>(2);
    S.L(a);
   }
   S.L(175);
   if (S.Off)
   {
    a++;
   }
  }
  catch (E<T> e178)
  {
   S.L(e178.GetType().Name.Length);
   try
   {
    S.L(180);
    S.Th<T>(1);
   }
   catch (E<T> e183) when (S.Off)
   {
    S.L(e183.GetType().Name.Length);
    S.Th<T>(2);
    S.L(186);
   }
   catch (F<T, string>)
   {
    S.L(189);
    S.L(190);
   }
   try
   {
    S.Th<T>(6);
   }
   finally
   {
    S.L(194);
   }
   S.Th<T>(8);
  }
  catch (E<T[]>) when (S.Off)
  {
   for (int i197 = 0; i197 < 2; i197++)
   {
    a++;
    S.L(a);
   }
  }
 }
 catch (E<string>)
 {
  S.Th<T>(1);
  S.L(204);
  if (S.On)
  {
   S.L(a);
   if (S.Gt(2, 5))
   {
    S.L(208);
   }
  }
 }
 catch (E<T> e210)
 {
 }
 S.L(212);
 try
 {
  if (S.Gt(1, 5))
  {
   try
   {
    a++;
    S.Th<T>(8);
    S.L(218);
   }
   catch (Exception e219)
   {
    S.L(e219.GetType().Name.Length);
    S.Th<T>(7);
    S.L(222);
   }
   if (a > 0)
   {
    a++;
   }
   else
   {
    a++;
   }
   if (!S.On)
   {
    S.L(229);
    S.L(231);
   }
  }
  S.L(232);
 }
 catch (E<T> e234) when (S.Off)
 {
  S.L(e234.GetType().Name.Length);
  if (S.Off)
  {
   try
   {
    S.L(236);
    a++;
   }
   catch (E<T>)
   {
   }
   try
   {
    S.L(240);
    a++;
    a++;
   }
   finally
   {
    S.L(245);
   }
   if (S.Off)
   {
    a++;
   }
  }
 }
 catch (E<T> e248) when (S.Off)
 {
  S.L(e248.GetType().Name.Length);
  try
  {
   if (S.On)
   {
    S.L(250);
   }
   try
   {
    S.L(251);
    a++;
   }
   catch (E0)
   {
    S.Th<T>(3);
   }
   catch (E<T[]>)
   {
    S.L(a);
    S.Th<T>(6);
   }
   finally
   {
    S.L(261);
   }
   try
   {
    S.L(a);
   }
   catch (E<T>)
   {
    S.L(265);
    S.L(267);
    S.L(269);
   }
  }
  catch (E<T> e270)
  {
   S.L(e270.GetType().Name.Length);
   S.L(271);
   try
   {
    a++;
   }
   finally
   {
    S.L(275);
   }
  }
  catch (E<T[]> e276)
  {
  }
  S.Th<T>(6);
  if (S.Off)
  {
   try
   {
    S.L(280);
    S.Th<T>(1);
   }
   catch (E<T> e283)
   {
   }
   catch (E<T[]> e284)
   {
    S.L(e284.GetType().Name.Length);
    S.Th<T>(4);
    a++;
    S.L(a);
   }
   if (!S.On)
   {
    a++;
    S.Th<T>(8);
    S.L(a);
   }
   if (a > 0)
   {
    S.L(297);
    a++;
    S.Th<T>(8);
   }
  }
  else
  {
   S.L(303);
   try
   {
    S.Th<T>(3);
    S.L(307);
   }
   catch (E<T>)
   {
   }
   if (S.OffT<T>())
   {
    S.Th<T>(6);
   }
   else
   {
    a++;
    S.L(313);
    S.L(a);
   }
  }
 }
 catch (E<T>)
 {
  if (S.Off)
  {
   S.L(317);
   try
   {
    S.Th<T>(8);
   }
   catch (Exception)
   {
    S.L(a);
    a++;
   }
   if (!S.On)
   {
    S.L(325);
    S.L(a);
   }
  }
 }
 if (S.Rt(1))
 {
  try
  {
   S.L(a);
   a++;
  }
  catch (E<T> e333)
  {
  }
 }
 else
 {
  try
  {
   S.L(a);
   S.Th<T>(2);
   a++;
  }
  catch (E<T> e340)
  {
   S.L(e340.GetType().Name.Length);
   S.L(342);
   S.L(a);
   S.L(a);
  }
  S.L(347);
  a++;
 }
 try
 {
  try
  {
   S.L(351);
   a++;
  }
  catch (E<string> e355)
  {
   S.L(e355.GetType().Name.Length);
   a++;
   S.L(a);
   a++;
  }
  if (S.Rt(8))
  {
   S.L(362);
   S.L(a);
   a++;
  }
  else
  {
   S.L(a);
   S.L(a);
  }
  try
  {
   a++;
  }
  catch (Exception)
  {
   S.L(375);
   S.Th<T>(7);
   S.L(379);
  }
  finally
  {
   S.L(380);
  }
 }
 catch (E<T> e381) when (S.Off)
 {
  S.L(e381.GetType().Name.Length);
  S.L(a);
 }
 catch (Exception) { S.L(384); }
 S.L(386);
} }
class C2<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(387);
 try
 {
 }
 catch (F<T, string> e388)
 {
 }
 catch (E<T> e389)
 {
 }
 catch (Exception)
 {
  try
  {
   try
   {
    a++;
    S.L(a);
    S.L(394);
   }
   catch (E<T> e396) when (S.Off)
   {
    S.L(e396.GetType().Name.Length);
    S.Th<T>(8);
    a++;
   }
   catch (E<T> e401)
   {
   }
   if (S.OffT<T>())
   {
    S.L(402);
    S.L(a);
    S.L(406);
   }
  }
  finally
  {
   S.L(408);
  }
  S.Th<T>(8);
  try
  {
   try
   {
    S.L(411);
   }
   catch (E<string>)
   {
    S.L(a);
    S.L(a);
    S.L(a);
   }
   if (S.On)
   {
    S.L(419);
    S.Th<T>(5);
   }
   if (S.Rt(0))
   {
    S.Th<T>(4);
    S.L(426);
    S.L(428);
   }
  }
  catch (F<T, string> e429) when (S.Off2(a) != 0)
  {
   S.L(e429.GetType().Name.Length);
   try
   {
    S.L(430);
    S.L(432);
   }
   catch (E<T>)
   {
    S.L(435);
    a++;
   }
   catch (E<string>)
   {
    a++;
   }
   finally
   {
    S.L(440);
   }
   if (a > 2)
   {
    S.L(441);
   }
   else
   {
    S.L(a);
   }
  }
  catch (Exception) { S.L(445); }
 }
 S.L(447);
 S.L(449);
} }
static class C3 { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<T>(int a)
{
 S.L(450);
 if (S.OffT<T>())
 {
  S.L(a);
  try
  {
   try
   {
    S.L(a);
    S.L(a);
    a++;
   }
   catch (E0 e459) when (S.On)
   {
    S.L(e459.GetType().Name.Length);
    S.Th<T>(2);
   }
   catch (E<T[]> e462) when (S.Gt(1, 5))
   {
    S.L(e462.GetType().Name.Length);
    S.L(464);
   }
   catch (F<T, string>)
   {
    a++;
   }
   if (!S.On)
   {
    S.L(468);
    S.L(a);
   }
  }
  catch (E0 e471)
  {
   S.L(e471.GetType().Name.Length);
   if (!S.On)
   {
    S.L(472);
    S.L(a);
   }
   try
   {
    S.L(476);
    S.L(479);
   }
   catch (E0)
   {
    S.Th<T>(8);
    S.Th<T>(8);
    S.L(485);
   }
  }
  catch (F<T, T>)
  {
   for (int i486 = 0; i486 < 2; i486++)
   {
    a++;
    S.L(490);
    S.L(a);
   }
  }
  S.L(a);
 }
 try
 {
  try
  {
   try
   {
    S.L(495);
    S.L(497);
    S.Th<T>(2);
   }
   catch (E0)
   {
    S.L(501);
    S.L(504);
    S.Th<T>(5);
   }
   catch (E<T>)
   {
    a++;
    S.L(510);
    S.L(512);
   }
   try
   {
    S.L(514);
    S.Th<T>(7);
    S.L(517);
   }
   catch (E0) when (S.OffT<T>())
   {
    S.L(519);
    S.L(521);
    a++;
   }
   finally
   {
    S.L(525);
   }
  }
  catch (Exception e526) when (a > 0)
  {
  }
  catch (Exception) { S.L(527); }
 }
 catch (F<T, T> e528)
 {
  S.L(e528.GetType().Name.Length);
  S.L(530);
 }
 a++;
 S.Th<T>(1);
 a++;
} }
class C4<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<U>(int a)
{
 S.L(537);
 try
 {
  for (int i538 = 0; i538 < 2; i538++)
  {
   if (S.Gt(1, 5))
   {
    S.Th<T>(2);
    S.Th<U>(1);
    S.L(544);
   }
  }
  try
  {
   if (S.Rt(1))
   {
    S.L(545);
   }
   else
   {
    S.L(547);
    S.L(a);
   }
   try
   {
    S.L(a);
    S.L(553);
    S.L(556);
   }
   catch (E<T>)
   {
    S.L(557);
   }
   catch (E0)
   {
    S.L(560);
   }
   catch (E<string>)
   {
    S.L(561);
    S.L(a);
    S.L(565);
   }
  }
  catch (Exception e567) when (S.Off)
  {
   S.L(e567.GetType().Name.Length);
   try
   {
    a++;
    S.L(570);
    a++;
   }
   catch (E<U>)
   {
    S.L(a);
    S.L(576);
    S.L(a);
   }
   catch (Exception e580)
   {
    S.L(e580.GetType().Name.Length);
    S.Th<U>(8);
    a++;
    S.L(585);
   }
   S.L(587);
  }
  catch (Exception) { S.L(589); }
  for (int i590 = 0; i590 < 2; i590++)
  {
   try
   {
   }
   catch (Exception e591)
   {
    S.L(e591.GetType().Name.Length);
    S.L(592);
    S.L(a);
    S.L(a);
   }
   try
   {
    S.L(a);
    S.L(600);
    S.L(602);
   }
   catch (E0 e604)
   {
    S.L(e604.GetType().Name.Length);
    S.Th<T>(1);
    a++;
   }
   try
   {
    S.L(a);
    S.L(611);
    S.Th<U>(8);
   }
   catch (F<U, string> e615)
   {
    S.L(e615.GetType().Name.Length);
    S.Th<U>(0);
    S.L(a);
    S.Th<T>(3);
   }
   catch (E0 e622)
   {
    S.L(e622.GetType().Name.Length);
    S.L(623);
    a++;
    S.Th<T>(8);
   }
   catch (F<U, U>)
   {
    S.L(a);
   }
  }
 }
 catch (E<string>)
 {
  try
  {
   S.L(632);
   try
   {
    S.L(633);
    S.L(a);
    S.L(638);
   }
   catch (E<string> e639)
   {
    S.L(e639.GetType().Name.Length);
    S.L(a);
    S.L(642);
    S.L(644);
   }
  }
  catch (E<T>)
  {
   try
   {
    a++;
   }
   catch (E<T[]>) when (S.OffT<T>())
   {
    S.L(649);
   }
   catch (E<U[]> e650)
   {
    S.L(e650.GetType().Name.Length);
    a++;
    a++;
    S.L(656);
   }
   S.L(657);
  }
  finally
  {
   S.L(659);
  }
  try
  {
   S.L(661);
   if (a > 0)
   {
    S.L(663);
    S.Th<T>(6);
   }
  }
  catch (E<U> e666)
  {
   S.L(e666.GetType().Name.Length);
   try
   {
    S.L(a);
   }
   catch (E<T>)
   {
    S.L(669);
    a++;
    S.L(674);
   }
   if (S.On)
   {
    S.L(a);
    S.Th<T>(3);
    S.Th<U>(7);
   }
  }
 }
 if (a > 1)
 {
  try
  {
   a++;
  }
  catch (E0)
  {
   S.L(684);
  }
  catch (E<T[]> e685)
  {
   S.L(e685.GetType().Name.Length);
   S.Th<U>(6);
   S.Th<U>(7);
  }
  finally
  {
   S.L(690);
  }
 }
 try
 {
  try
  {
   a++;
   S.L(694);
  }
  catch (E<string>)
  {
   a++;
   S.L(a);
   S.L(700);
  }
  catch (E<T>)
  {
   S.L(702);
  }
 }
 catch (E0 e703) when (!S.On)
 {
  S.L(e703.GetType().Name.Length);
  for (int i704 = 0; i704 < 2; i704++)
  {
   a++;
   S.L(708);
  }
 }
 catch (Exception) { S.L(709); }
 for (int i710 = 0; i710 < 2; i710++)
 {
  try
  {
   a++;
  }
  catch (E<T>)
  {
  }
  finally
  {
   S.L(713);
  }
 }
} }
class C5<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(714);
 a++;
 S.L(a);
 if (S.OffT<T>())
 {
  for (int i719 = 0; i719 < 2; i719++)
  {
   try
   {
    S.Th<T>(4);
    S.L(722);
    a++;
   }
   finally
   {
    S.L(726);
   }
  }
  S.L(a);
 }
 else
 {
  try
  {
   if (!S.On)
   {
    S.Th<T>(4);
   }
  }
  catch (Exception e731)
  {
   S.L(e731.GetType().Name.Length);
   if (S.Rt(6))
   {
    S.Th<T>(4);
    S.L(734);
   }
  }
  if (S.OffT<T>())
  {
   S.L(737);
  }
  try
  {
   if (S.OffT<T>())
   {
    S.L(a);
    S.L(740);
    S.Th<T>(7);
   }
   for (int i744 = 0; i744 < 2; i744++)
   {
    a++;
    a++;
   }
   if (S.Off)
   {
    S.Th<T>(4);
    S.Th<T>(4);
    S.L(754);
   }
  }
  finally
  {
   S.L(755);
  }
 }
 try
 {
  try
  {
   S.L(a);
  }
  catch (E<string> e758)
  {
   S.L(e758.GetType().Name.Length);
   S.L(760);
   S.L(a);
  }
 }
 catch (E<T[]>)
 {
  S.L(a);
 }
 catch (E<T> e765)
 {
  S.L(e765.GetType().Name.Length);
  a++;
  try
  {
   a++;
   S.Th<T>(8);
  }
  catch (E0 e772) when (S.Gt(4, 5))
  {
   S.L(e772.GetType().Name.Length);
   a++;
   S.L(775);
   S.Th<T>(3);
  }
  catch (E0 e779) when (S.OffT<T>())
  {
  }
  catch (Exception) when (!S.On)
  {
   a++;
  }
  catch (Exception) { S.L(782); }
  try
  {
   a++;
  }
  catch (E<T>)
  {
   S.L(a);
   S.L(787);
   a++;
  }
  catch (E<T[]>)
  {
   a++;
   S.L(a);
   S.Th<T>(0);
  }
 }
} }
static class Program { public static bool T; static void Main(string[] args) { T = args.Length > 1; int rounds = args.Length > 0 ? int.Parse(args[0]) : 3;
 for (int r = 0; r < rounds; r++) { S.h = 17; S.n = 0; for (int k = 0; k < 6; k++) {
  try { C0<string>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C0<Version>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C0<int>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C1<string>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C1<Version>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C1<int>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C2<string>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C2<Version>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C2<int>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3.M<string>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3.M<Version>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3.M<int>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4<string>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4<Version>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4<int>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C5<string>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C5<Version>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C5<int>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
 } if (r == 0 || r == rounds - 1) Console.WriteLine(S.h); if (rounds > 3) Thread.Sleep(3); } } }
