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
 if (S.Off2(a) != 0)
 {
  try
  {
   for (int i2 = 0; i2 < 2; i2++)
   {
    a++;
    S.L(6);
    S.L(8);
   }
   S.L(9);
   S.L(11);
  }
  catch (E<T>)
  {
   try
   {
    S.L(13);
   }
   catch (E<T[]>)
   {
    S.L(15);
    S.L(18);
   }
  }
 }
 try
 {
 }
 catch (E<T[]>) when (a > 1)
 {
  for (int i19 = 0; i19 < 2; i19++)
  {
   S.L(21);
   a++;
  }
  if (S.Off)
  {
   S.Th<T>(3);
   a++;
  }
 }
 catch (E<T>)
 {
 }
 S.L(a);
} }
class C1<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(30);
 if (S.Gt(2, 5))
 {
  try
  {
   a++;
   try
   {
    S.L(33);
    a++;
    S.L(38);
   }
   finally
   {
    S.L(39);
   }
  }
  finally
  {
   S.L(40);
  }
  S.Th<T>(8);
 }
 for (int i43 = 0; i43 < 2; i43++)
 {
  try
  {
   S.L(45);
   if (S.OffT<T>())
   {
    S.L(46);
    S.L(49);
   }
  }
  catch (F<T, string> e50)
  {
   S.L(e50.GetType().Name.Length);
   if (S.Gt(2, 5))
   {
    S.L(52);
    S.L(54);
   }
   else
   {
    S.Th<T>(0);
    S.L(57);
    S.L(60);
   }
   try
   {
    a++;
    a++;
    S.L(a);
   }
   catch (F<T, string> e67)
   {
    S.L(e67.GetType().Name.Length);
    S.L(68);
    S.Th<T>(7);
    S.L(a);
   }
   catch (E<T>)
   {
    S.L(75);
   }
   S.L(77);
  }
  catch (E<T>)
  {
   a++;
   try
   {
    S.Th<T>(2);
    a++;
    a++;
   }
   catch (E<string> e86)
   {
   }
   S.L(a);
  }
  if (a > 0)
  {
   S.L(89);
  }
  else
  {
   try
   {
    S.Th<T>(3);
    S.L(94);
   }
   catch (E<T>)
   {
    S.Th<T>(6);
    a++;
    S.L(100);
   }
   S.L(101);
   try
   {
    S.L(a);
   }
   finally
   {
    S.L(105);
   }
  }
 }
 if (S.Gt(0, 5))
 {
  S.L(106);
  S.L(109);
 }
 else
 {
  a++;
  S.L(112);
 }
 try
 {
  try
  {
   S.Th<T>(4);
   a++;
  }
  finally
  {
   S.L(118);
  }
  for (int i119 = 0; i119 < 2; i119++)
  {
   S.Th<T>(2);
   S.L(123);
  }
 }
 catch (E<T[]>)
 {
  a++;
  if (!S.On)
  {
   a++;
  }
  S.L(128);
 }
 catch (E0)
 {
  try
  {
   S.L(130);
   S.L(133);
  }
  catch (E<T[]>) when (S.Off)
  {
   a++;
  }
  finally
  {
   S.L(136);
  }
  if (a > 0)
  {
   S.L(138);
   a++;
   S.Th<T>(2);
  }
  else
  {
   S.L(143);
   S.L(a);
   S.L(148);
  }
 }
 finally
 {
  S.L(149);
 }
} }
class C2<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<U>(int a)
{
 S.L(150);
 S.L(a);
 S.Th<U>(1);
} }
class C3<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(155);
 try
 {
  S.Th<T>(0);
  S.L(158);
 }
 catch (Exception)
 {
 }
 for (int i160 = 0; i160 < 2; i160++)
 {
  try
  {
   S.Th<T>(3);
   try
   {
    S.L(164);
   }
   catch (E<T>)
   {
    a++;
    S.L(168);
    S.Th<T>(2);
   }
  }
  catch (F<T, string> e171)
  {
   S.L(e171.GetType().Name.Length);
   if (S.Off)
   {
    S.L(172);
   }
  }
  catch (E0 e174)
  {
   S.L(e174.GetType().Name.Length);
   try
   {
    S.L(176);
   }
   catch (E<T[]> e177)
   {
    S.L(e177.GetType().Name.Length);
    S.L(179);
   }
   catch (E<T>)
   {
    a++;
    S.L(182);
   }
   try
   {
   }
   catch (E<T>)
   {
    S.L(a);
   }
   try
   {
    S.L(187);
    S.L(189);
    S.L(a);
   }
   catch (F<T, string>)
   {
    a++;
    S.L(195);
    S.L(197);
   }
   catch (E<T> e198)
   {
    S.L(e198.GetType().Name.Length);
    S.L(a);
    a++;
    S.L(204);
   }
   finally
   {
    S.L(205);
   }
  }
  catch (E<string>) when (a > 0)
  {
   try
   {
    S.L(a);
    S.L(a);
    S.L(211);
   }
   catch (E<T>) when (S.On)
   {
   }
   catch (E<T>)
   {
    S.L(213);
    S.L(215);
   }
   catch (E<T[]> e216)
   {
    S.L(e216.GetType().Name.Length);
    S.Th<T>(3);
   }
  }
 }
 if (S.Off2(a) != 0)
 {
  if (S.Off2(a) != 0)
  {
   S.Th<T>(1);
   a++;
   S.L(223);
  }
 }
 for (int i225 = 0; i225 < 2; i225++)
 {
  try
  {
   a++;
   S.L(229);
  }
  catch (E0 e230)
  {
   S.L(e230.GetType().Name.Length);
   S.L(a);
  }
  catch (E<T[]>)
  {
   S.L(233);
   a++;
   S.L(a);
  }
  S.L(240);
 }
} }
class C4<T> { [MethodImpl(MethodImplOptions.NoInlining)] public void M(int a)
{
 S.L(241);
 S.L(a);
 try
 {
  try
  {
   S.Th<T>(1);
  }
  catch (F<T, T> e246)
  {
   S.L(e246.GetType().Name.Length);
   S.L(a);
   S.L(250);
  }
  if (S.Rt(2))
  {
   a++;
   a++;
  }
  a++;
 }
 catch (F<T, T>)
 {
  if (a > 1)
  {
   a++;
  }
  try
  {
   S.L(a);
   S.Th<T>(4);
  }
  catch (E<T>)
  {
   S.L(a);
  }
  finally
  {
   S.L(265);
  }
 }
 catch (E<T[]> e266)
 {
  S.L(e266.GetType().Name.Length);
  try
  {
   S.Th<T>(7);
   a++;
  }
  catch (F<T, string>)
  {
   a++;
   S.Th<T>(7);
  }
  finally
  {
   S.L(275);
  }
  if (a > 1)
  {
   a++;
   S.L(279);
   S.Th<T>(1);
  }
 }
} }
class C5<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static void M<U>(int a)
{
 S.L(282);
 try
 {
  if (S.OffT<T>())
  {
   S.L(a);
   try
   {
    a++;
   }
   catch (F<U, string>)
   {
    S.Th<U>(8);
    S.L(290);
   }
   catch (E<T> e291)
   {
   }
   finally
   {
    S.L(292);
   }
   S.L(a);
  }
 }
 catch (E<U> e295)
 {
 }
 a++;
 S.Th<U>(1);
 a++;
 if (S.Off)
 {
  S.L(302);
  try
  {
   S.L(304);
  }
  catch (E<T> e306) when (S.Gt(2, 5))
  {
   S.L(e306.GetType().Name.Length);
   a++;
   S.Th<U>(0);
   a++;
  }
  catch (Exception) { S.L(313); }
  try
  {
   S.L(315);
   S.L(316);
  }
  finally
  {
   S.L(318);
  }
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
  try { C5<string>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5<Version>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
  try { C5<int>.M<object>(k); } catch (Exception e) { S.L(e.GetType().Name.Length + 5000); }
 } if (r == 0 || r == rounds - 1) Console.WriteLine(S.h); if (rounds > 3) Thread.Sleep(3); } } }
