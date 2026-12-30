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
  S.L(3);
  try
  {
   try
   {
    S.L(4);
    S.L(a);
    S.L(9);
   }
   catch (E<T>)
   {
    S.L(11);
    S.L(13);
   }
   try
   {
    a++;
    S.L(a);
   }
   catch (F<T, string>)
   {
    a++;
    S.L(a);
    S.L(22);
   }
   S.L(24);
  }
  catch (E<T>)
  {
   S.L(27);
   try
   {
    a++;
    S.L(a);
    S.L(32);
   }
   catch (E<T>)
   {
   }
  }
  try
  {
   if (S.Off)
   {
    S.L(34);
   }
   S.L(36);
  }
  catch (E<T> e38)
  {
   S.L(e38.GetType().Name.Length);
   S.Th<T>(1);
  }
  catch (E0)
  {
   try
   {
    a++;
   }
   catch (F<T, string> e43)
   {
    S.L(e43.GetType().Name.Length);
    S.Th<T>(7);
    S.Th<T>(0);
    a++;
   }
   catch (E<T>) when (S.OffT<T>())
   {
    S.L(50);
   }
  }
 }
 finally
 {
  S.L(52);
 }
 try
 {
  S.L(54);
  if (S.Off)
  {
   if (!S.On)
   {
    S.L(56);
    S.L(a);
   }
  }
 }
 catch (F<T, string>)
 {
  S.Th<T>(7);
  try
  {
   for (int i61 = 0; i61 < 2; i61++)
   {
    S.Th<T>(1);
    S.L(64);
   }
   try
   {
    S.L(a);
    S.Th<T>(0);
    S.Th<T>(5);
   }
   catch (E0)
   {
    S.L(73);
   }
   S.L(a);
  }
  catch (E<T>)
  {
   if (S.OffT<T>())
   {
    a++;
   }
   if (S.Gt(0, 5))
   {
    a++;
   }
  }
  catch (E0)
  {
   try
   {
    S.L(a);
   }
   catch (E<T>)
   {
    S.L(a);
    S.Th<T>(2);
   }
   finally
   {
    S.L(86);
   }
  }
 }
 catch (E<T>)
 {
  try
  {
   try
   {
    S.L(87);
   }
   catch (E0 e89)
   {
    S.L(e89.GetType().Name.Length);
    a++;
    S.L(a);
   }
   catch (E<T[]> e94)
   {
   }
  }
  catch (E<T[]>)
  {
   try
   {
    S.L(a);
   }
   catch (E<T> e97)
   {
   }
   catch (E<T[]> e98) when (S.OffT<T>())
   {
    S.L(e98.GetType().Name.Length);
    S.L(99);
    a++;
    S.L(104);
   }
   finally
   {
    S.L(105);
   }
   if (S.Rt(2))
   {
    S.L(107);
    S.L(109);
    a++;
   }
   for (int i112 = 0; i112 < 2; i112++)
   {
    S.L(a);
    S.L(a);
    S.L(118);
   }
  }
  try
  {
   try
   {
   }
   catch (E<T>)
   {
    S.Th<T>(5);
    S.L(121);
   }
   S.Th<T>(5);
  }
  catch (F<T, string> e125)
  {
   S.L(e125.GetType().Name.Length);
   S.L(127);
   try
   {
    a++;
    S.Th<T>(3);
    S.Th<T>(8);
   }
   catch (X)
   {
    a++;
    S.L(136);
    S.L(138);
   }
   catch (F<T, string>)
   {
    a++;
   }
   catch (E<T[]>) when (S.Off2(a) != 0)
   {
    a++;
    S.L(145);
    S.L(147);
   }
   try
   {
    S.L(148);
   }
   catch (E<T>)
   {
    S.L(a);
    S.L(152);
    S.L(155);
   }
  }
  catch (E<T> e156) when (S.Rt(8))
  {
   S.L(e156.GetType().Name.Length);
   if (S.Off2(a) != 0)
   {
    S.Th<T>(0);
    S.L(a);
   }
   else
   {
    S.Th<T>(6);
    S.L(164);
    S.L(165);
   }
  }
  catch (E<T>)
  {
   if (S.Gt(2, 5))
   {
    S.L(167);
    a++;
   }
   else
   {
    S.L(171);
   }
  }
 }
 finally
 {
  S.L(173);
 }
 try
 {
  for (int i174 = 0; i174 < 2; i174++)
  {
   S.L(176);
   S.L(178);
   S.L(179);
  }
  a++;
 }
 catch (E<T>) when (S.Off2(a) != 0)
 {
  if (a > 0)
  {
   S.L(a);
   a++;
   S.L(188);
  }
  else
  {
   S.L(190);
  }
  try
  {
   S.L(a);
   S.L(193);
   S.L(196);
  }
  catch (E0 e197) when (S.Gt(2, 5))
  {
   S.L(e197.GetType().Name.Length);
   S.L(198);
  }
  catch (Exception) { S.L(200); }
  try
  {
   a++;
  }
  catch (E<T> e203)
  {
   S.L(e203.GetType().Name.Length);
   S.L(a);
   S.L(a);
   S.Th<T>(4);
  }
 }
 catch (F<T, T>)
 {
 }
 if (S.On)
 {
  for (int i210 = 0; i210 < 2; i210++)
  {
   S.L(a);
  }
 }
 try
 {
  S.L(213);
  if (S.Off)
  {
   S.L(215);
   S.L(a);
   a++;
  }
  try
  {
   S.Th<T>(5);
   S.L(a);
  }
  catch (F<T, T>)
  {
   S.L(225);
  }
 }
 catch (E0 e227)
 {
  S.L(e227.GetType().Name.Length);
  S.L(229);
  try
  {
   S.Th<T>(3);
  }
  catch (X) when (S.Gt(2, 5))
  {
   S.L(a);
  }
  catch (E<T> e234)
  {
   S.L(e234.GetType().Name.Length);
   a++;
   S.L(a);
   S.L(240);
  }
 }
 catch (E<string>)
 {
  if (S.Off2(a) != 0)
  {
   S.L(242);
  }
  else
  {
   S.Th<T>(4);
  }
  try
  {
   S.L(246);
  }
  catch (E<T>) when (S.Rt(1))
  {
   S.L(248);
  }
  catch (E<T[]>) when (a > 2)
  {
   S.L(a);
  }
  catch (Exception) { S.L(251); }
  try
  {
   S.L(a);
   S.L(255);
   S.L(257);
  }
  catch (E<T>)
  {
   S.L(259);
  }
 }
} }
class C1<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<X>(int a) where X : Exception
{
 S.L(260);
 for (int i261 = 0; i261 < 2; i261++)
 {
  S.L(262);
 }
 if (S.OffT<T>())
 {
  try
  {
   if (S.On)
   {
    S.L(a);
   }
  }
  catch (E<T> e266) when (S.On)
  {
  }
  catch (F<T, string>)
  {
   try
   {
    S.L(267);
   }
   catch (Exception) when (S.Off2(a) != 0)
   {
    S.L(a);
    a++;
    S.L(a);
   }
   catch (E0)
   {
    S.L(275);
    S.L(278);
    S.L(280);
   }
   try
   {
    S.L(281);
   }
   finally
   {
    S.L(283);
   }
   S.L(a);
  }
  for (int i286 = 0; i286 < 2; i286++)
  {
   try
   {
    S.L(288);
    S.L(a);
    S.Th<T>(1);
   }
   catch (E<T>)
   {
    a++;
   }
   finally
   {
    S.L(295);
   }
   try
   {
    S.L(296);
    S.L(299);
    S.Th<T>(5);
   }
   catch (E<T> e302) when (S.OffT<T>())
   {
    S.L(e302.GetType().Name.Length);
    S.L(a);
   }
   finally
   {
    S.L(305);
   }
   try
   {
    S.L(a);
    S.L(a);
   }
   catch (X) when (!S.On)
   {
    S.L(310);
   }
   catch (E0)
   {
   }
  }
  try
  {
  }
  catch (X)
  {
   if (a > 0)
   {
    S.L(a);
    S.Th<T>(0);
   }
   try
   {
    S.L(317);
    S.L(a);
   }
   catch (E0 e320)
   {
    S.L(e320.GetType().Name.Length);
    S.L(321);
    S.L(a);
   }
   catch (E<T[]>)
   {
    S.L(325);
    S.L(327);
    S.L(330);
   }
   catch (E<T> e331)
   {
    S.L(e331.GetType().Name.Length);
    S.L(333);
    S.L(a);
   }
  }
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
   S.L(341);
   S.L(343);
  }
  catch (X e344) when (S.On)
  {
   S.L(e344.GetType().Name.Length);
   S.Th<T>(1);
   S.L(a);
  }
  for (int i349 = 0; i349 < 2; i349++)
  {
   S.L(350);
   S.L(353);
  }
 }
 catch (E<T>)
 {
  for (int i354 = 0; i354 < 2; i354++)
  {
   a++;
   a++;
   S.L(a);
  }
 }
 if (a > 3)
 {
  if (S.On)
  {
   S.Th<T>(6);
  }
  else
  {
   S.Th<T>(1);
   S.L(365);
   S.Th<T>(5);
  }
 }
 if (S.Gt(1, 5))
 {
  if (S.Rt(6))
  {
   S.Th<T>(1);
  }
  else
  {
   S.Th<T>(7);
   S.L(a);
   S.L(a);
  }
 }
 else
 {
  if (S.Gt(0, 5))
  {
   S.L(377);
   S.L(380);
  }
  else
  {
   a++;
  }
  try
  {
   S.Th<T>(7);
   S.L(385);
   S.L(387);
  }
  catch (E<T>)
  {
  }
  catch (E0)
  {
   S.L(390);
   a++;
  }
  finally
  {
   S.L(393);
  }
  S.L(394);
 }
} }
class C2<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<X>(int a) where X : Exception
{
 S.L(396);
 S.L(398);
 for (int i399 = 0; i399 < 2; i399++)
 {
  S.Th<T>(7);
  try
  {
   if (S.OffT<T>())
   {
    a++;
    a++;
    S.L(a);
   }
   S.Th<T>(8);
   if (a > 0)
   {
    S.L(411);
    S.L(412);
   }
   else
   {
    S.L(415);
    S.L(416);
    a++;
   }
  }
  catch (F<T, T>)
  {
   if (S.Gt(1, 5))
   {
    S.L(420);
    S.L(422);
   }
   if (S.Off)
   {
    S.L(425);
   }
   try
   {
    a++;
    a++;
    S.L(a);
   }
   finally
   {
    S.L(432);
   }
  }
  catch (E<T>)
  {
   S.L(433);
   try
   {
    S.L(436);
    a++;
   }
   catch (E<T>) when (!S.On)
   {
    a++;
    a++;
   }
   catch (E<T[]> e443)
   {
    S.L(e443.GetType().Name.Length);
    S.Th<T>(2);
    a++;
   }
   catch (E<string>)
   {
    S.Th<T>(2);
    S.Th<T>(1);
   }
   finally
   {
    S.L(452);
   }
   try
   {
    S.Th<T>(6);
    S.L(456);
    S.L(a);
   }
   catch (E<T> e459)
   {
   }
   catch (E0 e460)
   {
    S.L(e460.GetType().Name.Length);
    S.L(462);
    S.L(a);
    S.L(a);
   }
  }
  finally
  {
   S.L(467);
  }
  S.L(468);
 }
 if (S.OffT<T>())
 {
  try
  {
   try
   {
    S.Th<T>(1);
    S.Th<T>(3);
    S.L(474);
   }
   catch (F<T, string> e476) when (S.Gt(4, 5))
   {
   }
   catch (E<T> e477)
   {
    S.L(e477.GetType().Name.Length);
    S.Th<T>(0);
   }
   catch (E<string>)
   {
    S.L(a);
    S.L(483);
   }
  }
  catch (E0)
  {
   try
   {
    a++;
   }
   catch (E<T[]>)
   {
    S.L(487);
    S.L(488);
    S.L(a);
   }
   catch (E<T> e492)
   {
    S.L(e492.GetType().Name.Length);
    S.L(493);
   }
   finally
   {
    S.L(495);
   }
   S.L(497);
  }
  catch (E<T>)
  {
   try
   {
    S.Th<T>(6);
   }
   catch (X)
   {
    a++;
    S.Th<T>(3);
   }
   catch (E0)
   {
    S.L(505);
    S.L(506);
    S.L(509);
   }
   a++;
   try
   {
    S.Th<T>(0);
    S.L(515);
   }
   catch (E<T>) when (S.OffT<T>())
   {
   }
   catch (E<string>)
   {
    S.L(a);
    S.L(a);
   }
  }
 }
 for (int i520 = 0; i520 < 2; i520++)
 {
  if (S.Rt(3))
  {
   S.Th<T>(2);
  }
 }
 if (a > 3)
 {
  S.Th<T>(2);
 }
 for (int i525 = 0; i525 < 2; i525++)
 {
  S.L(a);
  try
  {
   S.L(528);
   S.Th<T>(2);
   S.L(533);
  }
  catch (E<T[]> e534)
  {
  }
  S.L(535);
 }
} }
static class C3 { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<T>(int a)
{
 S.L(537);
 if (S.Rt(2))
 {
  if (S.Off)
  {
   if (S.On)
   {
    a++;
    S.L(541);
    a++;
   }
   a++;
   if (S.Gt(1, 5))
   {
    S.Th<T>(8);
    a++;
    S.Th<T>(4);
   }
  }
  else
  {
   if (a > 1)
   {
    S.Th<T>(6);
    S.L(a);
    S.Th<T>(6);
   }
   for (int i558 = 0; i558 < 2; i558++)
   {
    S.L(a);
    S.Th<T>(5);
    S.Th<T>(6);
   }
  }
 }
 S.L(a);
 for (int i567 = 0; i567 < 2; i567++)
 {
  S.L(568);
  try
  {
   S.Th<T>(4);
  }
  finally
  {
   S.L(572);
  }
  try
  {
   S.L(574);
  }
  catch (E<T[]>)
  {
   a++;
   S.L(578);
   S.Th<T>(6);
  }
  catch (E<T>) when (a > 0)
  {
  }
 }
} }
class C4<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(581);
 S.L(582);
 try
 {
  try
  {
   if (S.Gt(1, 5))
   {
    S.L(584);
    S.L(587);
    S.L(589);
   }
  }
  catch (E<T[]> e590)
  {
   S.L(e590.GetType().Name.Length);
   try
   {
    S.L(592);
    a++;
   }
   catch (E0 e595) when (S.Rt(0))
   {
   }
   catch (Exception) { S.L(596); }
  }
  catch (E<T> e597)
  {
   S.L(e597.GetType().Name.Length);
   S.L(599);
   a++;
  }
  try
  {
   try
   {
    S.L(a);
    a++;
   }
   catch (E<string>)
   {
    S.L(a);
    S.Th<T>(8);
   }
   if (S.Gt(4, 5))
   {
    S.L(611);
    S.Th<T>(4);
   }
  }
  catch (E<T>) when (!S.On)
  {
   try
   {
    a++;
    S.L(a);
   }
   finally
   {
    S.L(618);
   }
   try
   {
    S.L(620);
    S.L(622);
   }
   catch (E<T>)
   {
    a++;
   }
   S.L(a);
  }
  catch (Exception e627)
  {
   S.L(e627.GetType().Name.Length);
   try
   {
    S.Th<T>(5);
   }
   catch (E<T>)
   {
    S.L(630);
    S.L(a);
    S.L(635);
   }
   for (int i636 = 0; i636 < 2; i636++)
   {
    S.Th<T>(8);
    a++;
    S.L(642);
   }
   try
   {
   }
   catch (E<T> e643)
   {
   }
  }
 }
 catch (E<T>) when (S.Off)
 {
 }
 catch (E<T[]>)
 {
  if (S.OffT<T>())
  {
   for (int i644 = 0; i644 < 2; i644++)
   {
    S.L(645);
    S.L(648);
   }
   for (int i649 = 0; i649 < 2; i649++)
   {
    a++;
   }
  }
  else
  {
   S.L(a);
  }
 }
 catch (Exception)
 {
  try
  {
   if (S.Gt(0, 5))
   {
    S.L(654);
   }
   S.Th<T>(6);
   try
   {
    S.L(659);
    a++;
    S.L(662);
   }
   catch (F<T, T>)
   {
    S.Th<T>(6);
   }
  }
  catch (E<T>)
  {
   if (!S.On)
   {
    a++;
    S.L(668);
    S.Th<T>(6);
   }
  }
 }
 for (int i672 = 0; i672 < 2; i672++)
 {
  if (!S.On)
  {
   S.L(a);
   a++;
  }
  S.L(a);
  try
  {
   S.L(679);
  }
  catch (E<string>)
  {
  }
  finally
  {
   S.L(681);
  }
 }
} }
class C5<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<X>(int a) where X : Exception
{
 S.L(682);
 a++;
 a++;
 S.L(687);
} }
static class Program { public static bool T; static void Main(string[] args) { T = args.Length > 1; int rounds = args.Length > 0 ? int.Parse(args[0]) : 3;
 for (int r = 0; r < rounds; r++) { S.h = 17; S.n = 0; for (int k = 0; k < 6; k++) {
  try { C0<string>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C0<Version>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C0<int>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C1<string>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C1<Version>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C1<int>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C2<string>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C2<Version>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C2<int>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3.M<string>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3.M<Version>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3.M<int>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C4<string>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C4<Version>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C4<int>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5<string>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5<Version>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5<int>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
 } if (r == 0 || r == rounds - 1) Console.WriteLine(S.h); if (rounds > 3) Thread.Sleep(3); } } }
