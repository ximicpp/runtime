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
 if (S.Off)
 {
  if (S.OffT<T>())
  {
   try
   {
    S.L(2);
    S.L(a);
    S.L(a);
   }
   catch (E<T[]> e8)
   {
    S.L(e8.GetType().Name.Length);
    S.L(10);
    S.L(11);
   }
  }
  S.L(14);
  try
  {
   try
   {
    S.L(15);
    S.Th<T>(8);
    a++;
   }
   catch (F<T, T>)
   {
   }
   try
   {
    S.Th<T>(0);
   }
   catch (E<T> e23)
   {
    S.L(e23.GetType().Name.Length);
    S.L(a);
   }
  }
  catch (E0 e26)
  {
   S.L(e26.GetType().Name.Length);
   if (S.Off)
   {
    S.L(27);
    S.L(a);
   }
   else
   {
    S.Th<T>(3);
    S.L(34);
    S.L(a);
   }
   S.L(37);
  }
 }
 else
 {
  if (S.Rt(5))
  {
   try
   {
    S.L(a);
    S.L(41);
    S.L(a);
   }
   catch (E<T>)
   {
    S.L(a);
    S.L(47);
    S.L(50);
   }
   catch (X e51)
   {
    S.L(e51.GetType().Name.Length);
    S.Th<T>(1);
    S.L(55);
    a++;
   }
   finally
   {
    S.L(58);
   }
   a++;
   S.Th<T>(6);
  }
 }
 S.L(a);
} }
class C1<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<U>(int a)
{
 S.L(65);
 if (a > 1)
 {
  if (S.Off)
  {
   try
   {
    a++;
    S.L(69);
   }
   catch (E<T>)
   {
    a++;
    S.L(73);
   }
   catch (E<U[]>)
   {
    S.L(a);
    a++;
   }
   S.Th<U>(0);
   S.L(81);
  }
  try
  {
   if (S.Rt(7))
   {
    S.L(83);
   }
   else
   {
    S.Th<T>(7);
   }
   try
   {
    S.Th<U>(4);
    S.L(88);
    S.Th<U>(4);
   }
   catch (E<U[]> e92)
   {
    S.L(e92.GetType().Name.Length);
    S.L(94);
    S.Th<T>(7);
    S.L(97);
   }
   catch (E<U>)
   {
    S.L(100);
   }
   finally
   {
    S.L(101);
   }
  }
  catch (Exception e102)
  {
   S.L(e102.GetType().Name.Length);
   if (S.OffT<U>())
   {
    S.L(a);
   }
  }
 }
 if (S.On)
 {
  S.L(a);
  try
  {
   S.L(107);
   S.L(109);
   a++;
  }
  catch (Exception e113)
  {
   S.L(e113.GetType().Name.Length);
   S.L(a);
   S.L(a);
   S.L(118);
  }
 }
 if (S.OffT<T>())
 {
  S.L(121);
  try
  {
   S.L(a);
  }
  catch (F<T, T>)
  {
   S.L(124);
  }
  S.L(127);
 }
 else
 {
  if (a > 3)
  {
   S.L(a);
   S.L(130);
  }
  S.Th<T>(2);
 }
} }
class C2<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(134);
 try
 {
  S.L(a);
  try
  {
   S.L(138);
  }
  catch (E<T>)
  {
   S.L(139);
   S.L(142);
   try
   {
    S.L(a);
    S.L(145);
   }
   catch (E<T>)
   {
    a++;
    S.L(150);
   }
   catch (E<T[]>)
   {
    S.L(151);
    a++;
   }
  }
  finally
  {
   S.L(155);
  }
  if (S.Off2(a) != 0)
  {
   S.L(157);
   S.L(a);
   try
   {
    S.L(161);
    S.L(a);
   }
   catch (Exception e164)
   {
    S.L(e164.GetType().Name.Length);
    S.L(a);
    S.L(167);
    S.L(a);
   }
  }
 }
 catch (E0 e171) when (a > 3)
 {
  S.L(e171.GetType().Name.Length);
  S.L(173);
 }
 catch (Exception) { S.L(174); }
 S.Th<T>(6);
 try
 {
  if (a > 3)
  {
   if (!S.On)
   {
    a++;
    S.L(179);
    a++;
   }
   else
   {
    S.Th<T>(8);
   }
   S.L(a);
  }
  else
  {
   for (int i187 = 0; i187 < 2; i187++)
   {
    S.L(a);
    S.L(a);
    S.L(192);
   }
   for (int i194 = 0; i194 < 2; i194++)
   {
    S.Th<T>(3);
   }
   try
   {
    S.L(197);
    S.L(200);
   }
   catch (E<T>)
   {
    a++;
   }
   catch (E0)
   {
    a++;
    S.L(206);
    S.L(207);
   }
  }
 }
 catch (E<string>)
 {
  try
  {
   try
   {
    S.L(a);
   }
   catch (F<T, string>)
   {
    S.L(212);
   }
   catch (F<T, T> e213)
   {
    S.L(e213.GetType().Name.Length);
    a++;
    S.L(a);
   }
   finally
   {
    S.L(218);
   }
   a++;
  }
  catch (E<T>)
  {
  }
  finally
  {
   S.L(221);
  }
  try
  {
   if (S.Off2(a) != 0)
   {
    S.L(222);
    a++;
    S.Th<T>(0);
   }
   try
   {
    S.L(228);
    S.Th<T>(7);
    S.Th<T>(8);
   }
   catch (E<T>)
   {
   }
   catch (E<string> e234) when (a > 3)
   {
    S.L(e234.GetType().Name.Length);
    S.L(a);
    a++;
    S.L(240);
   }
   catch (Exception)
   {
    S.Th<T>(6);
    S.L(a);
   }
   if (S.OffT<T>())
   {
    S.Th<T>(3);
    S.L(247);
    S.L(a);
   }
   else
   {
    S.L(a);
    S.L(253);
    S.Th<T>(8);
   }
  }
  catch (E<T> e257) when (S.Off)
  {
   S.L(e257.GetType().Name.Length);
   if (S.Off)
   {
    S.L(a);
   }
   S.L(260);
  }
  catch (Exception) { S.L(262); }
  try
  {
   S.L(264);
   S.L(266);
  }
  catch (E<T[]> e267)
  {
  }
  catch (E<T>)
  {
   if (S.Off2(a) != 0)
   {
    S.L(a);
   }
   else
   {
    S.Th<T>(6);
    S.L(273);
   }
  }
 }
 try
 {
  try
  {
   S.L(a);
  }
  catch (E<T>) when (S.Gt(2, 5))
  {
   S.L(277);
   S.L(278);
   S.Th<T>(1);
  }
  catch (Exception) { S.L(282); }
  if (a > 3)
  {
   S.L(a);
   S.L(a);
   S.Th<T>(8);
  }
 }
 catch (E0) when (S.On)
 {
  if (!S.On)
  {
   S.L(290);
   S.L(a);
  }
  for (int i293 = 0; i293 < 2; i293++)
  {
   S.L(295);
  }
 }
 catch (E<T[]> e296)
 {
  S.L(e296.GetType().Name.Length);
  S.L(a);
  if (a > 3)
  {
   S.L(300);
   S.Th<T>(1);
   S.L(a);
  }
  else
  {
   S.L(306);
   S.L(308);
   a++;
  }
 }
 if (S.Off)
 {
  try
  {
   S.L(312);
   S.L(a);
  }
  catch (E<T>) when (a > 0)
  {
   S.L(a);
   S.L(318);
   S.L(320);
  }
  catch (F<T, string>)
  {
  }
  catch (E<T> e321)
  {
   S.L(e321.GetType().Name.Length);
   S.Th<T>(0);
  }
  for (int i324 = 0; i324 < 2; i324++)
  {
   S.Th<T>(2);
   a++;
   S.L(330);
  }
  if (a > 1)
  {
   a++;
   S.L(a);
   S.Th<T>(2);
  }
 }
 for (int i337 = 0; i337 < 2; i337++)
 {
  if (S.On)
  {
   a++;
  }
  else
  {
   S.Th<T>(4);
   S.Th<T>(3);
  }
  try
  {
   S.L(345);
   S.Th<T>(0);
   S.L(349);
  }
  catch (E<T> e350)
  {
   S.L(e350.GetType().Name.Length);
   S.L(a);
   S.L(354);
  }
  if (S.Rt(4))
  {
   S.L(a);
   S.L(358);
   a++;
  }
 }
} }
static class C3 { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<T>(int a)
{
 S.L(361);
 for (int i362 = 0; i362 < 2; i362++)
 {
  try
  {
   try
   {
    S.Th<T>(3);
    S.Th<T>(2);
    a++;
   }
   finally
   {
    S.L(369);
   }
  }
  catch (F<T, string>)
  {
   a++;
   S.L(a);
   a++;
  }
  finally
  {
   S.L(376);
  }
 }
 try
 {
  if (S.Gt(0, 5))
  {
   S.Th<T>(5);
  }
 }
 catch (Exception)
 {
  if (S.Off)
  {
   a++;
   S.L(382);
  }
 }
 S.L(a);
 try
 {
  if (S.OffT<T>())
  {
   a++;
   S.L(388);
   a++;
  }
  if (S.Off2(a) != 0)
  {
   a++;
   S.L(393);
   S.L(396);
  }
  else
  {
   S.L(a);
   S.L(400);
   S.L(402);
  }
  try
  {
  }
  catch (E<T> e403) when (S.Rt(6))
  {
   S.L(e403.GetType().Name.Length);
   S.Th<T>(0);
   S.L(406);
   S.L(409);
  }
  catch (Exception)
  {
   S.L(410);
  }
  finally
  {
   S.L(412);
  }
 }
 catch (F<T, string>)
 {
  try
  {
   S.L(413);
  }
  catch (E0)
  {
   S.L(415);
   a++;
  }
  finally
  {
   S.L(419);
  }
  if (S.On)
  {
   a++;
   S.L(a);
  }
 }
 catch (E<T[]> e424)
 {
  S.L(e424.GetType().Name.Length);
  try
  {
   a++;
   a++;
   S.L(429);
  }
  catch (E<T>)
  {
   S.L(431);
   S.L(a);
   S.L(a);
  }
  S.L(a);
 }
 catch (E<T>)
 {
 }
} }
class C4<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<U>(int a)
{
 S.L(439);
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
    a++;
    S.L(447);
    S.L(449);
   }
  }
  catch (E<U> e450)
  {
   S.L(e450.GetType().Name.Length);
   a++;
  }
  catch (E<string> e453) when (S.Off)
  {
   S.L(e453.GetType().Name.Length);
   try
   {
    S.L(a);
   }
   catch (E<T> e456)
   {
    S.L(e456.GetType().Name.Length);
    S.L(a);
    a++;
    S.L(462);
   }
   catch (E<U> e463)
   {
    S.L(e463.GetType().Name.Length);
    S.Th<T>(8);
    S.L(a);
   }
  }
  finally
  {
   S.L(468);
  }
  try
  {
   try
   {
    S.Th<T>(5);
   }
   catch (E<string> e471)
   {
   }
   S.Th<U>(6);
   try
   {
    S.L(a);
    S.L(476);
   }
   catch (E<U[]>)
   {
    S.L(a);
   }
  }
  catch (E<T> e480)
  {
   S.L(e480.GetType().Name.Length);
   try
   {
    S.L(a);
   }
   catch (E0)
   {
    S.L(483);
    a++;
    S.Th<U>(0);
   }
   catch (E<T[]>)
   {
    S.L(a);
    S.Th<T>(5);
    S.L(a);
   }
   catch (E<T> e495)
   {
    S.L(e495.GetType().Name.Length);
    S.L(a);
    S.L(a);
    S.Th<T>(0);
   }
   try
   {
    a++;
    S.L(505);
   }
   catch (E<U>)
   {
    a++;
   }
   catch (E<T[]> e508)
   {
    S.L(e508.GetType().Name.Length);
    S.Th<U>(0);
    S.L(a);
   }
   catch (Exception)
   {
   }
   if (a > 1)
   {
    S.L(513);
   }
  }
  try
  {
   S.Th<T>(8);
   try
   {
    a++;
    a++;
    S.Th<T>(3);
   }
   catch (E<T[]>) when (S.Off)
   {
   }
   catch (E<T> e523)
   {
    S.L(e523.GetType().Name.Length);
    a++;
   }
  }
  catch (E<U>)
  {
   try
   {
    S.L(a);
    a++;
   }
   catch (Exception)
   {
    S.L(530);
    a++;
   }
   S.L(534);
  }
 }
 catch (Exception)
 {
  try
  {
   try
   {
    S.L(536);
   }
   catch (E<T>)
   {
    S.L(538);
    S.Th<U>(3);
    S.L(542);
   }
   catch (E<U[]>)
   {
    a++;
    S.L(546);
    S.L(548);
   }
   try
   {
    S.L(550);
   }
   catch (E<T>)
   {
    S.Th<U>(2);
   }
   S.Th<U>(8);
  }
  catch (E<U>)
  {
   try
   {
    S.Th<T>(1);
    S.L(559);
    S.Th<U>(7);
   }
   catch (E<T>)
   {
    S.Th<T>(6);
    a++;
   }
   finally
   {
    S.L(566);
   }
  }
  a++;
 }
 finally
 {
  S.L(569);
 }
 try
 {
  if (S.Rt(0))
  {
   S.L(a);
   S.L(a);
   S.L(a);
  }
  for (int i576 = 0; i576 < 2; i576++)
  {
   a++;
  }
 }
 catch (E<U[]>)
 {
  if (a > 3)
  {
   S.L(580);
   S.L(581);
  }
  else
  {
   S.Th<T>(8);
  }
  try
  {
   S.L(586);
   a++;
   a++;
  }
  finally
  {
   S.L(591);
  }
  try
  {
   a++;
  }
  catch (F<U, string>)
  {
   S.Th<U>(2);
   a++;
   S.Th<U>(3);
  }
 }
 catch (Exception) when (S.OffT<T>())
 {
  if (S.On)
  {
   S.L(600);
   a++;
  }
  else
  {
   S.L(a);
   S.L(a);
   S.L(a);
  }
 }
} }
class C5<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(610);
 S.L(611);
 if (S.Off)
 {
  try
  {
   try
   {
    a++;
    S.L(615);
   }
   catch (E0) when (S.Gt(4, 5))
   {
   }
   catch (Exception) { S.L(617); }
   S.Th<T>(0);
   S.L(621);
  }
  catch (E<T> e622)
  {
   S.L(e622.GetType().Name.Length);
   if (S.Gt(0, 5))
   {
    S.L(a);
    a++;
    S.L(628);
   }
   if (S.On)
   {
    S.L(630);
    S.L(631);
    S.L(a);
   }
  }
  finally
  {
   S.L(635);
  }
  S.L(a);
  if (S.On)
  {
   a++;
   for (int i640 = 0; i640 < 2; i640++)
   {
    S.Th<T>(3);
   }
   S.L(644);
  }
 }
 for (int i645 = 0; i645 < 2; i645++)
 {
  S.L(647);
  try
  {
   a++;
   S.L(651);
   try
   {
    a++;
    S.L(655);
   }
   catch (E<T[]> e656)
   {
    S.L(e656.GetType().Name.Length);
    S.Th<T>(1);
   }
  }
  catch (F<T, string> e659)
  {
   S.L(e659.GetType().Name.Length);
   S.Th<T>(8);
   try
   {
    a++;
    S.Th<T>(3);
    S.Th<T>(5);
   }
   catch (E<T>)
   {
    S.Th<T>(1);
    a++;
   }
   catch (Exception)
   {
    a++;
   }
   S.L(a);
  }
 }
 try
 {
  for (int i676 = 0; i676 < 2; i676++)
  {
   a++;
  }
  S.Th<T>(4);
  S.L(a);
 }
 catch (E<T[]>) when (S.OffT<T>())
 {
  try
  {
   S.L(683);
   S.L(685);
  }
  catch (E<T> e687)
  {
   S.L(e687.GetType().Name.Length);
   S.Th<T>(0);
   S.Th<T>(2);
  }
  catch (E<T[]>)
  {
   S.L(693);
   S.Th<T>(2);
  }
  S.Th<T>(3);
 }
 catch (Exception) { S.L(698); }
 for (int i699 = 0; i699 < 2; i699++)
 {
  S.L(a);
  if (S.Off2(a) != 0)
  {
   S.Th<T>(2);
  }
  S.L(704);
 }
 if (!S.On)
 {
  S.L(707);
 }
} }
static class Program { public static bool T; static void Main(string[] args) { T = args.Length > 1; int rounds = args.Length > 0 ? int.Parse(args[0]) : 3;
 for (int r = 0; r < rounds; r++) { S.h = 17; S.n = 0; for (int k = 0; k < 6; k++) {
  try { C0<string>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C0<Version>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C0<int>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C1<string>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C1<Version>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C1<int>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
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
