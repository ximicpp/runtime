using System; using System.Runtime.CompilerServices; using System.Threading;
class E0 : Exception { } class E<T> : Exception { } class F<T,U> : E<T> { }
static class S { public static ulong h = 17; public static int n; public static bool On => true; public static bool Off => false; public static bool Gt(int x, int y) => x > y;
 public static bool OffT<T>() => typeof(T) == typeof(int) && Off; public static bool Rt(int k) => (n++ * 7 + k) % 3 != 0;
 [MethodImpl(MethodImplOptions.NoInlining)] public static void L(int x) { h = h * 31 + (ulong)x; if (Program.T) Console.Write(x + " "); }
 [MethodImpl(MethodImplOptions.NoInlining)] public static void Th<T>(int k) { L(1000 + k); switch ((uint)(n++ + k) % 6) { case 0: throw new E<T>(); case 1: throw new F<T, string>(); case 2: throw new E0(); case 3: throw new E<object>(); } }
 public static int Off2(int x) { if (Off) return x; return 0; } public static void Die() => throw new E0(); }
static class C0 { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<T>(int a)
{
 S.L(1);
 try
 {
  if (S.Gt(3, 5))
  {
   a++;
   S.L(a);
  }
 }
 catch (E<T>)
 {
 }
 if (S.Off)
 {
  S.L(a);
 }
} }
static class C1 { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<T>(int a)
{
 S.L(8);
 try
 {
  a++;
 }
 catch (E<T> e11)
 {
  S.L(e11.GetType().Name.Length);
  try
  {
   try
   {
    S.Th<T>(7);
    S.L(15);
    S.L(17);
   }
   catch (E<T>)
   {
    S.L(a);
   }
   try
   {
    S.L(21);
    S.Th<T>(6);
   }
   catch (F<T, T> e24)
   {
    S.L(e24.GetType().Name.Length);
    S.L(26);
    a++;
   }
   catch (F<T, string>) when (a > 0)
   {
    a++;
    S.L(31);
   }
  }
  finally
  {
   S.L(33);
  }
  if (S.On)
  {
   if (S.Off)
   {
    S.Th<T>(0);
    S.L(37);
   }
  }
  else
  {
   if (S.On)
   {
    S.L(a);
    S.L(40);
    S.Th<T>(6);
   }
   if (a > 2)
   {
    S.L(44);
   }
   try
   {
    S.L(47);
    S.L(a);
   }
   finally
   {
    S.L(50);
   }
  }
 }
 if (S.Off)
 {
  S.L(51);
  try
  {
   S.Th<T>(0);
   S.L(a);
   a++;
  }
  catch (Exception)
  {
   S.L(60);
   S.L(a);
  }
  for (int i63 = 0; i63 < 2; i63++)
  {
   S.L(64);
   S.L(67);
  }
 }
 else
 {
  S.Th<T>(2);
  try
  {
   S.L(71);
   a++;
  }
  catch (Exception e74)
  {
   S.L(e74.GetType().Name.Length);
   S.Th<T>(4);
   a++;
   S.L(a);
  }
  try
  {
   S.L(82);
   a++;
  }
  finally
  {
   S.L(85);
  }
 }
} }
class C2<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<U>(int a)
{
 S.L(86);
 try
 {
  try
  {
   try
   {
    a++;
    S.L(89);
    S.L(91);
   }
   catch (E<T> e93)
   {
    S.L(e93.GetType().Name.Length);
    a++;
    S.L(97);
    S.L(a);
   }
   catch (E0)
   {
   }
   S.L(101);
  }
  catch (E<U>)
  {
   for (int i102 = 0; i102 < 2; i102++)
   {
    S.L(104);
    S.L(a);
   }
   S.L(a);
  }
 }
 catch (E<T>)
 {
  try
  {
   if (S.Rt(1))
   {
    S.L(a);
   }
   try
   {
    a++;
    S.L(a);
   }
   catch (E<string>) when (S.Rt(5))
   {
    S.L(115);
    S.Th<T>(4);
    a++;
   }
   catch (E<T>)
   {
    S.L(a);
    a++;
    S.L(125);
   }
   for (int i127 = 0; i127 < 2; i127++)
   {
    S.L(a);
   }
  }
  catch (E<T> e130)
  {
   S.L(e130.GetType().Name.Length);
   S.Th<T>(7);
  }
 }
 if (S.OffT<T>())
 {
  try
  {
   S.L(a);
   S.Th<T>(2);
  }
  catch (E<U[]>) when (a > 1)
  {
   S.Th<U>(0);
   a++;
  }
  catch (E<T>)
  {
   S.L(142);
   S.Th<T>(6);
  }
  if (S.Off)
  {
   a++;
   a++;
   S.L(a);
  }
  else
  {
   S.Th<U>(4);
   S.Th<U>(4);
  }
 }
 S.Th<T>(3);
} }
class C3<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<U>(int a)
{
 S.L(157);
 S.L(159);
 a++;
 if (S.OffT<T>())
 {
  try
  {
   S.L(a);
  }
  catch (E<U> e164)
  {
   S.L(e164.GetType().Name.Length);
   a++;
   a++;
  }
  catch (E<T[]> e169) when (S.Off2(a) != 0)
  {
   S.L(e169.GetType().Name.Length);
   S.L(170);
   S.L(173);
   S.L(a);
  }
  finally
  {
   S.L(176);
  }
  try
  {
  }
  catch (E<U>)
  {
   S.L(a);
   a++;
   S.L(182);
  }
  try
  {
   S.L(183);
   S.L(a);
   S.Th<U>(5);
  }
  finally
  {
   S.L(189);
  }
 }
 if (S.Off2(a) != 0)
 {
  a++;
  try
  {
   S.L(193);
  }
  catch (E<T> e194) when (S.Gt(0, 5))
  {
   S.L(e194.GetType().Name.Length);
   S.L(a);
   a++;
   S.Th<U>(2);
  }
  catch (E<U>)
  {
   a++;
   S.L(a);
   S.Th<T>(0);
  }
  finally
  {
   S.L(207);
  }
  try
  {
   S.L(a);
  }
  catch (E<U> e210)
  {
   S.L(e210.GetType().Name.Length);
   a++;
   S.L(214);
  }
  finally
  {
   S.L(215);
  }
 }
 else
 {
  if (!S.On)
  {
   S.L(217);
   S.Th<U>(6);
  }
  else
  {
   S.Th<T>(0);
   S.L(223);
  }
 }
 if (S.OffT<T>())
 {
  S.L(225);
  try
  {
   a++;
   S.L(229);
   S.L(230);
  }
  catch (E<string>)
  {
  }
  S.L(233);
 }
} }
class C4<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<U>(int a)
{
 S.L(234);
 if (S.On)
 {
  try
  {
  }
  catch (F<U, string>)
  {
   for (int i235 = 0; i235 < 2; i235++)
   {
    a++;
    a++;
    S.Th<U>(6);
   }
  }
  catch (E<string>) when (S.Rt(2))
  {
   try
   {
    S.L(242);
    S.L(245);
   }
   catch (Exception)
   {
    a++;
   }
   try
   {
    S.L(248);
    S.L(250);
   }
   catch (E0)
   {
    S.L(252);
    S.L(255);
   }
  }
  catch (E<U>)
  {
   try
   {
    S.L(a);
   }
   catch (E<U>)
   {
   }
   a++;
  }
  for (int i260 = 0; i260 < 2; i260++)
  {
   S.L(261);
  }
 }
 if (S.Off)
 {
  if (S.Gt(4, 5))
  {
   if (S.Off)
   {
    S.L(a);
    S.Th<T>(4);
    S.L(267);
   }
  }
  else
  {
   try
   {
   }
   catch (E<U[]>)
   {
    S.L(269);
    S.Th<T>(8);
   }
  }
  S.Th<U>(4);
  if (!S.On)
  {
   try
   {
   }
   catch (E<U[]>)
   {
    S.L(276);
    S.L(277);
    S.L(280);
   }
   catch (E<T>)
   {
    S.L(281);
    S.Th<T>(2);
   }
   try
   {
    a++;
   }
   catch (E<string> e287)
   {
    S.L(e287.GetType().Name.Length);
    a++;
   }
   finally
   {
    S.L(290);
   }
   if (S.Off2(a) != 0)
   {
    S.L(292);
    S.L(a);
    a++;
   }
   else
   {
    S.Th<U>(2);
   }
  }
 }
 S.L(299);
 if (S.Gt(2, 5))
 {
  if (S.Rt(0))
  {
   S.Th<U>(7);
   S.L(a);
   S.L(306);
  }
 }
 a++;
 for (int i309 = 0; i309 < 2; i309++)
 {
  S.L(311);
  if (S.Rt(1))
  {
   S.L(312);
   S.L(315);
   S.Th<T>(5);
  }
 }
} }
class C5<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(318);
 try
 {
  try
  {
   if (!S.On)
   {
    S.L(319);
   }
   else
   {
    a++;
    a++;
   }
   for (int i325 = 0; i325 < 2; i325++)
   {
    S.L(326);
   }
   S.L(328);
  }
  catch (E<T> e330)
  {
   S.L(e330.GetType().Name.Length);
   try
   {
    S.L(331);
   }
   finally
   {
    S.L(333);
   }
   S.L(a);
  }
  finally
  {
   S.L(336);
  }
  S.L(337);
  try
  {
   try
   {
    S.L(340);
   }
   catch (E<T>)
   {
    S.L(342);
    S.Th<T>(7);
   }
   catch (E<T[]>) when (a > 1)
   {
    a++;
   }
   finally
   {
    S.L(347);
   }
   if (S.Rt(3))
   {
    S.L(a);
    S.L(351);
   }
   try
   {
    S.Th<T>(4);
    S.L(a);
   }
   catch (F<T, string> e356)
   {
   }
   catch (E<T>)
   {
    a++;
   }
  }
  catch (E<T> e359)
  {
   S.L(e359.GetType().Name.Length);
   a++;
  }
 }
 catch (E0 e362)
 {
 }
 catch (E<T> e363)
 {
 }
 S.Th<T>(8);
 try
 {
  try
  {
   S.L(367);
  }
  finally
  {
   S.L(368);
  }
  if (S.Gt(1, 5))
  {
   S.L(369);
  }
  try
  {
   S.L(372);
   S.L(373);
   S.L(376);
  }
  catch (Exception e377)
  {
   S.L(e377.GetType().Name.Length);
   S.L(379);
   S.L(381);
   a++;
  }
 }
 catch (E<T[]>)
 {
  try
  {
   S.L(385);
  }
  catch (E0 e386) when (S.Off)
  {
   S.L(e386.GetType().Name.Length);
   S.Th<T>(1);
  }
  catch (F<T, T>)
  {
   S.Th<T>(1);
   S.Th<T>(1);
   a++;
  }
  catch (F<T, string>)
  {
   S.L(a);
   S.L(397);
   a++;
  }
  S.L(402);
  try
  {
   a++;
   S.L(405);
   S.Th<T>(8);
  }
  finally
  {
   S.L(409);
  }
 }
 try
 {
  try
  {
   a++;
   S.Th<T>(2);
  }
  catch (E<T[]> e414) when (S.Off)
  {
   S.L(e414.GetType().Name.Length);
   S.L(a);
   S.L(417);
   a++;
  }
  catch (E<T>)
  {
   S.L(422);
   S.L(423);
  }
  finally
  {
   S.L(425);
  }
 }
 catch (E<T>)
 {
  S.L(426);
 }
} }
static class Program { public static bool T; static void Main(string[] args) { T = args.Length > 1; int rounds = args.Length > 0 ? int.Parse(args[0]) : 3;
 for (int r = 0; r < rounds; r++) { S.h = 17; S.n = 0; for (int k = 0; k < 6; k++) {
  try { C0.M<string>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C0.M<Version>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C0.M<int>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C1.M<string>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C1.M<Version>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C1.M<int>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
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
