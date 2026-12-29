// Windows only: calls with variable arguments between compiled and interpreted code.
// Every case has to give the sum or an InvalidProgramException. Exit code 100 = no other result and no crash.
using System; using System.Runtime.CompilerServices; using System.Runtime.InteropServices; using System.Text;
static class P
{
    [MethodImpl(MethodImplOptions.NoInlining)] static int Sum(__arglist) { ArgIterator a = new ArgIterator(__arglist); int s = 0; while (a.GetRemainingCount() > 0) s += __refvalue(a.GetNextArg(), int); return s; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int NoArgs(int x, __arglist) => x + 5;
    [MethodImpl(MethodImplOptions.NoInlining)] static int CallSum() => Sum(__arglist(1, 2, 3));
    [MethodImpl(MethodImplOptions.NoInlining)] static int CallNoArgs() => NoArgs(1, __arglist(7, "x"));
    [DllImport("msvcrt", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)] static extern int sprintf(StringBuilder b, string format, __arglist);
    [MethodImpl(MethodImplOptions.NoInlining)] static int CallNative() { StringBuilder b = new StringBuilder(100); sprintf(b, "%d", __arglist(6)); return int.Parse(b.ToString()); }
    static int s_bad;
    static void Try(string name, Func<int> f)
    {
        for (int i = 0; i < 3; i++) // the second call must give the same
        {
            string r; try { int v = f(); r = v == 6 ? "6" : "WRONG " + v; } catch (InvalidProgramException) { r = "InvalidProgramException"; } catch (Exception e) { r = "OTHER " + e.GetType(); }
            if (r[0] == 'W' || r[0] == 'O') s_bad++;
            if (i == 0 || r[0] == 'W' || r[0] == 'O') Console.WriteLine(name + ": " + r);
        }
    }
    static int Main() { Try("own method", CallSum); Try("method without ArgIterator", CallNoArgs); Try("native function", CallNative); return s_bad == 0 ? 100 : 1; }
}
