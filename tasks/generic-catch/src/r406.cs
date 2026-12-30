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
  S.Th<T>(1);
  try
  {
   S.L(a);
  }
  catch (F<T, T>)
  {
  }
  finally
  {
   S.L(6);
  }
  S.L(a);
 }
 catch (E<T>)
 {
  if (S.Off)
  {
   if (S.Off)
   {
    S.L(10);
    S.L(11);
    S.L(13);
   }
  }
 }
 a++;
 S.Th<T>(0);
 try
 {
 }
 catch (E<T[]> e19)
 {
  S.L(e19.GetType().Name.Length);
  try
  {
   S.Th<T>(7);
   S.L(23);
  }
  catch (X e24)
  {
   S.L(e24.GetType().Name.Length);
   S.Th<T>(1);
   S.Th<T>(8);
   a++;
  }
  catch (Exception e31)
  {
   S.L(e31.GetType().Name.Length);
   a++;
  }
 }
} }
class C1<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<X>(int a) where X : Exception
{
 S.L(34);
 try
 {
  S.L(35);
 }
 catch (E<T>)
 {
 }
 try
 {
  try
  {
   try
   {
    S.Th<T>(0);
   }
   catch (F<T, T>)
   {
   }
   catch (F<T, string>)
   {
    S.Th<T>(7);
   }
   for (int i41 = 0; i41 < 2; i41++)
   {
    S.L(a);
    S.L(45);
   }
  }
  catch (E<T[]> e46)
  {
   S.L(e46.GetType().Name.Length);
   try
   {
    S.L(48);
   }
   catch (Exception)
   {
    S.Th<T>(0);
    S.L(a);
    S.L(a);
   }
   if (a > 1)
   {
    a++;
    S.Th<T>(8);
    S.L(60);
   }
   try
   {
    S.L(62);
    S.L(a);
   }
   catch (X)
   {
    a++;
   }
  }
  if (S.Off2(a) != 0)
  {
   try
   {
    S.L(a);
    S.L(69);
   }
   catch (E<T>)
   {
    S.Th<T>(7);
    S.L(73);
    a++;
   }
   try
   {
   }
   catch (F<T, T>)
   {
    S.L(77);
    S.L(a);
    a++;
   }
   catch (E<T[]>)
   {
    a++;
    S.Th<T>(2);
    S.Th<T>(8);
   }
  }
  else
  {
   S.L(a);
   if (S.Gt(2, 5))
   {
    a++;
    S.L(94);
    S.L(a);
   }
   else
   {
    S.L(97);
   }
  }
 }
 catch (F<T, string>) when (S.OffT<T>())
 {
  if (!S.On)
  {
   S.Th<T>(3);
   if (!S.On)
   {
    S.Th<T>(4);
    S.L(a);
    S.Th<T>(6);
   }
  }
  S.L(a);
  for (int i109 = 0; i109 < 2; i109++)
  {
   try
   {
    a++;
    S.L(112);
   }
   catch (X)
   {
    S.L(114);
   }
  }
 }
 catch (Exception) { S.L(116); }
 try
 {
  try
  {
   a++;
  }
  catch (X e119) when (S.Gt(0, 5))
  {
   S.L(e119.GetType().Name.Length);
   S.Th<T>(3);
  }
  catch (E<T[]>)
  {
   S.L(122);
   S.L(124);
   a++;
  }
  catch (E<T> e128)
  {
   S.L(e128.GetType().Name.Length);
   S.L(129);
   S.L(132);
   S.Th<T>(7);
  }
  try
  {
   S.Th<T>(8);
   S.L(137);
   S.L(139);
  }
  catch (F<T, string> e141) when (S.Off)
  {
   S.L(e141.GetType().Name.Length);
   S.L(142);
   S.L(145);
  }
  finally
  {
   S.L(146);
  }
 }
 catch (E0)
 {
  try
  {
   S.L(148);
  }
  catch (E<T> e149)
  {
  }
  a++;
  if (S.Rt(6))
  {
   S.Th<T>(5);
   a++;
   S.L(156);
  }
 }
 catch (E<T>)
 {
 }
 try
 {
  try
  {
   S.Th<T>(6);
  }
  catch (E<T>)
  {
   S.L(a);
   S.L(163);
   S.L(164);
  }
  catch (E<string> e166)
  {
   S.L(e166.GetType().Name.Length);
   S.L(167);
   a++;
  }
  try
  {
   S.L(172);
  }
  catch (E<T>)
  {
   S.Th<T>(0);
   S.L(175);
   S.L(177);
  }
  catch (E<string>)
  {
   a++;
   S.L(182);
   a++;
  }
 }
 catch (E<T>)
 {
  S.L(186);
  try
  {
   S.L(188);
   a++;
  }
  catch (E<T>)
  {
   S.L(191);
   S.Th<T>(5);
   S.L(196);
  }
  catch (E<T[]>)
  {
   S.L(197);
   S.L(199);
  }
  S.L(201);
 }
 catch (E0)
 {
  try
  {
   S.L(204);
   a++;
  }
  catch (E<T> e207) when (S.Rt(3))
  {
   S.L(e207.GetType().Name.Length);
   S.L(a);
   a++;
  }
  catch (E<T[]> e212)
  {
  }
  if (a > 2)
  {
   S.L(214);
   S.Th<T>(0);
   S.Th<T>(5);
  }
  try
  {
   S.L(220);
   S.L(222);
   S.L(a);
  }
  finally
  {
   S.L(225);
  }
 }
 if (S.Off2(a) != 0)
 {
  if (S.Rt(3))
  {
   S.Th<T>(6);
   S.L(228);
  }
  else
  {
   a++;
   S.L(232);
  }
  S.L(235);
 }
 else
 {
  S.Th<T>(1);
  S.L(239);
 }
} }
class C2<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(240);
 S.L(a);
 try
 {
  try
  {
   S.L(243);
   try
   {
    S.L(a);
    S.L(a);
    S.Th<T>(5);
   }
   catch (E<T[]>) when (S.Rt(4))
   {
   }
   catch (E<T[]> e251)
   {
    S.L(e251.GetType().Name.Length);
    S.L(252);
   }
   catch (E<string>)
   {
    S.L(a);
    S.L(a);
    S.L(a);
   }
   try
   {
    S.L(260);
   }
   catch (E<string>) when (!S.On)
   {
    S.L(263);
   }
   finally
   {
    S.L(264);
   }
  }
  finally
  {
   S.L(265);
  }
 }
 catch (Exception e266) when (S.OffT<T>())
 {
  S.L(e266.GetType().Name.Length);
  if (S.Off)
  {
   S.Th<T>(7);
  }
 }
 finally
 {
  S.L(269);
 }
 if (S.On)
 {
  try
  {
   S.L(a);
   a++;
   S.L(275);
  }
  catch (E0 e276)
  {
   S.L(e276.GetType().Name.Length);
   S.Th<T>(7);
   S.L(a);
  }
  catch (E<T>)
  {
   a++;
  }
  try
  {
   S.L(283);
   a++;
   S.L(287);
  }
  catch (E0)
  {
   S.L(290);
   a++;
   S.L(294);
  }
  finally
  {
   S.L(295);
  }
 }
 S.L(a);
} }
class C3<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(298);
 S.Th<T>(0);
 try
 {
  if (S.Off)
  {
   S.L(302);
  }
 }
 catch (E<string> e303)
 {
  S.L(e303.GetType().Name.Length);
  for (int i304 = 0; i304 < 2; i304++)
  {
   S.L(a);
   S.L(307);
  }
  try
  {
   S.L(309);
   S.L(a);
  }
  catch (E<T[]>)
  {
  }
  catch (E<T> e313)
  {
   S.L(e313.GetType().Name.Length);
   S.L(315);
   S.L(a);
  }
 }
 catch (E<T>)
 {
  S.L(319);
 }
 catch (Exception e320)
 {
  S.L(e320.GetType().Name.Length);
  if (S.Gt(4, 5))
  {
   a++;
   S.L(324);
   S.L(326);
  }
 }
 finally
 {
  S.L(327);
 }
} }
class C4<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(328);
 S.L(330);
 S.L(a);
 try
 {
  for (int i333 = 0; i333 < 2; i333++)
  {
   S.L(a);
  }
  for (int i336 = 0; i336 < 2; i336++)
  {
   a++;
   S.L(a);
  }
 }
 catch (F<T, string> e341)
 {
  S.L(e341.GetType().Name.Length);
  try
  {
   S.L(343);
   S.L(344);
  }
  catch (F<T, string> e346) when (S.On)
  {
   S.L(e346.GetType().Name.Length);
   S.L(347);
   S.L(350);
  }
  catch (E<T[]> e351)
  {
   S.L(e351.GetType().Name.Length);
   S.L(a);
   a++;
   S.Th<T>(3);
  }
 }
 catch (E0)
 {
  try
  {
   S.L(359);
   a++;
   S.Th<T>(3);
  }
  catch (E<T[]>)
  {
   a++;
  }
  finally
  {
   S.L(366);
  }
  try
  {
   S.Th<T>(7);
   S.Th<T>(2);
   S.Th<T>(2);
  }
  catch (F<T, string> e373)
  {
   S.L(e373.GetType().Name.Length);
   S.L(a);
   S.Th<T>(4);
  }
  catch (Exception e378)
  {
   S.L(e378.GetType().Name.Length);
   S.L(a);
   S.L(a);
   S.L(383);
  }
  if (S.Off2(a) != 0)
  {
   a++;
   a++;
   S.L(389);
  }
  else
  {
   S.L(a);
   S.L(a);
  }
 }
} }
class C5<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(395);
 S.L(396);
 if (S.Off)
 {
  if (S.OffT<T>())
  {
   try
   {
    S.Th<T>(5);
    S.L(a);
   }
   catch (E<T[]>)
   {
    S.L(403);
   }
   catch (E<T>)
   {
    S.Th<T>(5);
    S.L(407);
    S.Th<T>(1);
   }
   if (a > 1)
   {
    S.L(a);
   }
  }
  try
  {
  }
  catch (E<T> e412) when (a > 1)
  {
   S.L(e412.GetType().Name.Length);
   try
   {
    S.L(414);
    S.L(a);
   }
   catch (E<T> e417) when (S.On)
   {
    S.L(e417.GetType().Name.Length);
    a++;
    a++;
   }
   catch (E<T[]> e422)
   {
    S.L(e422.GetType().Name.Length);
    S.Th<T>(3);
    S.Th<T>(3);
   }
   S.L(427);
  }
  catch (E<string> e429)
  {
   S.L(e429.GetType().Name.Length);
   try
   {
    S.L(430);
    S.Th<T>(5);
   }
   catch (E0)
   {
    a++;
    a++;
    a++;
   }
   catch (F<T, string>) when (S.Off2(a) != 0)
   {
    S.Th<T>(7);
    S.L(a);
   }
   S.L(444);
  }
 }
 a++;
 if (S.Rt(1))
 {
  try
  {
   a++;
   S.Th<T>(4);
  }
  catch (F<T, T> e452)
  {
  }
  catch (E<T>) when (a > 2)
  {
   S.L(453);
  }
  finally
  {
   S.L(455);
  }
 }
 else
 {
  a++;
  try
  {
   S.L(459);
   S.L(a);
  }
  catch (E<T> e462)
  {
   S.L(e462.GetType().Name.Length);
   S.L(a);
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
  try { new C2<string>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C2<Version>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C2<int>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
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
