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
   for (int i2 = 0; i2 < 2; i2++)
   {
    S.L(4);
    S.L(a);
    a++;
   }
   S.L(10);
   S.Th<T>(0);
  }
  catch (F<T, string>)
  {
   if (S.Off)
   {
    S.L(a);
   }
   try
   {
    S.L(15);
    a++;
    S.Th<T>(6);
   }
   catch (E<T>)
   {
    S.L(22);
    a++;
    S.Th<T>(4);
   }
   catch (E<string>) when (S.Off)
   {
    a++;
   }
  }
  catch (E<T[]> e29) when (S.Off2(a) != 0)
  {
   S.L(e29.GetType().Name.Length);
   if (S.On)
   {
    S.L(31);
    S.Th<T>(1);
    S.L(a);
   }
   for (int i36 = 0; i36 < 2; i36++)
   {
    a++;
    S.Th<T>(6);
    S.Th<T>(0);
   }
  }
 }
 catch (Exception)
 {
  try
  {
   S.Th<T>(8);
  }
  catch (F<T, string>)
  {
   if (S.On)
   {
    S.Th<T>(2);
    S.L(a);
   }
   else
   {
    S.L(50);
    S.L(51);
   }
   S.L(54);
  }
 }
 try
 {
  if (S.Rt(7))
  {
   S.L(56);
  }
 }
 catch (F<T, T>)
 {
  if (S.Gt(2, 5))
  {
   S.L(58);
   S.L(59);
  }
  if (S.Rt(7))
  {
   S.L(61);
   S.L(64);
   S.L(65);
  }
  else
  {
   S.L(a);
   S.L(69);
  }
  S.Th<T>(3);
 }
 catch (E<T>)
 {
  try
  {
   S.Th<T>(8);
   S.Th<T>(4);
  }
  finally
  {
   S.L(77);
  }
  if (a > 0)
  {
   S.L(79);
   S.L(a);
   a++;
  }
  else
  {
   a++;
   S.L(87);
  }
 }
 try
 {
  if (S.Rt(4))
  {
   a++;
   S.L(91);
   S.Th<T>(2);
  }
  S.Th<T>(7);
 }
 finally
 {
  S.L(96);
 }
} }
static class C1 { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<T>(int a)
{
 S.L(97);
 if (S.Gt(2, 5))
 {
  try
  {
   S.Th<T>(0);
   for (int i100 = 0; i100 < 2; i100++)
   {
    S.Th<T>(4);
   }
   if (S.Gt(1, 5))
   {
    S.L(103);
    S.L(105);
    S.L(a);
   }
  }
  catch (E<T[]>)
  {
   if (S.Off)
   {
    S.L(110);
    S.L(112);
   }
   try
   {
    S.Th<T>(1);
    S.Th<T>(7);
   }
   catch (Exception) when (S.On)
   {
    S.Th<T>(3);
    S.L(120);
    S.L(121);
   }
   catch (E0)
   {
    a++;
   }
   try
   {
   }
   catch (F<T, string> e125)
   {
    S.L(e125.GetType().Name.Length);
    a++;
    a++;
    S.L(a);
   }
   catch (E<T[]>)
   {
    S.L(132);
    S.L(134);
   }
  }
 }
 try
 {
  S.L(136);
 }
 catch (F<T, T> e138)
 {
 }
 finally
 {
  S.L(139);
 }
 if (S.Rt(0))
 {
  if (!S.On)
  {
   S.L(a);
   S.Th<T>(0);
   S.L(a);
  }
 }
 try
 {
 }
 catch (F<T, T>) when (S.Gt(4, 5))
 {
  S.Th<T>(6);
  try
  {
   S.L(a);
  }
  catch (F<T, T> e150)
  {
  }
  if (a > 2)
  {
   S.L(151);
   a++;
  }
 }
 finally
 {
  S.L(155);
 }
 if (!S.On)
 {
  S.L(156);
  try
  {
   S.L(159);
   S.L(160);
   S.Th<T>(1);
  }
  catch (E<T[]> e164)
  {
   S.L(e164.GetType().Name.Length);
   a++;
   S.L(167);
   S.Th<T>(5);
  }
  try
  {
   S.Th<T>(8);
   S.L(a);
  }
  catch (E<T>)
  {
   S.L(176);
  }
 }
} }
class C2<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(177);
 if (S.Off)
 {
  S.L(178);
 }
 for (int i180 = 0; i180 < 2; i180++)
 {
  try
  {
   S.L(181);
   S.L(183);
   a++;
  }
  catch (E<T> e187)
  {
   S.L(e187.GetType().Name.Length);
   S.L(188);
  }
  catch (E<T[]>)
  {
   S.L(a);
  }
 }
} }
class C3<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<U>(int a)
{
 S.L(192);
 for (int i193 = 0; i193 < 2; i193++)
 {
  try
  {
   S.Th<T>(1);
   try
   {
    S.Th<U>(6);
    S.Th<U>(1);
    S.L(200);
   }
   catch (E<T> e202) when (S.Gt(2, 5))
   {
    S.L(e202.GetType().Name.Length);
    S.L(204);
    S.L(205);
   }
   catch (F<U, T> e207)
   {
    S.L(e207.GetType().Name.Length);
    S.L(209);
    S.Th<T>(6);
    S.L(a);
   }
   catch (E<U>)
   {
    S.L(a);
    S.L(217);
   }
   finally
   {
    S.L(218);
   }
   try
   {
   }
   catch (F<U, U> e219)
   {
    S.L(e219.GetType().Name.Length);
    S.L(220);
   }
   catch (E<U>)
   {
    S.L(222);
   }
   catch (E<U[]>)
   {
    S.L(224);
   }
   finally
   {
    S.L(226);
   }
  }
  catch (E0)
  {
  }
 }
 S.L(227);
 if (S.Rt(3))
 {
  if (S.Gt(4, 5))
  {
   S.L(a);
   S.L(231);
  }
 }
 else
 {
  try
  {
   S.L(a);
   S.Th<U>(3);
   S.L(237);
  }
  catch (F<U, string> e239)
  {
   S.L(e239.GetType().Name.Length);
   S.L(a);
   S.L(a);
  }
 }
 if (S.Off)
 {
  try
  {
   a++;
   S.Th<U>(2);
   S.Th<T>(1);
  }
  catch (E<T>)
  {
   a++;
  }
  for (int i252 = 0; i252 < 2; i252++)
  {
   S.L(254);
  }
 }
 else
 {
  a++;
 }
} }
class C4<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<X>(int a) where X : Exception
{
 S.L(257);
 for (int i258 = 0; i258 < 2; i258++)
 {
  if (!S.On)
  {
   if (S.Rt(4))
   {
    a++;
   }
   if (!S.On)
   {
    a++;
    S.L(263);
    S.L(266);
   }
  }
  try
  {
   try
   {
    S.L(a);
   }
   catch (Exception)
   {
   }
   try
   {
    S.L(269);
    S.L(a);
   }
   catch (Exception)
   {
    S.L(a);
    S.L(276);
    a++;
   }
   S.L(279);
  }
  catch (E<T>)
  {
  }
  finally
  {
   S.L(281);
  }
 }
 for (int i282 = 0; i282 < 2; i282++)
 {
  try
  {
   a++;
  }
  catch (E<string>)
  {
   S.L(a);
  }
  catch (E<T> e287)
  {
   S.L(e287.GetType().Name.Length);
   S.L(a);
  }
  finally
  {
   S.L(290);
  }
 }
 try
 {
  for (int i291 = 0; i291 < 2; i291++)
  {
   a++;
  }
 }
 catch (X)
 {
  S.Th<T>(0);
  try
  {
   S.L(297);
   S.L(299);
  }
  catch (E<string>)
  {
   a++;
   S.L(a);
  }
  catch (E<T[]>) when (S.Rt(1))
  {
   S.L(305);
   S.L(a);
   S.L(308);
  }
 }
 catch (F<T, string>) when (S.Gt(4, 5))
 {
  if (S.On)
  {
   a++;
   a++;
  }
  if (S.Gt(4, 5))
  {
   S.Th<T>(6);
   a++;
   S.L(a);
  }
 }
} }
class C5<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(320);
 S.L(a);
 if (S.Off)
 {
  if (a > 0)
  {
   S.L(323);
   S.L(325);
   S.Th<T>(4);
  }
  else
  {
   S.L(330);
  }
  S.L(331);
 }
 else
 {
  if (S.Off)
  {
   S.Th<T>(8);
  }
  if (S.Gt(0, 5))
  {
   S.L(336);
  }
  else
  {
   a++;
  }
  for (int i339 = 0; i339 < 2; i339++)
  {
   S.L(a);
   S.Th<T>(8);
  }
 }
 try
 {
  try
  {
   S.Th<T>(6);
  }
  catch (E<T>) when (S.Off)
  {
   S.L(346);
   S.L(348);
  }
  catch (F<T, string>)
  {
   S.L(350);
  }
  finally
  {
   S.L(352);
  }
  S.Th<T>(8);
 }
 catch (E<T> e355)
 {
  S.L(e355.GetType().Name.Length);
  if (S.Rt(1))
  {
   a++;
   S.Th<T>(2);
  }
  else
  {
   a++;
   S.Th<T>(1);
   S.L(365);
  }
  for (int i366 = 0; i366 < 2; i366++)
  {
   S.L(367);
  }
  try
  {
   S.L(369);
   S.Th<T>(2);
  }
  catch (E<T> e373)
  {
  }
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
  try { new C2<string>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C2<Version>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C2<int>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3<string>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3<Version>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C3<int>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4<string>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4<Version>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C4<int>.M<E<string>>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C5<string>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C5<Version>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { new C5<int>().M(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
 } if (r == 0 || r == rounds - 1) Console.WriteLine(S.h); if (rounds > 3) Thread.Sleep(3); } } }
