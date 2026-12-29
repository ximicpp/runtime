// Number 139: the order of volatile. ldobj / stobj / cpblk against ordinary accesses (message passing between two threads).
// VO [seconds] : prints for each kind how often the reader saw the new flag but old data. volatile kinds must print 0; "plain" kinds show that the machine reorders at all (Arm64).
// 100 = all volatile kinds 0, 101 = not.
using System; using System.Reflection; using System.Reflection.Emit; using System.Threading; using System.Runtime.InteropServices;
public struct S16 { public long A, B; }
static unsafe class P
{
    delegate void W(long* data, S16* flag, S16* tmp, long* stop); delegate long R(long* data, S16* flag, S16* tmp, long* stop);
    static TypeBuilder tb;
    static void Store(ILGenerator g, string k) { // stack: nothing; copies *tmp (arg 2) to *flag (arg 1)
        g.Emit(OpCodes.Ldarg_1);
        if (k.EndsWith("cpblk")) { g.Emit(OpCodes.Ldarg_2); g.Emit(OpCodes.Ldc_I4, 16); if (k[0] == 'v') g.Emit(OpCodes.Volatile); g.Emit(OpCodes.Cpblk); }
        else { g.Emit(OpCodes.Ldarg_2); g.Emit(OpCodes.Ldobj, typeof(S16)); if (k[0] == 'v') g.Emit(OpCodes.Volatile); g.Emit(OpCodes.Stobj, typeof(S16)); } }
    static void Load(ILGenerator g, string k) { // copies *flag to *tmp
        g.Emit(OpCodes.Ldarg_2);
        if (k.EndsWith("cpblk")) { g.Emit(OpCodes.Ldarg_1); g.Emit(OpCodes.Ldc_I4, 16); if (k[0] == 'v') g.Emit(OpCodes.Volatile); g.Emit(OpCodes.Cpblk); }
        else { g.Emit(OpCodes.Ldarg_1); if (k[0] == 'v') g.Emit(OpCodes.Volatile); g.Emit(OpCodes.Ldobj, typeof(S16)); g.Emit(OpCodes.Stobj, typeof(S16)); } }
    static void Writer(string k) { var g = tb.DefineMethod("W_" + k, MethodAttributes.Public | MethodAttributes.Static, typeof(void), new[] { typeof(long*), typeof(S16*), typeof(S16*), typeof(long*) }).GetILGenerator();
        var i = g.DeclareLocal(typeof(long)); var top = g.DefineLabel(); g.MarkLabel(top);
        g.Emit(OpCodes.Ldloc, i); g.Emit(OpCodes.Ldc_I8, 1L); g.Emit(OpCodes.Add); g.Emit(OpCodes.Stloc, i);
        g.Emit(OpCodes.Ldarg_2); g.Emit(OpCodes.Ldloc, i); g.Emit(OpCodes.Stind_I8);       // tmp.A = i
        g.Emit(OpCodes.Ldarg_0); g.Emit(OpCodes.Ldloc, i); g.Emit(OpCodes.Stind_I8);       // *data = i
        Store(g, k);                                                                        // *flag = tmp
        g.Emit(OpCodes.Ldarg_3); g.Emit(OpCodes.Volatile); g.Emit(OpCodes.Ldind_I8); g.Emit(OpCodes.Ldc_I8, 0L); g.Emit(OpCodes.Beq, top); g.Emit(OpCodes.Ret); }
    static void Reader(string k) { var g = tb.DefineMethod("R_" + k, MethodAttributes.Public | MethodAttributes.Static, typeof(long), new[] { typeof(long*), typeof(S16*), typeof(S16*), typeof(long*) }).GetILGenerator();
        var bad = g.DeclareLocal(typeof(long)); var d = g.DeclareLocal(typeof(long)); var top = g.DefineLabel(); var ok = g.DefineLabel(); g.MarkLabel(top);
        Load(g, k); g.Emit(OpCodes.Ldarg_0); g.Emit(OpCodes.Ldind_I8); g.Emit(OpCodes.Stloc, d);  // tmp = *flag; d = *data
        g.Emit(OpCodes.Ldloc, d); g.Emit(OpCodes.Ldarg_2); g.Emit(OpCodes.Ldind_I8); g.Emit(OpCodes.Bge, ok);
        g.Emit(OpCodes.Ldloc, bad); g.Emit(OpCodes.Ldc_I8, 1L); g.Emit(OpCodes.Add); g.Emit(OpCodes.Stloc, bad); g.MarkLabel(ok);
        g.Emit(OpCodes.Ldarg_3); g.Emit(OpCodes.Volatile); g.Emit(OpCodes.Ldind_I8); g.Emit(OpCodes.Ldc_I8, 0L); g.Emit(OpCodes.Beq, top); g.Emit(OpCodes.Ldloc, bad); g.Emit(OpCodes.Ret); }
    static int Main(string[] a)
    {
        double sec = a.Length > 0 ? double.Parse(a[0], System.Globalization.CultureInfo.InvariantCulture) : 5; string[] K = { "plain_obj", "volatile_obj", "plain_cpblk", "volatile_cpblk" };
        tb = AssemblyBuilder.DefineDynamicAssembly(new AssemblyName("VOemit"), AssemblyBuilderAccess.Run).DefineDynamicModule("m").DefineType("VOemit", TypeAttributes.Public);
        foreach (string k in K) { Writer(k); Reader(k); } Type t = tb.CreateType(); byte* m = (byte*)NativeMemory.AlignedAlloc(65536, 16384); int rc = 100;
        foreach (string k in K)
        {
            new Span<byte>(m, 65536).Clear(); long* data = (long*)m; S16* flag = (S16*)(m + 4096); S16* tw = (S16*)(m + 16384); S16* tr = (S16*)(m + 32768); long* stop = (long*)(m + 49152); long bad = 0;
            var w = t.GetMethod("W_" + k).CreateDelegate<W>(); var r = t.GetMethod("R_" + k).CreateDelegate<R>();
            var tw_ = new Thread(() => w(data, flag, tw, stop)); var tr_ = new Thread(() => bad = r(data, flag, tr, stop)); tw_.Start(); tr_.Start(); Thread.Sleep((int)(sec * 1000)); Volatile.Write(ref *stop, 1); tw_.Join(); tr_.Join();
            Console.WriteLine($"{k}: {tw->A} writes, {bad} wrong"); if (k[0] == 'v' && bad != 0) rc = 101;
        }
        return rc;
    }
}
