#!/usr/bin/env python3
"""gendel.py SEED [N] [x] (environment NOREF=1: no object references, so that a runtime without the fix gives wrong values instead of a crash): C# program with N random signatures; each is called directly (expected) and through delegates to a static method,
an open instance method of a class, an open instance method of a struct (first argument by ref) and a static method that returns a large struct.
Arguments: many near the borders of the integer and floating point registers of the System V x64 calling convention."""
import os, random, sys
r = random.Random(int(sys.argv[1])); NOREF = "NOREF" in os.environ; REF = "long" if NOREF else "string"; N = int(sys.argv[2]) if len(sys.argv) > 2 else 40; SPECIAL = len(sys.argv) > 3   # third argument: also vectors, tuples, padded, overlapping and nested structs
PR = ["int", "long", "float", "double", "byte", "short", REF]
out = ["using System;", "using System.Numerics;", "using System.Reflection;", "using System.Runtime.InteropServices;", "using System.Runtime.Intrinsics;", "using System.Runtime.CompilerServices;", "public struct Ret { public string s; public long a, b, c; }"]
structs = {}
SP = {  # special types: declaration, value, text
 "PadL": ("[StructLayout(LayoutKind.Sequential, Size = 16)] public struct PadL { public long a; }", lambda: "new PadL { a = %s }" % val("long"), lambda e: '%s.a + " "' % e),
 "PadF": ("[StructLayout(LayoutKind.Sequential, Size = 12)] public struct PadF { public float a; }", lambda: "new PadF { a = %s }" % val("float"), lambda e: '%s.a + " "' % e),
 "Ovl": ("[StructLayout(LayoutKind.Explicit)] public struct Ovl { [FieldOffset(0)] public float a; [FieldOffset(4)] public int b; [FieldOffset(8)] public double c; }", lambda: "new Ovl { a = %s, b = %s, c = %s }" % (val("float"), val("int"), val("double")), lambda e: '%s.a + " " + %s.b + " " + %s.c + " "' % (e, e, e)),
 "Arr3": ("[InlineArray(3)] public struct Arr3 { float e0; public static Arr3 Make(float a, float b, float c) { Arr3 x = default; x[0] = a; x[1] = b; x[2] = c; return x; } }", lambda: "Arr3.Make(%s, %s, %s)" % (val("float"), val("float"), val("float")), lambda e: '%s[0] + " " + %s[1] + " " + %s[2] + " "' % (e, e, e)),
 "Nest": ("public struct NestI { public float a, b; } public struct Nest { public NestI i; public object o; }", lambda: "new Nest { i = new NestI { a = %s, b = %s }, o = %s }" % (val("float"), val("float"), val("string")), lambda e: '%s.i.a + " " + %s.i.b + " " + %s.o + " "' % (e, e, e)),
 "Vector2": ("", lambda: "new Vector2(%s, %s)" % (val("float"), val("float")), lambda e: '%s + " "' % e),
 "Vector3": ("", lambda: "new Vector3(%s, %s, %s)" % (val("float"), val("float"), val("float")), lambda e: '%s + " "' % e),
 "Vector4": ("", lambda: "new Vector4(%s, %s, %s, %s)" % (val("float"), val("float"), val("float"), val("float")), lambda e: '%s + " "' % e),
 "Vector128<float>": ("", lambda: "Vector128.Create(%s, %s, %s, %s)" % (val("float"), val("float"), val("float"), val("float")), lambda e: '%s + " "' % e),
 "Vector256<double>": ("", lambda: "Vector256.Create(%s, %s, %s, %s)" % (val("double"), val("double"), val("double"), val("double")), lambda e: '%s + " "' % e),
 "(int, float)": ("", lambda: "(%s, %s)" % (val("int"), val("float")), lambda e: '%s + " "' % e),
 "(double, string)": ("", lambda: "(%s, %s)" % (val("double"), val("string")), lambda e: '%s + " "' % e),
 "double?": ("", lambda: "(double?)%s" % val("double"), lambda e: '%s + " "' % e),
 "Half": ("", lambda: "(Half)%s" % val("float"), lambda e: '%s + " "' % e),
 "Int128": ("", lambda: "new Int128(%dUL, %dUL)" % (r.randint(1, 9), r.randint(1, 9)), lambda e: '%s + " "' % e),
}
if NOREF: del SP["Nest"], SP["(double, string)"]
def mkstruct():
    k = r.random()
    if SPECIAL and k < .35: return r.choice(list(SP))
    k = r.random()
    if k < 0.45: f = [r.choice(["long", "int", REF]), r.choice(["double", "float"])]; r.shuffle(f)      # both kinds of registers
    elif k < 0.6: f = ["float", "float", r.choice(["int", "short", "byte", "float"])] + (["float"] if r.random() < .3 else [])
    elif k < 0.7: f = [r.choice(["float", "double"])] * r.choice([1, 2])
    elif k < 0.8: f = [r.choice(["long", REF, "int"]) for _ in range(r.choice([1, 2]))]
    else: f = [r.choice(PR) for _ in range(r.randint(1, 5))]
    n = "S" + "".join(x[0] for x in f) + "_" + str(len(f))
    f = tuple(f); n = "S_" + "_".join(f)
    structs[n] = f; return n
