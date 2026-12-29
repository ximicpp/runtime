// Time per call of precompiled methods from interpreted code: shows whether calls go directly or through a call stub.
using System; using System.Diagnostics; using System.Runtime.CompilerServices; using System.Runtime.Intrinsics;
static class Speed
{
    const int N = 1_000_000;
    static double Time(string name, Action<int> loop)
    {
        for (int i = 0; i < 200; i++) loop(50);
        System.Threading.Thread.Sleep(200);
        double best = double.MaxValue;
        for (int i = 0; i < 12; i++) { long t = Stopwatch.GetTimestamp(); loop(N); best = Math.Min(best, Stopwatch.GetElapsedTime(t).TotalNanoseconds / N); }
        Console.WriteLine($"{name,-34}{best,7:F1} ns"); return best;
    }
    static int s_i; static double s_d; static Big s_b; static Two s_t; static Vector128<int> s_v; static Four s_f; static float s_r; static Sixteen s_x;
    static void Empty(int n) { for (int i = 0; i < n; i++) s_i = i; }
    static void Int2(int n) { for (int i = 0; i < n; i++) s_i = Lib.Int2(i, 5); }
    static void Double2(int n) { double x = 1.5; for (int i = 0; i < n; i++) s_d = Lib.Double2(x, 2.5); }
    static void Mixed(int n) { double x = 1.5; for (int i = 0; i < n; i++) s_d = Lib.Mixed(i, x, i, 2.5f); }
    static void SmallStruct(int n) { Two t = s_t; for (int i = 0; i < n; i++) s_i = Lib.Small(t); }
    static void BigStruct(int n) { Big b = s_b; for (int i = 0; i < n; i++) s_i = Lib.Large(b); }
    static void BigResult(int n) { for (int i = 0; i < n; i++) s_b = Lib.Make(i); }
    static void FourFields(int n) { Four f = s_f; for (int i = 0; i < n; i++) s_r = Lib.Fields(f); }
    static void FourVector(int n) { Four f = s_f; for (int i = 0; i < n; i++) s_r = Lib.AsVector(f); }
    static void FourNegate(int n) { Four f = s_f; for (int i = 0; i < n; i++) s_f = Lib.Negate(f); }
    static void FourNested(int n) { for (int i = 0; i < n; i++) s_f = Lib.Negate(Lib.MakeFour(1)); }
    static void SixteenNested(int n) { for (int i = 0; i < n; i++) s_x = Lib.Negate(Lib.MakeSixteen(1)); }
    static void Vector(int n) { Vector128<int> v = s_v; for (int i = 0; i < n; i++) s_v = Lib.Vector(v, v); }
    static void Ints8(int n) { for (int i = 0; i < n; i++) s_i = Lib.Ints8(i, 1, 2, 3, 4, 5, 6, 7); }
    static void Doubles8(int n) { double x = 1.5; for (int i = 0; i < n; i++) s_d = Lib.Doubles8(x, x, x, x, x, x, x, x); }
    static void Doubles9(int n) { double x = 1.5; for (int i = 0; i < n; i++) s_d = Lib.Doubles9(x, x, x, x, x, x, x, x, x); }
    static void Virtual(int n) { Lib.Base o = Lib.Create(); double x = 1.5; for (int i = 0; i < n; i++) s_d = o.Get(x); }
    static void Delegate(int n) { Func<double, double> f = Lib.Get; double x = 1.5; for (int i = 0; i < n; i++) s_d = f(x); }
    static void DelegateOfInstance(int n) { Func<double, double> f = Lib.Create().Get; double x = 1.5; for (int i = 0; i < n; i++) s_d = f(x); }
    static int Main()
    {
        Time("loop alone", Empty); Time("2 int", Int2); Time("2 double", Double2); Time("int, double, long, float", Mixed);
        Time("struct of 8 bytes", SmallStruct); Time("struct of 24 bytes", BigStruct); Time("returns a struct of 24 bytes", BigResult);
        Time("4 float, read one by one", FourFields); Time("4 float, read as a vector", FourVector);
        Time("4 float -> 4 float", FourNegate); Time("the same of a call's result", FourNested); Time("16 float of a call's result", SixteenNested); Time("2 Vector128", Vector); Time("8 int", Ints8); double direct = Time("8 double", Doubles8), stub = Time("9 double (always the stub)", Doubles9);
        Time("virtual, double", Virtual); Time("delegate, static method", Delegate); Time("delegate, instance method", DelegateOfInstance);
        Console.WriteLine($"8 double / 9 double = {direct / stub:F2}: {(direct < 0.7 * stub ? "DIRECT" : "through the stub")}");
        return 100;
    }
}
