using System; using System.Reflection; using System.Runtime.CompilerServices; using System.Runtime.InteropServices; using System.Runtime.Intrinsics;
[StructLayout(LayoutKind.Explicit)] public struct S { [FieldOffset(0)] public object R; [FieldOffset(16)] public Int128 V; }
[StructLayout(LayoutKind.Explicit)] public struct N { [FieldOffset(0)] public object R; [FieldOffset(8)] public S T; }
[StructLayout(LayoutKind.Explicit)] public struct W { [FieldOffset(0)] public string R; [FieldOffset(16)] public Vector128<int> V; [FieldOffset(32)] public byte B; }
[StructLayout(LayoutKind.Explicit, Pack = 1)] public struct K { [FieldOffset(0)] public string R; [FieldOffset(8)] public byte B; }
[StructLayout(LayoutKind.Explicit)] public class XB { [FieldOffset(0)] public string R; [FieldOffset(8)] public byte B; }
public class XD : XB { public byte C; public string D; }
public class C { public object O; public S A; public N B; public W D; public K E; public byte F; public K G; public string H; }
public class CD : C { public W I; public K J; public byte L; }
static class H<T> { public static K Generic; public static N Big; public static T Value; }
public class Q { public K? A; public byte X; public N? B; public string Y; public W? C; }
static class P
{
    static K sK; static byte sB; static K sK2; static N sN; static K? sQ; static N? sQN; [ThreadStatic] static K tK; [ThreadStatic] static N tN;
    static int bad; static void Eq(string n, object a, object b) { if (!Equals(a, b)) { bad++; Console.WriteLine(n + ": " + a + " expected " + b); } }
    static string X(int i) => new string((char)(65 + i % 26), 5 + i % 7);
    [MethodImpl(MethodImplOptions.NoInlining)] static CD Make(int i) { var c = new CD { O = X(i), F = (byte)i, H = X(i + 1), L = (byte)(i + 9) }; c.A.R = X(i + 2); c.A.V = (Int128)i << 70; c.B.R = X(i + 3); c.B.T.R = X(i + 4); c.B.T.V = -(Int128)i << 66; c.D.R = X(i + 5); c.D.V = Vector128.Create(i); c.D.B = 4; c.E.R = X(i + 6); c.E.B = 5; c.G.R = X(i + 7); c.G.B = 6; c.I.R = X(i + 8); c.I.V = Vector128.Create(-i); c.J.R = X(i + 9); c.J.B = 7; return c; }
    static object F(object o, string n) => o.GetType().GetField(n).GetValue(o);
    [MethodImpl(MethodImplOptions.NoInlining)] static void Check(CD c, int i)
    {
        Eq("O", F(c, "O"), X(i)); Eq("F", F(c, "F"), (byte)i); Eq("H", F(c, "H"), X(i + 1)); Eq("L", F(c, "L"), (byte)(i + 9));
        var a = (S)F(c, "A"); Eq("A.R", a.R, X(i + 2)); Eq("A.V", a.V, (Int128)i << 70); var b = (N)F(c, "B"); Eq("B.R", b.R, X(i + 3)); Eq("B.T.R", b.T.R, X(i + 4)); Eq("B.T.V", b.T.V, -(Int128)i << 66);
        var d = (W)F(c, "D"); Eq("D.R", d.R, X(i + 5)); Eq("D.V", d.V, Vector128.Create(i)); Eq("D.B", d.B, (byte)4); var e = (K)F(c, "E"); Eq("E.R", e.R, X(i + 6)); Eq("E.B", e.B, (byte)5); e = (K)F(c, "G"); Eq("G.R", e.R, X(i + 7)); Eq("G.B", e.B, (byte)6);
        d = (W)F(c, "I"); Eq("I.R", d.R, X(i + 8)); Eq("I.V", d.V, Vector128.Create(-i)); e = (K)F(c, "J"); Eq("J.R", e.R, X(i + 9)); Eq("J.B", e.B, (byte)7);
        Eq("direct", c.B.T.R as string + c.D.R + c.J.R + c.A.V, X(i + 4) + X(i + 5) + X(i + 9) + ((Int128)i << 70));
    }
    static unsafe int Main()
    {
        var all = new CD[4000]; for (int r = 0; r < 5; r++) { for (int i = 0; i < all.Length; i++) all[i] = Make(i + r); GC.Collect(r % 3, GCCollectionMode.Forced, true, true); for (int i = 0; i < all.Length; i += 7) Check(all[i], i + r); }
        var n = new N[1000]; for (int i = 0; i < n.Length; i++) { n[i].R = X(i); n[i].T.R = X(i + 1); n[i].T.V = i; } GC.Collect(); for (int i = 0; i < n.Length; i++) { var b = (N)n.GetValue(i); Eq("array", (string)b.R + b.T.R + b.T.V, X(i) + X(i + 1) + i); }
        var x = new XD { R = "r", B = 1, C = 2, D = "d" }; GC.Collect(); Eq("XD.C", F(x, "C"), (byte)2); Eq("XD.D", F(x, "D"), "d"); Eq("XD.R", F(x, "R"), "r");
        // statics, thread statics, generic statics and Nullable<T>
        for (int i = 0; i < 300; i++)
        {
            sK.R = X(i); sK.B = 1; sB = 9; sK2.R = X(i + 1); sK2.B = 2; sN.R = X(i + 2); sN.T.R = X(i + 3); sN.T.V = i; sQ = new K { R = X(i + 4), B = 3 }; sQN = new N { R = X(i + 5), T = new S { R = X(i + 6), V = -i } }; tK.R = X(i + 7); tK.B = 4; tN.T.R = X(i + 8);
            H<string>.Generic.R = X(i + 9); H<string>.Big.T.R = X(i + 10); H<K>.Value.R = X(i + 11); H<N>.Value.T.R = X(i + 12);
            var q = new Q { A = new K { R = X(i + 13), B = 5 }, X = 6, B = new N { R = X(i + 14), T = new S { R = X(i + 15), V = i } }, Y = X(i + 16), C = new W { R = X(i + 17), V = Vector128.Create(i), B = 7 } }; var qa = new K?[5]; for (int k = 0; k < 5; k++) qa[k] = new K { R = X(i + 18 + k), B = (byte)k };
            GC.Collect(i % 3, GCCollectionMode.Forced, true, true); for (int k = 0; k < 200; k++) X(k);
            Eq("sK", sK.R + sK.B + sB, X(i) + "19"); Eq("sK2", sK2.R + sK2.B, X(i + 1) + "2"); Eq("sN", (string)sN.R + sN.T.R + sN.T.V, X(i + 2) + X(i + 3) + i); Eq("sQ", sQ.Value.R + sQ.Value.B, X(i + 4) + "3"); Eq("sQN", (string)sQN.Value.R + sQN.Value.T.R + sQN.Value.T.V, X(i + 5) + X(i + 6) + -i); Eq("tK", tK.R + tK.B, X(i + 7) + "4"); Eq("tN", tN.T.R, X(i + 8));
            Eq("generic", H<string>.Generic.R + H<string>.Big.T.R + H<K>.Value.R + H<N>.Value.T.R, X(i + 9) + X(i + 10) + X(i + 11) + X(i + 12));
            Eq("Q", q.A.Value.R + q.A.Value.B + q.X + q.B.Value.R + q.B.Value.T.R + q.B.Value.T.V + q.Y + q.C.Value.R + q.C.Value.V + q.C.Value.B, X(i + 13) + "56" + X(i + 14) + X(i + 15) + i + X(i + 16) + X(i + 17) + Vector128.Create(i) + "7");
            var fa = (K)F(q, "A"); Eq("Q.A", fa.R + fa.B, X(i + 13) + "5"); var fb = (N)F(q, "B"); Eq("Q.B", (string)fb.R + fb.T.R + fb.T.V, X(i + 14) + X(i + 15) + i); for (int k = 0; k < 5; k++) Eq("K?[]", qa[k].Value.R + qa[k].Value.B, X(i + 18 + k) + k);
            var st = (K)typeof(P).GetField("sK", BindingFlags.NonPublic | BindingFlags.Static).GetValue(null); Eq("static by reflection", st.R + st.B, X(i) + "1");
        }
        Console.WriteLine("K? " + Unsafe.SizeOf<K?>() + " N? " + Unsafe.SizeOf<N?>() + " W? " + Unsafe.SizeOf<W?>());
        var c0 = Make(1); nint o(ref byte q) => Unsafe.ByteOffset(ref Unsafe.As<XB>(c0).B, ref q) + 16;
        Console.WriteLine("sizes S {0} N {1} W {2} K {3}; offsets A {4} B {5} D {6} E {7} F {8} G {9} I {10} J {11}", Unsafe.SizeOf<S>(), Unsafe.SizeOf<N>(), Unsafe.SizeOf<W>(), Unsafe.SizeOf<K>(), o(ref Unsafe.As<S, byte>(ref c0.A)), o(ref Unsafe.As<N, byte>(ref c0.B)), o(ref Unsafe.As<W, byte>(ref c0.D)), o(ref Unsafe.As<K, byte>(ref c0.E)), o(ref c0.F), o(ref Unsafe.As<K, byte>(ref c0.G)), o(ref Unsafe.As<W, byte>(ref c0.I)), o(ref Unsafe.As<K, byte>(ref c0.J)));
        Console.WriteLine(bad == 0 ? "all right" : bad + " wrong"); return bad == 0 ? 100 : 101;
    }
}