def sig():
    ngp = r.choice([3, 4, 5, 5, 6, 7]); a = [r.choice(["long", "int", REF]) for _ in range(ngp)]
    nst = r.choice([1, 1, 2, 3, 4]); b = [mkstruct() for _ in range(nst)]
    nfp = r.choice([0, 1, 3, 6, 7, 8, 9, 11]); c = [r.choice(["double", "double", "float"]) for _ in range(nfp)]
    k = r.random()
    if k < .35: s = a + b + c
    elif k < .55: s = a + c[:len(c)//2] + b + c[len(c)//2:]
    else: s = a + b + c; r.shuffle(s)
    if r.random() < .4: s += [r.choice(PR) for _ in range(r.randint(1, 3))]
    return s
cnt = [0]
def val(t):
    if t in SP: return SP[t][1]()
    cnt[0] += 1; v = cnt[0]
    if t in structs: return "new %s { %s }" % (t, ", ".join("f%d = %s" % (i, val(x)) for i, x in enumerate(structs[t])))
    return {"int": str(v), "long": "0x%xL" % (v * 0x100000001), "float": "%d.5f" % v, "double": "%d.25" % v, "byte": str(v % 200 + 1), "short": str(v), "string": '"s%d"' % v}[t]
def show(t, e):
    if t in SP: return SP[t][2](e)
    if t in structs: return " + ".join(show(x, "%s.f%d" % (e, i)) for i, x in enumerate(structs[t]))
    return "%s + \" \"" % e
body = []; main = []
for i in range(N):
    s = sig(); ps = ", ".join("%s p%d" % (t, k) for k, t in enumerate(s)); an = ", ".join("p%d" % k for k in range(len(s)))
    cnt[0] = 0; vals = ", ".join(val(t) for t in s); sh = " + ".join(show(t, "p%d" % k) for k, t in enumerate(s)) or '""'
    body += ["public delegate string D%d(%s);" % (i, ps), "public delegate Ret R%d(%s);" % (i, ps), "public delegate string C%d(K%d o, %s);" % (i, i, ps), "public delegate string V%d(ref W%d o, %s);" % (i, i, ps),
      "public class K%d { public string k = \"k\"; [MethodImpl(MethodImplOptions.NoInlining)] public string M(%s) => k + %s; [MethodImpl(MethodImplOptions.NoInlining)] public static string S(%s) => %s; [MethodImpl(MethodImplOptions.NoInlining)] public static Ret SR(%s) => new Ret { s = %s, a = 1, b = 2, c = 3 }; }" % (i, ps, sh, ps, sh, ps, sh),
      "public struct W%d { public string k; [MethodImpl(MethodImplOptions.NoInlining)] public string M(%s) => k + %s; }" % (i, ps, sh)]
    main += ["static void T%d() {" % i, "  string e = K%d.S(%s);" % (i, vals), "  D%d d = K%d.S; Check(%d, \"static\", e, () => d(%s));" % (i, i, i, vals), "  R%d q = K%d.SR; Check(%d, \"retbuf\", e + 123, () => { Ret x = q(%s); return x.s + x.a + x.b + x.c; });" % (i, i, i, vals),
      "  var c = (C%d)Delegate.CreateDelegate(typeof(C%d), null, typeof(K%d).GetMethod(\"M\")); Check(%d, \"open\", \"k\" + e, () => c(new K%d(), %s));" % (i, i, i, i, i, vals),
      "  var v = (V%d)Delegate.CreateDelegate(typeof(V%d), null, typeof(W%d).GetMethod(\"M\")); W%d w = new W%d { k = \"w\" }; Check(%d, \"openstruct\", \"w\" + e, () => v(ref w, %s));" % (i, i, i, i, i, i, vals), "}"]
out += [d for d, _, _ in SP.values() if d]
for n, f in structs.items(): out.append("public struct %s { %s }" % (n, " ".join("public %s f%d;" % (t, k) for k, t in enumerate(f))))
out += body + ["static class P {", "static int bad, all;", "[MethodImpl(MethodImplOptions.NoInlining)] static unsafe void Fill() { long* p = stackalloc long[256]; for (int i = 0; i < 256; i++) p[i] = -0x3333333333333334; GC.KeepAlive((long)p); }   // leaves 0xCC bytes in the unused halves of the argument slots", "static void Check(int i, string k, string e, Func<string> f) { all++; string g; Fill(); try { g = f(); } catch (Exception x) { g = x.GetType().Name; } if (g != e) { bad++; Console.WriteLine($\"{i} {k}\\n  expected {e}\\n  result   {g}\"); } }"]
out += main + ["static int Main() { %s Console.WriteLine($\"{bad} of {all} wrong\"); return bad == 0 ? 100 : 101; }" % " ".join("T%d();" % i for i in range(N)), "}"]
print("\n".join(out))
