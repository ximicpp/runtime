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
 for (int i2 = 0; i2 < 2; i2++)
 {
  try
  {
   try
   {
   }
   catch (E<T[]>)
   {
   }
   catch (E<string>)
   {
    S.L(4);
   }
   if (S.Rt(0))
   {
    S.L(5);
    S.L(a);
   }
  }
  catch (F<U, U> e9)
  {
   S.L(e9.GetType().Name.Length);
   try
   {
    S.L(11);
    a++;
    a++;
   }
   catch (F<T, string>)
   {
    S.L(16);
    a++;
    S.L(21);
   }
   try
   {
    S.L(a);
    S.Th<T>(2);
    S.L(26);
   }
   finally
   {
    S.L(28);
   }
  }
  catch (E<U>) when (S.On)
  {
   try
   {
    S.L(30);
    S.L(32);
   }
   catch (F<U, U> e33)
   {
    S.L(e33.GetType().Name.Length);
    S.L(34);
    S.L(36);
    S.Th<T>(3);
   }
   catch (F<T, U>)
   {
   }
   catch (E<string>)
   {
    S.L(40);
    a++;
   }
   finally
   {
    S.L(44);
   }
   if (a > 2)
   {
    S.Th<T>(0);
    S.L(47);
   }
  }
  catch (E<T>)
  {
   try
   {
    S.L(49);
    S.L(52);
    S.L(53);
   }
   catch (E<U> e55) when (S.OffT<U>())
   {
    S.L(e55.GetType().Name.Length);
    S.Th<U>(7);
    S.L(a);
   }
   catch (E<U>)
   {
    S.Th<T>(0);
    S.L(62);
    S.L(a);
   }
   catch (E<T>)
   {
    S.L(67);
   }
  }
  if (S.On)
  {
   a++;
   S.L(71);
  }
  if (S.On)
  {
   try
   {
    S.L(72);
    S.Th<T>(0);
    a++;
   }
   catch (E<U>)
   {
   }
   try
   {
    a++;
    S.L(80);
   }
   catch (E<string>)
   {
   }
   catch (E0 e82) when (a > 0)
   {
    S.L(e82.GetType().Name.Length);
    a++;
    a++;
    S.L(a);
   }
   S.Th<U>(7);
  }
  else
  {
   if (S.Off2(a) != 0)
   {
    a++;
    S.L(94);
    S.Th<U>(8);
   }
   else
   {
    S.L(98);
    S.L(100);
   }
  }
 }
 if (S.Gt(2, 5))
 {
  S.Th<T>(0);
  S.L(103);
  if (a > 2)
  {
   S.L(105);
   S.L(107);
   S.L(110);
  }
 }
} }
class C1<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<X>(int a) where X : Exception
{
 S.L(111);
 S.Th<T>(0);
 S.L(a);
 S.L(117);
 try
 {
  if (S.Rt(6))
  {
   a++;
   S.L(121);
  }
  try
  {
   S.L(122);
  }
  catch (E<T> e124)
  {
   S.L(e124.GetType().Name.Length);
   S.Th<T>(3);
   S.Th<T>(2);
  }
  catch (E<string>)
  {
   S.Th<T>(5);
   S.L(132);
  }
 }
 catch (E<T> e133)
 {
  S.L(e133.GetType().Name.Length);
  S.L(134);
  try
  {
   S.L(137);
  }
  catch (E<T>)
  {
   a++;
  }
 }
 if (!S.On)
 {
  try
  {
   S.L(a);
   S.L(143);
   S.L(144);
  }
  catch (E<T[]> e146)
  {
   S.L(e146.GetType().Name.Length);
   S.L(148);
   S.L(149);
  }
  finally
  {
   S.L(151);
  }
 }
} }
class C2<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<U>(int a)
{
 S.L(152);
 try
 {
  S.L(a);
  for (int i155 = 0; i155 < 2; i155++)
  {
   a++;
   if (S.Gt(2, 5))
   {
    S.Th<U>(2);
   }
   else
   {
    a++;
   }
  }
 }
 catch (Exception e162) when (!S.On)
 {
  S.L(e162.GetType().Name.Length);
  if (S.Gt(0, 5))
  {
   try
   {
    S.L(a);
   }
   catch (F<T, string>) when (S.Gt(4, 5))
   {
    S.L(a);
   }
   catch (E<string>) when (S.On)
   {
    S.Th<U>(7);
    S.L(170);
    S.L(172);
   }
   catch (E<string> e173)
   {
   }
   finally
   {
    S.L(174);
   }
   S.Th<T>(0);
  }
  a++;
  try
  {
   a++;
   S.L(182);
  }
  catch (E<U>) when (S.On)
  {
   if (a > 0)
   {
    S.L(183);
    S.L(186);
    S.L(187);
   }
  }
  catch (E<T>) when (S.Gt(1, 5))
  {
   S.Th<U>(3);
   try
   {
    S.L(a);
    S.Th<T>(1);
    S.L(195);
   }
   catch (E<U[]> e197)
   {
    S.L(e197.GetType().Name.Length);
    S.L(a);
    S.L(201);
   }
   try
   {
    S.L(203);
   }
   catch (F<U, U>)
   {
   }
   finally
   {
    S.L(204);
   }
  }
  catch (E<T[]> e205)
  {
   S.L(e205.GetType().Name.Length);
   S.L(207);
   if (a > 3)
   {
    S.L(209);
    S.L(210);
   }
   else
   {
    S.L(212);
    a++;
   }
  }
 }
 catch (E<T>)
 {
  a++;
 }
 S.L(218);
 try
 {
  try
  {
   S.L(221);
   a++;
  }
  catch (Exception e224)
  {
   S.L(e224.GetType().Name.Length);
   S.L(226);
   a++;
   S.Th<U>(4);
  }
  for (int i231 = 0; i231 < 2; i231++)
  {
   a++;
   a++;
  }
 }
 catch (Exception)
 {
  if (a > 1)
  {
   S.L(237);
   S.L(238);
   S.L(a);
  }
  for (int i242 = 0; i242 < 2; i242++)
  {
   S.Th<T>(5);
   S.L(246);
  }
  S.Th<U>(5);
 }
 finally
 {
  S.L(249);
 }
 S.Th<T>(5);
 for (int i252 = 0; i252 < 2; i252++)
 {
  a++;
 }
} }
class C3<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<U>(int a)
{
 S.L(255);
 S.L(257);
 if (!S.On)
 {
  if (S.Rt(5))
  {
   S.Th<T>(8);
  }
 }
 if (a > 3)
 {
  try
  {
   a++;
   S.L(262);
   a++;
  }
  finally
  {
   S.L(266);
  }
  try
  {
   S.L(a);
   S.L(270);
  }
  catch (E<U> e271)
  {
   S.L(e271.GetType().Name.Length);
   a++;
  }
  catch (E<T[]> e274)
  {
   S.L(e274.GetType().Name.Length);
   S.L(a);
  }
  catch (E0 e277) when (S.Off)
  {
   S.L(e277.GetType().Name.Length);
   S.Th<U>(8);
   S.L(281);
   S.L(283);
  }
 }
 for (int i284 = 0; i284 < 2; i284++)
 {
  if (S.Off)
  {
   S.L(285);
   a++;
   a++;
  }
  try
  {
  }
  catch (Exception)
  {
   S.Th<T>(1);
  }
  try
  {
   S.L(a);
  }
  catch (E<U> e295)
  {
   S.L(e295.GetType().Name.Length);
   a++;
   a++;
   S.Th<T>(8);
  }
  catch (E<T[]>)
  {
   a++;
  }
 }
} }
class C4<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<X>(int a) where X : Exception
{
 S.L(304);
 try
 {
  if (S.Off)
  {
   try
   {
    a++;
    S.L(307);
   }
   catch (E<T>)
   {
    S.L(309);
    S.Th<T>(5);
   }
   catch (E<T[]>)
   {
    S.Th<T>(5);
   }
   try
   {
    S.L(315);
    a++;
    a++;
   }
   finally
   {
    S.L(321);
   }
   if (S.Rt(1))
   {
    S.Th<T>(0);
   }
   else
   {
    S.L(324);
    S.L(a);
   }
  }
  try
  {
   S.L(329);
   if (S.OffT<T>())
   {
    S.L(a);
    a++;
   }
   for (int i334 = 0; i334 < 2; i334++)
   {
    a++;
   }
  }
  catch (Exception)
  {
   for (int i337 = 0; i337 < 2; i337++)
   {
    S.L(338);
   }
  }
 }
 finally
 {
  S.L(340);
 }
 if (S.Off)
 {
  if (S.Gt(3, 5))
  {
   S.L(342);
  }
  S.Th<T>(0);
 }
 else
 {
  if (S.Rt(1))
  {
   if (a > 3)
   {
    S.L(346);
    S.L(a);
    S.L(a);
   }
   try
   {
    S.Th<T>(5);
   }
   catch (E<T> e353)
   {
    S.L(e353.GetType().Name.Length);
    S.L(355);
    a++;
    a++;
   }
   catch (X e360) when (S.Off)
   {
    S.L(e360.GetType().Name.Length);
    S.L(a);
    a++;
    S.L(366);
   }
  }
  else
  {
   if (!S.On)
   {
    S.L(367);
   }
   S.L(369);
  }
 }
 if (S.Rt(4))
 {
  S.Th<T>(4);
 }
 for (int i373 = 0; i373 < 2; i373++)
 {
  try
  {
   a++;
   S.Th<T>(6);
  }
  catch (X e378)
  {
   S.L(e378.GetType().Name.Length);
   a++;
   S.L(382);
  }
  catch (E<T> e383) when (S.Rt(2))
  {
   S.L(e383.GetType().Name.Length);
   S.L(385);
   S.L(387);
  }
  catch (Exception)
  {
   a++;
   a++;
  }
 }
} }
class C5<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<U>(int a)
{
 S.L(392);
 for (int i393 = 0; i393 < 2; i393++)
 {
  try
  {
   S.Th<T>(0);
   S.L(a);
   try
   {
    S.L(399);
    S.L(401);
    S.L(a);
   }
   catch (F<U, string>)
   {
    S.L(404);
    S.L(407);
   }
  }
  catch (E<U>) when (S.Rt(6))
  {
   try
   {
   }
   catch (E<U[]> e408)
   {
    S.L(e408.GetType().Name.Length);
    S.Th<U>(8);
    S.L(a);
    a++;
   }
   catch (E<T> e415)
   {
    S.L(e415.GetType().Name.Length);
    S.L(416);
    S.Th<U>(4);
    S.L(420);
   }
   try
   {
    S.Th<U>(5);
    S.L(a);
   }
   catch (F<T, U> e426)
   {
    S.L(e426.GetType().Name.Length);
    S.L(428);
    S.Th<T>(1);
    a++;
   }
   catch (F<T, string> e433)
   {
    S.L(e433.GetType().Name.Length);
    S.L(435);
    a++;
    a++;
   }
   catch (E0)
   {
    a++;
    a++;
    S.L(445);
   }
  }
  catch (E0 e446) when (S.On)
  {
   S.L(e446.GetType().Name.Length);
   try
   {
    S.L(448);
    S.L(a);
    S.L(452);
   }
   catch (E0)
   {
    S.L(453);
   }
   catch (E<U>)
   {
    S.Th<T>(1);
   }
   catch (E<string> e457) when (S.Rt(5))
   {
    S.L(e457.GetType().Name.Length);
    a++;
   }
   S.Th<U>(6);
  }
  catch (F<U, U>)
  {
   S.L(462);
   try
   {
    S.L(465);
    S.Th<T>(3);
   }
   catch (E<T> e468)
   {
    S.L(e468.GetType().Name.Length);
    S.L(470);
   }
  }
  a++;
  a++;
 }
 S.L(475);
 if (a > 3)
 {
  try
  {
   S.Th<T>(1);
   S.L(480);
  }
  catch (E<U> e481) when (a > 0)
  {
   S.L(e481.GetType().Name.Length);
   S.Th<U>(3);
   S.L(485);
   S.L(a);
  }
  catch (E<T> e488)
  {
   S.L(e488.GetType().Name.Length);
   S.L(489);
   S.Th<U>(6);
  }
  catch (E<U>)
  {
   S.L(a);
   a++;
   S.Th<U>(2);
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
  try { C2<string>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C2<Version>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C2<int>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3<string>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3<Version>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3<int>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4<string>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4<Version>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4<int>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5<string>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5<Version>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5<int>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
 } if (r == 0 || r == rounds - 1) Console.WriteLine(S.h); if (rounds > 3) Thread.Sleep(3); } } }
