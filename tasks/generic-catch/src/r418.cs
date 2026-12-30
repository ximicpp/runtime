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
 S.L(3);
 S.L(a);
 try
 {
  try
  {
   S.L(6);
   S.L(8);
  }
  catch (E<T>)
  {
   S.L(a);
  }
  catch (E<U> e12)
  {
   S.L(e12.GetType().Name.Length);
   a++;
   S.L(15);
   S.L(18);
  }
  if (!S.On)
  {
   a++;
   S.L(a);
  }
 }
 catch (E0)
 {
  for (int i23 = 0; i23 < 2; i23++)
  {
   S.L(25);
  }
  if (S.Off)
  {
   S.L(26);
   S.L(28);
  }
  else
  {
   S.L(30);
   a++;
   S.L(a);
  }
 }
 catch (Exception)
 {
  S.L(a);
  S.L(a);
  a++;
 }
 if (S.Rt(0))
 {
  S.L(43);
  if (a > 0)
  {
   S.L(45);
  }
  try
  {
   S.L(47);
   a++;
  }
  catch (E<T> e50)
  {
   S.L(e50.GetType().Name.Length);
   S.L(52);
   S.L(53);
   S.L(a);
  }
  catch (E<T[]> e57) when (S.On)
  {
   S.L(e57.GetType().Name.Length);
   a++;
   a++;
  }
 }
} }
class C1<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<X>(int a) where X : Exception
{
 S.L(62);
 try
 {
  a++;
 }
 finally
 {
  S.L(65);
 }
 S.Th<T>(4);
 for (int i68 = 0; i68 < 2; i68++)
 {
  try
  {
   S.L(69);
   S.L(71);
  }
  catch (F<T, string> e73)
  {
   S.L(e73.GetType().Name.Length);
   S.L(a);
  }
  S.L(77);
  a++;
 }
} }
class C2<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(80);
 if (S.Gt(4, 5))
 {
  try
  {
   if (S.Gt(0, 5))
   {
    S.L(82);
    S.L(a);
    S.Th<T>(3);
   }
   try
   {
    S.L(87);
    S.L(a);
   }
   catch (E<T>)
   {
    S.L(91);
    S.L(94);
   }
   catch (E<T[]>) when (S.Off2(a) != 0)
   {
    S.L(a);
    S.L(97);
   }
   S.L(a);
  }
  catch (E0)
  {
   if (a > 0)
   {
    S.L(102);
   }
   else
   {
    S.Th<T>(2);
   }
   try
   {
    S.L(106);
   }
   catch (E<T>) when (S.Off)
   {
    S.L(a);
   }
   catch (Exception) { S.L(109); }
   try
   {
    S.L(110);
   }
   catch (E<T> e112)
   {
    S.L(e112.GetType().Name.Length);
    S.L(a);
    a++;
   }
   finally
   {
    S.L(117);
   }
  }
  S.L(118);
 }
 for (int i120 = 0; i120 < 2; i120++)
 {
  try
  {
   S.L(121);
  }
  catch (E<T> e123)
  {
   S.L(e123.GetType().Name.Length);
   S.L(a);
   S.L(127);
   a++;
  }
  if (S.OffT<T>())
  {
   S.Th<T>(0);
   S.L(132);
  }
  S.Th<T>(7);
 }
} }
class C3<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<X>(int a) where X : Exception
{
 S.L(136);
 try
 {
 }
 catch (X e137)
 {
  S.L(e137.GetType().Name.Length);
  if (a > 0)
  {
   S.Th<T>(5);
   if (S.Gt(1, 5))
   {
    S.L(a);
    S.L(a);
    S.L(a);
   }
   else
   {
    S.L(147);
   }
   S.L(a);
  }
  try
  {
   if (S.Rt(2))
   {
    S.L(a);
    S.L(a);
   }
  }
  finally
  {
   S.L(154);
  }
  S.Th<T>(3);
 }
 catch (F<T, string> e157)
 {
  S.L(e157.GetType().Name.Length);
  S.Th<T>(3);
 }
 catch (Exception)
 {
 }
 try
 {
  S.L(161);
  try
  {
  }
  catch (F<T, string>)
  {
  }
  catch (E<T>)
  {
   if (S.Rt(4))
   {
    a++;
   }
   for (int i164 = 0; i164 < 2; i164++)
   {
    a++;
    S.L(167);
    S.L(169);
   }
   if (S.Gt(1, 5))
   {
    S.L(a);
    a++;
   }
   else
   {
    S.L(175);
   }
  }
 }
 catch (E<T> e177)
 {
  S.L(e177.GetType().Name.Length);
  try
  {
   if (S.Gt(2, 5))
   {
    S.Th<T>(7);
   }
   try
   {
    a++;
    S.Th<T>(1);
    S.Th<T>(4);
   }
   catch (E<T>)
   {
    S.L(186);
    S.L(188);
    S.L(a);
   }
   if (a > 1)
   {
    a++;
   }
  }
  catch (E<string>)
  {
   S.L(195);
   S.L(197);
  }
  catch (E<T> e198)
  {
   S.L(e198.GetType().Name.Length);
   for (int i199 = 0; i199 < 2; i199++)
   {
    S.L(a);
   }
   if (!S.On)
   {
    S.L(203);
   }
   else
   {
    S.L(a);
    S.L(207);
    S.Th<T>(6);
   }
  }
  if (S.Off2(a) != 0)
  {
   try
   {
    S.L(a);
   }
   finally
   {
    S.L(212);
   }
   try
   {
    S.L(a);
    S.L(a);
   }
   catch (E<T>) when (S.OffT<T>())
   {
    S.L(218);
   }
   catch (X)
   {
    S.L(220);
    S.L(222);
    S.L(223);
   }
   S.L(a);
  }
  try
  {
   try
   {
    S.L(a);
    a++;
   }
   catch (Exception e231)
   {
    S.L(e231.GetType().Name.Length);
    S.L(233);
    S.Th<T>(3);
   }
   finally
   {
    S.L(236);
   }
   for (int i237 = 0; i237 < 2; i237++)
   {
    S.L(239);
    S.L(240);
   }
  }
  catch (E<T[]>)
  {
   try
   {
    S.Th<T>(0);
    a++;
   }
   catch (E<T>)
   {
    S.L(246);
    S.Th<T>(5);
   }
   for (int i250 = 0; i250 < 2; i250++)
   {
    S.L(251);
    S.L(a);
    S.L(255);
   }
   S.L(a);
  }
  catch (X)
  {
  }
 }
 catch (E<string>)
 {
  try
  {
   if (S.OffT<T>())
   {
    a++;
    S.Th<T>(5);
    S.L(264);
   }
   try
   {
    S.L(265);
   }
   catch (E<T[]> e267)
   {
    S.L(e267.GetType().Name.Length);
    S.L(a);
   }
   try
   {
    S.L(270);
   }
   catch (F<T, T>)
   {
    S.Th<T>(0);
   }
  }
  catch (F<T, T>)
  {
   if (S.Gt(2, 5))
   {
    S.Th<T>(6);
    S.L(276);
    S.L(278);
   }
  }
  catch (E0) when (S.Off)
  {
   try
   {
    S.L(281);
    S.Th<T>(0);
    S.L(a);
   }
   catch (X e286)
   {
    S.L(e286.GetType().Name.Length);
    a++;
    S.Th<T>(3);
    a++;
   }
   catch (E<T>)
   {
    S.L(294);
    S.L(a);
   }
  }
 }
 a++;
} }
static class C4 { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<T>(int a)
{
 S.L(299);
 if (S.Off)
 {
  if (S.Rt(0))
  {
   if (S.OffT<T>())
   {
    S.L(a);
   }
   else
   {
    S.L(303);
    S.L(304);
    a++;
   }
  }
  else
  {
   try
   {
    a++;
   }
   catch (E<T>) when (S.OffT<T>())
   {
    a++;
    S.L(313);
    S.L(315);
   }
   catch (Exception) { S.L(316); }
   S.L(317);
   S.L(320);
  }
  try
  {
   try
   {
    S.Th<T>(4);
   }
   catch (E<T> e323)
   {
    S.L(e323.GetType().Name.Length);
    S.L(a);
    S.L(327);
    S.Th<T>(0);
   }
   catch (E0) when (S.Off)
   {
   }
   if (a > 0)
   {
    S.L(331);
    S.L(332);
    S.L(334);
   }
   if (S.Gt(1, 5))
   {
    S.L(a);
   }
  }
  catch (E<T>) when (S.Gt(0, 5))
  {
   S.L(338);
   S.L(340);
  }
  catch (Exception)
  {
   try
   {
    S.Th<T>(5);
    S.L(344);
    S.Th<T>(2);
   }
   catch (E<T>)
   {
    S.L(348);
   }
   catch (E0)
   {
    S.L(351);
    S.L(353);
    S.Th<T>(4);
   }
   if (S.Gt(4, 5))
   {
    S.L(a);
    S.Th<T>(8);
    a++;
   }
  }
  try
  {
   if (S.Gt(2, 5))
   {
    S.Th<T>(8);
    S.L(364);
    S.L(367);
   }
  }
  catch (E<T>)
  {
   a++;
  }
  catch (Exception) when (S.Off2(a) != 0)
  {
   a++;
   try
   {
    S.L(372);
   }
   finally
   {
    S.L(374);
   }
   try
   {
    S.Th<T>(7);
   }
   catch (E<T>) when (S.On)
   {
    S.L(378);
    a++;
   }
   catch (Exception) { S.L(381); }
  }
 }
 for (int i382 = 0; i382 < 2; i382++)
 {
  S.L(a);
 }
 if (a > 0)
 {
  try
  {
   S.L(a);
  }
  catch (E<T>) when (S.On)
  {
   a++;
   S.L(390);
   S.Th<T>(0);
  }
  catch (Exception) { S.L(393); }
  try
  {
   S.L(395);
   S.L(a);
  }
  catch (F<T, T>)
  {
   S.Th<T>(0);
   S.Th<T>(1);
  }
  catch (E<T> e402)
  {
   S.L(e402.GetType().Name.Length);
   S.L(404);
  }
 }
 S.L(a);
 S.Th<T>(3);
} }
class C5<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(409);
 try
 {
  S.L(411);
 }
 catch (E<T>)
 {
  try
  {
   try
   {
   }
   catch (E<T> e412)
   {
    S.L(e412.GetType().Name.Length);
    a++;
    S.L(415);
   }
   catch (E0)
   {
    S.L(418);
   }
   finally
   {
    S.L(419);
   }
  }
  catch (E0)
  {
   for (int i420 = 0; i420 < 2; i420++)
   {
    S.L(422);
    S.Th<T>(2);
   }
  }
  catch (F<T, string> e425)
  {
  }
  S.L(427);
 }
 try
 {
  S.L(429);
 }
 catch (F<T, string>)
 {
  try
  {
   S.L(430);
   S.L(432);
  }
  catch (E<T>)
  {
   a++;
  }
  catch (E<T[]>)
  {
   S.L(437);
   S.L(a);
  }
  S.L(441);
  if (S.Rt(7))
  {
   S.L(442);
  }
 }
 catch (E<T> e444)
 {
  S.L(e444.GetType().Name.Length);
  try
  {
   S.L(445);
   S.L(a);
   S.L(450);
  }
  catch (F<T, string>)
  {
   S.Th<T>(1);
   S.Th<T>(2);
   a++;
  }
  catch (E<T>)
  {
   S.L(458);
   S.L(459);
  }
  finally
  {
   S.L(461);
  }
  try
  {
   S.L(462);
  }
  catch (E<T[]>)
  {
   S.L(a);
   S.L(a);
   S.L(468);
  }
  catch (E<string>)
  {
   a++;
  }
 }
 if (a > 2)
 {
  try
  {
  }
  catch (E<T> e472)
  {
  }
 }
 else
 {
  if (S.Off)
  {
   S.Th<T>(7);
   S.L(a);
   a++;
  }
 }
} }
static class Program { public static bool T; static void Main(string[] args) { T = args.Length > 1; int rounds = args.Length > 0 ? int.Parse(args[0]) : 3;
 for (int r = 0; r < rounds; r++) { S.h = 17; S.n = 0; for (int k = 0; k < 6; k++) {
  try { C0<string>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C0<Version>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C0<int>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C1<string>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C1<Version>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C1<int>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C2<string>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C2<Version>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C2<int>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3<string>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3<Version>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3<int>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4.M<string>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4.M<Version>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4.M<int>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C5<string>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C5<Version>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C5<int>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
 } if (r == 0 || r == rounds - 1) Console.WriteLine(S.h); if (rounds > 3) Thread.Sleep(3); } } }
