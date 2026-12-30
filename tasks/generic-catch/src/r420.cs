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
  try
  {
   S.L(2);
  }
  finally
  {
   S.L(4);
  }
 }
 catch (Exception)
 {
  S.L(5);
  try
  {
   S.Th<T>(4);
   for (int i9 = 0; i9 < 2; i9++)
   {
    S.L(10);
    S.Th<T>(8);
   }
   if (S.OffT<T>())
   {
    S.Th<T>(7);
   }
  }
  catch (E<T>)
  {
   for (int i16 = 0; i16 < 2; i16++)
   {
    S.L(a);
   }
   a++;
  }
  catch (Exception)
  {
   for (int i21 = 0; i21 < 2; i21++)
   {
    S.Th<T>(3);
    a++;
   }
   S.L(27);
   try
   {
    a++;
    S.L(31);
   }
   catch (E<T[]> e32)
   {
    S.L(e32.GetType().Name.Length);
    a++;
    a++;
    a++;
   }
   catch (E<T> e39) when (a > 3)
   {
    S.L(e39.GetType().Name.Length);
    S.Th<T>(7);
   }
  }
 }
 S.L(42);
 try
 {
  for (int i44 = 0; i44 < 2; i44++)
  {
   a++;
   try
   {
   }
   catch (E0 e47) when (S.On)
   {
    S.L(e47.GetType().Name.Length);
    S.L(49);
    a++;
   }
   catch (F<T, string> e52)
   {
    S.L(e52.GetType().Name.Length);
    S.L(54);
    a++;
    S.L(a);
   }
   if (S.OffT<T>())
   {
    S.L(60);
    S.L(62);
   }
   else
   {
    S.Th<T>(5);
    S.L(a);
   }
  }
  try
  {
   S.L(68);
  }
  finally
  {
   S.L(69);
  }
 }
 catch (E<T>)
 {
  if (S.Off2(a) != 0)
  {
   try
   {
    S.Th<T>(7);
    S.Th<T>(0);
    a++;
   }
   catch (E<T>)
   {
    S.L(76);
    a++;
    S.L(81);
   }
   if (!S.On)
   {
    S.Th<T>(6);
    S.L(84);
    S.L(86);
   }
   else
   {
    S.L(89);
    a++;
    S.L(a);
   }
   S.L(95);
  }
  S.L(96);
 }
 if (a > 3)
 {
  try
  {
   S.L(99);
  }
  catch (F<T, T> e100)
  {
   S.L(e100.GetType().Name.Length);
   S.L(102);
   a++;
   S.L(105);
  }
  catch (E<T>)
  {
   S.L(107);
   a++;
   S.Th<T>(3);
  }
 }
} }
static class C1 { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<T>(int a)
{
 S.L(113);
 if (S.Off)
 {
  a++;
  S.Th<T>(8);
 }
 if (S.Gt(1, 5))
 {
  for (int i118 = 0; i118 < 2; i118++)
  {
   a++;
  }
  S.L(121);
 }
 S.L(a);
 if (S.Rt(5))
 {
  for (int i125 = 0; i125 < 2; i125++)
  {
   a++;
  }
 }
 S.Th<T>(4);
 try
 {
 }
 catch (E0 e130) when (S.On)
 {
  S.L(e130.GetType().Name.Length);
  if (S.Gt(4, 5))
  {
   S.L(132);
   S.L(a);
  }
  if (S.OffT<T>())
  {
   S.L(a);
   S.L(137);
  }
 }
 catch (Exception) { S.L(139); }
} }
class C2<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<U>(int a)
{
 S.L(140);
 a++;
 try
 {
  if (S.Rt(2))
  {
   try
   {
    a++;
    S.L(a);
   }
   finally
   {
    S.L(147);
   }
   for (int i148 = 0; i148 < 2; i148++)
   {
    S.L(a);
    S.L(a);
   }
  }
  try
  {
   try
   {
    S.L(a);
    S.L(155);
   }
   catch (E<T>)
   {
    a++;
    a++;
    S.L(162);
   }
   S.Th<U>(4);
   S.L(165);
  }
  catch (E<T> e167) when (!S.On)
  {
   S.L(e167.GetType().Name.Length);
   try
   {
    a++;
    S.L(a);
   }
   catch (E<U>)
   {
    S.L(a);
    S.L(174);
   }
   catch (E<T> e176)
   {
    S.L(e176.GetType().Name.Length);
    S.L(178);
   }
   finally
   {
    S.L(179);
   }
  }
  catch (Exception) { S.L(180); }
 }
 catch (E<T> e181)
 {
  S.L(e181.GetType().Name.Length);
  S.L(a);
  if (a > 3)
  {
   if (S.OffT<U>())
   {
    a++;
   }
   if (!S.On)
   {
    S.Th<T>(0);
    a++;
   }
   S.Th<U>(8);
  }
 }
 finally
 {
  S.L(192);
 }
 try
 {
  try
  {
   S.L(193);
   S.L(196);
  }
  finally
  {
   S.L(197);
  }
  try
  {
   S.Th<U>(0);
   S.L(201);
   a++;
  }
  finally
  {
   S.L(204);
  }
 }
 catch (E<U>)
 {
  try
  {
   S.Th<U>(6);
   S.L(208);
  }
  catch (E<T>)
  {
   a++;
  }
  finally
  {
   S.L(211);
  }
  try
  {
   S.L(a);
  }
  catch (Exception e214)
  {
   S.L(e214.GetType().Name.Length);
   a++;
  }
 }
 S.L(217);
 S.L(a);
} }
class C3<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<U>(int a)
{
 S.L(221);
 try
 {
  S.L(a);
 }
 finally
 {
  S.L(224);
 }
 for (int i225 = 0; i225 < 2; i225++)
 {
  if (S.Gt(3, 5))
  {
   S.L(227);
   S.L(228);
  }
 }
 if (S.On)
 {
  if (S.Off2(a) != 0)
  {
   S.L(a);
   a++;
  }
  for (int i234 = 0; i234 < 2; i234++)
  {
   S.L(236);
  }
  try
  {
   S.L(237);
  }
  catch (E<U> e239) when (S.Off2(a) != 0)
  {
   S.L(e239.GetType().Name.Length);
   S.L(241);
  }
  catch (Exception) { S.L(242); }
 }
 S.L(243);
} }
class C4<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<U>(int a)
{
 S.L(245);
 try
 {
  for (int i246 = 0; i246 < 2; i246++)
  {
   S.L(248);
   if (S.OffT<T>())
   {
    S.Th<U>(8);
   }
   try
   {
    S.L(a);
   }
   catch (E<U> e253)
   {
    S.L(e253.GetType().Name.Length);
    S.L(255);
    S.L(257);
   }
  }
  try
  {
   if (S.OffT<U>())
   {
    a++;
   }
   else
   {
    S.L(261);
   }
  }
  finally
  {
   S.L(262);
  }
 }
 catch (E<U> e263)
 {
 }
 catch (E0 e264)
 {
  S.L(e264.GetType().Name.Length);
  try
  {
   S.L(a);
   S.L(a);
  }
  catch (F<T, T> e269)
  {
  }
  catch (E<T> e270)
  {
   S.L(e270.GetType().Name.Length);
   try
   {
   }
   catch (E<T>)
   {
    S.L(271);
    S.L(273);
    S.L(276);
   }
  }
  catch (E<U> e277)
  {
   S.L(e277.GetType().Name.Length);
   for (int i278 = 0; i278 < 2; i278++)
   {
    S.L(a);
   }
   S.L(282);
  }
  try
  {
   for (int i283 = 0; i283 < 2; i283++)
   {
    S.L(284);
    S.L(a);
    S.L(289);
   }
   S.L(290);
  }
  catch (Exception)
  {
   try
   {
    S.L(292);
    S.L(294);
   }
   catch (F<T, U>)
   {
    S.Th<U>(1);
    S.L(299);
    S.L(a);
   }
   if (S.OffT<U>())
   {
    S.Th<U>(2);
    S.L(304);
    S.L(a);
   }
   if (S.Off)
   {
    S.L(a);
    S.L(310);
    S.Th<T>(5);
   }
  }
  for (int i314 = 0; i314 < 2; i314++)
  {
   try
   {
    S.L(315);
    S.L(a);
   }
   catch (E0) when (!S.On)
   {
    a++;
    S.Th<U>(6);
    a++;
   }
   catch (Exception) { S.L(325); }
   S.L(326);
  }
 }
 S.L(a);
 if (!S.On)
 {
  S.Th<U>(1);
  S.L(333);
  for (int i334 = 0; i334 < 2; i334++)
  {
   S.L(335);
   S.L(338);
   S.L(339);
  }
 }
 S.L(a);
} }
class C5<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(343);
 S.L(344);
 for (int i346 = 0; i346 < 2; i346++)
 {
  S.L(347);
  if (a > 2)
  {
   if (S.OffT<T>())
   {
    a++;
   }
   else
   {
    S.L(a);
    S.Th<T>(4);
    S.L(355);
   }
   S.L(358);
   S.L(a);
  }
  else
  {
   try
   {
    a++;
    S.Th<T>(0);
   }
   catch (E<T>) when (S.Gt(3, 5))
   {
    S.L(a);
    S.L(a);
    S.L(a);
   }
   finally
   {
    S.L(371);
   }
   try
   {
    S.Th<T>(1);
    a++;
   }
   catch (E<string>)
   {
   }
   S.L(376);
  }
 }
 try
 {
  for (int i378 = 0; i378 < 2; i378++)
  {
   if (!S.On)
   {
    S.L(379);
    S.L(382);
    S.L(383);
   }
  }
  try
  {
  }
  catch (E<T>)
  {
   S.L(a);
   for (int i387 = 0; i387 < 2; i387++)
   {
    S.L(389);
    S.L(391);
   }
   try
   {
   }
   catch (Exception)
   {
    S.L(a);
    S.L(a);
   }
  }
  catch (E<string>)
  {
  }
 }
 catch (E<string>)
 {
  if (S.Rt(7))
  {
   try
   {
   }
   catch (E<T>)
   {
    S.Th<T>(8);
    a++;
   }
   if (S.Off)
   {
    S.L(a);
    S.Th<T>(8);
    S.L(a);
   }
   try
   {
    S.L(406);
    S.L(409);
    S.L(410);
   }
   catch (E<T[]>)
   {
    S.Th<T>(4);
   }
   catch (E<T> e414)
   {
    S.L(e414.GetType().Name.Length);
    a++;
    a++;
    a++;
   }
  }
 }
 for (int i421 = 0; i421 < 2; i421++)
 {
  S.L(422);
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
