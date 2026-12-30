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
 if (a > 1)
 {
  try
  {
   if (S.Gt(0, 5))
   {
    S.L(2);
   }
   try
   {
   }
   catch (E<T>)
   {
    S.L(5);
    S.Th<T>(7);
    S.L(8);
   }
   catch (E<T[]> e10)
   {
    S.L(e10.GetType().Name.Length);
    a++;
    S.Th<T>(5);
   }
   finally
   {
    S.L(15);
   }
  }
  catch (F<T, T>) when (S.Off)
  {
   try
   {
    S.L(a);
    S.Th<T>(7);
    a++;
   }
   catch (E<T>)
   {
    S.Th<T>(5);
    S.L(25);
   }
   for (int i26 = 0; i26 < 2; i26++)
   {
    S.L(28);
    S.L(29);
   }
   try
   {
    S.L(a);
    S.L(34);
   }
   catch (E<T>)
   {
    S.Th<T>(8);
    S.L(a);
    S.L(40);
   }
  }
  catch (F<T, string>)
  {
   a++;
   try
   {
    S.L(a);
    S.Th<T>(2);
    S.L(47);
   }
   catch (E<T>) when (S.Rt(1))
   {
    S.Th<T>(7);
   }
   catch (E<T[]>)
   {
    S.L(a);
    S.L(53);
   }
   catch (E<T>)
   {
    S.L(55);
   }
  }
  catch (Exception)
  {
   try
   {
    S.L(58);
   }
   catch (F<T, string>)
   {
    a++;
    S.L(a);
   }
   catch (E<string> e63) when (S.Gt(4, 5))
   {
    S.L(e63.GetType().Name.Length);
    a++;
    a++;
   }
  }
  for (int i68 = 0; i68 < 2; i68++)
  {
   if (S.OffT<T>())
   {
    S.L(a);
    S.Th<T>(5);
   }
   if (S.Gt(3, 5))
   {
    S.L(a);
    S.L(a);
   }
   else
   {
    S.L(78);
    S.L(79);
    S.L(a);
   }
   try
   {
    S.L(84);
    S.Th<T>(4);
    S.L(a);
   }
   catch (E<T[]> e89)
   {
    S.L(e89.GetType().Name.Length);
    S.L(a);
    S.L(93);
   }
  }
  try
  {
   for (int i94 = 0; i94 < 2; i94++)
   {
    S.Th<T>(0);
    S.L(a);
    a++;
   }
   try
   {
    S.Th<T>(4);
    S.Th<T>(8);
   }
   catch (E<T[]>)
   {
    a++;
   }
   try
   {
    S.L(108);
   }
   catch (E<T>)
   {
    S.L(a);
    a++;
   }
  }
  catch (E<T>) when (!S.On)
  {
   if (S.Gt(1, 5))
   {
    S.L(114);
   }
   try
   {
   }
   catch (E<string> e115)
   {
    S.L(e115.GetType().Name.Length);
    S.L(117);
    S.L(118);
    S.L(120);
   }
   catch (E<T> e122)
   {
    S.L(e122.GetType().Name.Length);
    S.L(124);
    S.L(125);
   }
   if (S.Rt(3))
   {
    S.Th<T>(0);
    S.L(129);
    S.L(132);
   }
   else
   {
    a++;
    S.L(135);
    a++;
   }
  }
  catch (F<T, string> e139)
  {
   S.L(e139.GetType().Name.Length);
   try
   {
    S.L(140);
    a++;
    S.Th<T>(1);
   }
   catch (F<T, string> e146)
   {
    S.L(e146.GetType().Name.Length);
    a++;
    S.L(150);
    S.L(a);
   }
   catch (E<T[]>)
   {
    S.Th<T>(8);
   }
   S.L(a);
   for (int i157 = 0; i157 < 2; i157++)
   {
    S.L(158);
    S.Th<T>(7);
   }
  }
 }
 if (S.OffT<T>())
 {
  for (int i162 = 0; i162 < 2; i162++)
  {
   try
   {
    S.L(163);
    S.L(166);
   }
   catch (E<string> e167)
   {
   }
   catch (Exception)
   {
   }
  }
 }
 if (S.On)
 {
  for (int i168 = 0; i168 < 2; i168++)
  {
   if (S.Gt(0, 5))
   {
    S.Th<T>(0);
    S.L(171);
   }
   if (S.Gt(3, 5))
   {
    a++;
    a++;
    a++;
   }
  }
 }
 else
 {
  if (S.Gt(4, 5))
  {
   if (a > 3)
   {
    S.L(179);
   }
  }
  else
  {
   try
   {
    S.L(182);
    S.L(183);
   }
   catch (E<T> e185) when (!S.On)
   {
   }
   catch (E<T>)
   {
    S.Th<T>(4);
   }
  }
  try
  {
   if (S.Off)
   {
    S.Th<T>(2);
   }
   else
   {
    S.L(191);
    S.L(a);
   }
   if (S.Off)
   {
    S.Th<T>(3);
   }
  }
  catch (E<T[]>)
  {
   try
   {
    a++;
   }
   finally
   {
    S.L(198);
   }
  }
  finally
  {
   S.L(199);
  }
 }
 try
 {
  if (S.Off2(a) != 0)
  {
   a++;
  }
  try
  {
   S.Th<T>(2);
   S.L(204);
   S.Th<T>(0);
  }
  catch (E<T[]>)
  {
   a++;
  }
  catch (Exception e210) when (S.Off)
  {
   S.L(e210.GetType().Name.Length);
   S.L(212);
   a++;
   S.L(216);
  }
  catch (E<T>)
  {
   a++;
   S.L(220);
   a++;
  }
 }
 catch (E<T[]> e223)
 {
  S.L(e223.GetType().Name.Length);
  try
  {
   S.L(224);
   S.L(226);
   S.L(228);
  }
  catch (F<T, T>)
  {
   S.Th<T>(6);
   S.L(232);
   S.Th<T>(1);
  }
  catch (Exception)
  {
   S.L(a);
   a++;
   S.Th<T>(5);
  }
  a++;
  try
  {
  }
  catch (E<T> e244)
  {
   S.L(e244.GetType().Name.Length);
   S.L(246);
  }
 }
 a++;
 if (S.Rt(0))
 {
  if (S.Rt(5))
  {
   S.Th<T>(3);
   S.L(251);
  }
  if (S.Off2(a) != 0)
  {
   S.L(253);
  }
  try
  {
   S.L(a);
   S.L(258);
   S.Th<T>(1);
  }
  catch (E<T[]>) when (a > 1)
  {
   S.L(262);
  }
  catch (Exception) { S.L(263); }
 }
 else
 {
  try
  {
   S.L(264);
  }
  catch (E<T>)
  {
   S.Th<T>(8);
   S.L(a);
  }
  catch (E<T[]>)
  {
   S.L(270);
   S.Th<T>(5);
  }
  finally
  {
   S.L(274);
  }
 }
} }
class C1<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(275);
 try
 {
  for (int i276 = 0; i276 < 2; i276++)
  {
   a++;
  }
  try
  {
   if (S.Off)
   {
    S.L(280);
    S.L(a);
    S.L(283);
   }
  }
  catch (E<T> e285)
  {
   S.L(e285.GetType().Name.Length);
   S.L(286);
   try
   {
    S.Th<T>(0);
    a++;
    S.L(292);
   }
   catch (F<T, string> e294)
   {
    S.L(e294.GetType().Name.Length);
    S.L(a);
    S.Th<T>(5);
   }
   catch (E<T[]>)
   {
    S.Th<T>(0);
    S.Th<T>(0);
    S.L(303);
   }
   if (S.Gt(2, 5))
   {
    S.Th<T>(8);
    a++;
    a++;
   }
  }
  if (!S.On)
  {
   if (S.Off)
   {
    a++;
    S.L(313);
    S.L(a);
   }
   try
   {
    S.L(a);
    S.L(319);
   }
   catch (E<T>)
   {
   }
  }
 }
 catch (E<T>)
 {
  S.L(a);
  S.L(a);
 }
 catch (Exception e325)
 {
  S.L(e325.GetType().Name.Length);
  a++;
 }
 try
 {
  if (!S.On)
  {
   S.L(a);
  }
  try
  {
   S.L(331);
  }
  catch (E<string>)
  {
   S.L(333);
   for (int i334 = 0; i334 < 2; i334++)
   {
    S.L(a);
   }
  }
 }
 catch (Exception)
 {
  if (a > 0)
  {
   try
   {
    a++;
    a++;
    S.Th<T>(5);
   }
   catch (E<T> e343)
   {
    S.L(e343.GetType().Name.Length);
    S.L(a);
   }
   try
   {
    S.L(347);
    S.L(349);
   }
   finally
   {
    S.L(350);
   }
  }
  else
  {
   if (S.Gt(3, 5))
   {
    S.L(351);
    S.L(353);
   }
  }
  for (int i355 = 0; i355 < 2; i355++)
  {
   try
   {
    S.L(a);
   }
   catch (E<T>)
   {
   }
   try
   {
    S.L(a);
   }
   finally
   {
    S.L(360);
   }
  }
  if (S.OffT<T>())
  {
   try
   {
    S.Th<T>(6);
    S.L(363);
   }
   catch (E<T[]>)
   {
    S.L(365);
    a++;
   }
   catch (E<T>)
   {
    S.L(370);
    S.L(372);
   }
  }
 }
 if (S.Off)
 {
  try
  {
   S.L(374);
   S.L(376);
   a++;
  }
  catch (E<string> e379)
  {
   S.L(e379.GetType().Name.Length);
   S.L(381);
  }
  catch (E<T[]>)
  {
   S.L(383);
  }
  catch (E<T> e384)
  {
   S.L(e384.GetType().Name.Length);
   S.L(386);
  }
  finally
  {
   S.L(387);
  }
 }
} }
class C2<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<U>(int a)
{
 S.L(388);
 try
 {
  S.L(389);
 }
 catch (E<T[]> e391)
 {
  S.L(e391.GetType().Name.Length);
  a++;
  try
  {
   if (S.Gt(4, 5))
   {
    a++;
   }
   else
   {
    a++;
   }
   try
   {
   }
   catch (E<U> e398)
   {
    S.L(e398.GetType().Name.Length);
    S.L(400);
   }
   S.L(402);
  }
  finally
  {
   S.L(403);
  }
 }
 a++;
} }
class C3<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(406);
 S.L(407);
 try
 {
  try
  {
   S.L(409);
  }
  catch (F<T, T>)
  {
   S.Th<T>(3);
  }
  try
  {
   S.L(413);
  }
  catch (E<T>) when (S.OffT<T>())
  {
   S.Th<T>(7);
   S.L(a);
   S.Th<T>(5);
  }
  catch (E<string> e421) when (S.Gt(1, 5))
  {
   S.L(e421.GetType().Name.Length);
   S.L(423);
   S.L(424);
  }
  catch (Exception e426)
  {
  }
 }
 catch (E0)
 {
  S.Th<T>(8);
  if (!S.On)
  {
   S.Th<T>(3);
   S.L(432);
  }
  else
  {
   S.Th<T>(8);
   S.Th<T>(2);
  }
  if (S.Gt(2, 5))
  {
   S.L(438);
   S.L(439);
   a++;
  }
 }
 try
 {
 }
 catch (E<T[]>)
 {
  a++;
  if (S.OffT<T>())
  {
   S.L(a);
   a++;
  }
  else
  {
   S.L(449);
   S.L(a);
   a++;
  }
  try
  {
  }
  catch (E<T> e455)
  {
  }
 }
} }
class C4<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(456);
 S.L(458);
 try
 {
  if (a > 1)
  {
   try
   {
    S.L(460);
    S.Th<T>(8);
    S.L(463);
   }
   catch (F<T, string> e465) when (a > 0)
   {
    S.L(e465.GetType().Name.Length);
    S.L(a);
    S.L(469);
    S.Th<T>(6);
   }
   catch (E<T>)
   {
    S.L(a);
    S.Th<T>(4);
    S.L(a);
   }
   if (S.Off)
   {
    a++;
   }
   else
   {
    S.L(481);
    S.Th<T>(0);
    a++;
   }
   if (!S.On)
   {
    S.L(486);
    S.L(489);
    S.Th<T>(1);
   }
  }
 }
 catch (E<T> e492)
 {
  S.L(e492.GetType().Name.Length);
  try
  {
   try
   {
    S.L(a);
    S.L(496);
    S.L(497);
   }
   catch (E<T[]>)
   {
    S.L(a);
    S.L(a);
    S.L(a);
   }
   catch (E0)
   {
    S.L(505);
   }
   finally
   {
    S.L(507);
   }
  }
  catch (E<string> e508)
  {
  }
  catch (E<T[]> e509)
  {
   S.L(e509.GetType().Name.Length);
   if (!S.On)
   {
    S.L(511);
    S.L(513);
    S.L(a);
   }
   for (int i516 = 0; i516 < 2; i516++)
   {
    S.L(517);
    S.L(a);
   }
  }
 }
 if (a > 2)
 {
  S.L(a);
 }
 try
 {
  for (int i523 = 0; i523 < 2; i523++)
  {
   S.L(525);
   S.L(a);
  }
  try
  {
   S.Th<T>(1);
  }
  catch (F<T, T>)
  {
   S.L(531);
   S.L(532);
   S.L(534);
  }
  catch (E<string> e536) when (S.OffT<T>())
  {
   S.L(e536.GetType().Name.Length);
   S.Th<T>(5);
   S.L(540);
   a++;
  }
  catch (E<T> e543) when (S.Off2(a) != 0)
  {
   S.L(e543.GetType().Name.Length);
   a++;
  }
 }
 catch (E<T[]>) when (S.Gt(4, 5))
 {
  a++;
 }
 catch (Exception) { S.L(548); }
} }
class C5<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(549);
 if (S.Off2(a) != 0)
 {
  if (S.Rt(0))
  {
   S.L(550);
   try
   {
    a++;
    S.L(a);
   }
   catch (E<T[]> e556)
   {
    S.L(e556.GetType().Name.Length);
    a++;
    S.Th<T>(5);
   }
   try
   {
    a++;
   }
   catch (E<string>)
   {
    S.L(563);
    S.L(566);
    a++;
   }
  }
  a++;
 }
 try
 {
  try
  {
  }
  catch (E<T[]>)
  {
   try
   {
    S.L(a);
   }
   catch (E<T>)
   {
    S.Th<T>(1);
   }
   for (int i575 = 0; i575 < 2; i575++)
   {
    S.L(577);
    a++;
    S.L(581);
   }
  }
  catch (E<T>) when (a > 3)
  {
   for (int i582 = 0; i582 < 2; i582++)
   {
    S.Th<T>(7);
   }
   for (int i585 = 0; i585 < 2; i585++)
   {
    S.Th<T>(6);
    a++;
    a++;
   }
  }
  catch (Exception)
  {
   try
   {
    S.L(592);
    S.Th<T>(2);
    S.L(a);
   }
   finally
   {
    S.L(598);
   }
  }
  if (S.Off)
  {
   S.Th<T>(7);
  }
  else
  {
   S.L(602);
  }
 }
 catch (Exception)
 {
 }
 finally
 {
  S.L(603);
 }
 if (S.Off)
 {
  try
  {
   S.L(a);
   S.L(607);
   S.L(a);
  }
  catch (E<T>)
  {
   S.L(a);
   a++;
   a++;
  }
 }
 try
 {
  try
  {
   S.Th<T>(0);
  }
  finally
  {
   S.L(618);
  }
  if (S.Off)
  {
   S.Th<T>(5);
   S.L(622);
  }
  try
  {
   S.L(624);
   S.Th<T>(0);
   S.L(627);
  }
  finally
  {
   S.L(629);
  }
 }
 catch (E0 e630)
 {
  S.L(e630.GetType().Name.Length);
  try
  {
   S.L(632);
  }
  catch (E0)
  {
   S.L(634);
   S.L(636);
   S.L(638);
  }
  catch (F<T, string>)
  {
   S.L(639);
   a++;
  }
  catch (E<T>)
  {
   S.L(643);
   S.Th<T>(3);
   a++;
  }
  finally
  {
   S.L(649);
  }
  try
  {
   S.L(651);
  }
  catch (E<T> e652) when (S.Rt(1))
  {
   S.L(e652.GetType().Name.Length);
   S.L(654);
   S.Th<T>(6);
   S.L(657);
  }
  catch (E<T>)
  {
   S.Th<T>(5);
   a++;
  }
  catch (E<T[]> e663)
  {
  }
  try
  {
   S.L(664);
   S.L(667);
  }
  catch (E<T[]> e668)
  {
   S.L(e668.GetType().Name.Length);
   S.L(a);
   S.L(672);
   S.L(674);
  }
  finally
  {
   S.L(675);
  }
 }
 catch (E<T>)
 {
  try
  {
   S.L(677);
   S.L(a);
  }
  finally
  {
   S.L(680);
  }
 }
 finally
 {
  S.L(681);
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
