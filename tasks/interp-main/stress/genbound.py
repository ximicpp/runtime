"""genbound.py SEED OUTDIR [SIGS=10] [SITES=5]: one random program about call boundaries (r4.6 / r4.7 interpreter with the optimizer).
Writes OUTDIR/a<seed>.cs (library with half of the callees and callers), m<seed>.cs (main program) and n<seed>.c (part of the native library cbnative).
Every call checks itself: the callee mixes all arguments into one number, the caller computes the same number before the call,
the result is made from it, and values that live across the call, by-value arguments, neighbours of the result and ref arguments are checked afterwards."""
import random, sys
seed = int(sys.argv[1]); out = sys.argv[2]; o = dict(x.split("=") for x in sys.argv[3:]); NS = int(o.get("SIGS", 10)); NK = int(o.get("SITES", 5))
R = random.Random(seed * 7919 + 13); P = f"p{seed}_"
class T:  # cs: C# name, mk(seed) and h(expr, hash): C# expressions; c: C name or None (not for native code); size only approximate
    def __init__(s, cs, mk, h, c=None, cmk=None, ch=None, size=8, gen=True, bit=True, ref=False, refstruct=False, eq=None):
        s.cs, s.mk, s.h, s.c, s.cmk, s.ch, s.size, s.gen, s.bit, s.ref, s.rs = cs, mk, h, c, cmk, ch, size, gen, bit, ref, refstruct
def prim(cs, c, size, fl=0):
    if fl:
        b = "BitConverter.SingleToUInt32Bits" if fl == 4 else "BitConverter.DoubleToUInt64Bits"; suf = "f" if fl == 4 else ""
        return T(cs, lambda s: f"(({cs})(int)(({s}) >> 43) * 0.5{suf})", lambda e, h: f"P.X({h}, {b}({e}))", c, lambda s: f"(({c})(int)(({s}) >> 43) * 0.5{suf})", lambda e, h: f"cbx({h}, cb{'f' if fl == 4 else 'd'}({e}))", size)
    return T(cs, lambda s: f"unchecked(({cs})(({s}) >> 17))", lambda e, h: f"P.X({h}, unchecked((ulong)(long){e}))", c, lambda s: f"(({c})(({s}) >> 17))", lambda e, h: f"cbx({h}, (u64)(s64)({e}))", size)
I8, U8, I16, U16, I32, U32, I64, U64 = [prim(*x) for x in (("sbyte", "signed char", 1), ("byte", "unsigned char", 1), ("short", "short", 2), ("ushort", "unsigned short", 2), ("int", "int", 4), ("uint", "unsigned int", 4), ("long", "s64", 8), ("ulong", "u64", 8))]
F4, F8 = prim("float", "float", 4, 4), prim("double", "double", 8, 8); NI = prim("nint", "s64", 8)
BLIT = [I8, U8, I16, U16, I32, U32, I64, U64, F4, F8, NI]; INTS = [I8, U8, I16, U16, I32, U32, I64, U64, NI]
def m(cs, mk, h, **k): return T(cs, mk, h, bit=False, **k)
BOOL = m("bool", lambda s: f"((({s}) >> 20 & 1) != 0)", lambda e, h: f"P.X({h}, {e} ? 1UL : 0UL)", size=1)
CHAR = m("char", lambda s: f"unchecked((char)(({s}) >> 30))", lambda e, h: f"P.X({h}, {e})", size=2)
ENUM = m("EB", lambda s: f"unchecked((EB)(byte)(({s}) >> 22))", lambda e, h: f"P.X({h}, (ulong){e})", size=1)
HALF = m("Half", lambda s: f"(Half)(int)((({s}) >> 40) & 1023)", lambda e, h: f"P.X({h}, BitConverter.HalfToUInt16Bits({e}))", size=2)
STR = m("string", lambda s: f"P.S({s})", lambda e, h: f"P.HS({e}, {h})", ref=True)
OBJ = m("object", lambda s: f"P.O({s})", lambda e, h: f"P.HO({e}, {h})", ref=True)
ARR = m("int[]", lambda s: f"P.AI({s})", lambda e, h: f"P.HA({e}, {h})", ref=True)
I128 = m("Int128", lambda s: f"P.I128({s})", lambda e, h: f"P.H128({e}, {h})", size=16)
DEC = m("decimal", lambda s: f"new decimal(unchecked((int)(({s}) >> 7)), unchecked((int)(({s}) >> 9)), 77, (({s}) & 1) != 0, 3)", lambda e, h: f"P.HD({e}, {h})", size=16)
V64 = m("Vector64<int>", lambda s: f"P.V64({s})", lambda e, h: f"P.X({h}, {e}.AsUInt64().ToScalar())", size=8)
V128 = m("Vector128<ulong>", lambda s: f"P.V128({s})", lambda e, h: f"P.HV({e}, {h})", size=16)
V256 = m("Vector256<ulong>", lambda s: f"P.V256({s})", lambda e, h: f"P.HV({e}, {h})", size=32)
V512 = m("Vector512<ulong>", lambda s: f"P.V512({s})", lambda e, h: f"P.HV({e}, {h})", size=64)
V2 = m("Vector2", lambda s: f"P.V2({s})", lambda e, h: f"P.HF({e}.X, {e}.Y, 0, 0, {h})", size=8)
V3 = m("Vector3", lambda s: f"P.V3({s})", lambda e, h: f"P.HF({e}.X, {e}.Y, {e}.Z, 0, {h})", size=12)
V4 = m("Vector4", lambda s: f"P.V4({s})", lambda e, h: f"P.HF({e}.X, {e}.Y, {e}.Z, {e}.W, {h})", size=16)
SPAN = m("ReadOnlySpan<int>", lambda s: f"P.AI({s})", lambda e, h: f"P.HA({e}, {h})", size=16, gen=False, refstruct=True)
MSP = m("Span<long>", lambda s: f"P.AL({s})", lambda e, h: f"P.HL({e}, {h})", size=16, gen=False, refstruct=True)
MISC = [BOOL, CHAR, ENUM, HALF, STR, STR, OBJ, ARR, I128, DEC, V64, V128, V256, V512, V2, V3, V4]
defs, cdefs, structs = [], [], []
def struct(i):
    n = f"S{i}"; k = R.choice(["hf4", "hf8", "small", "small", "mix", "mix", "mix", "ints", "refs", "refs", "any", "any", "nested", "nested", "big", "inl", "fix", "union", "pack", "generic", "nullable", "tuple", "vec", "empty", "refstruct"]) if i > 5 else ["hf4", "small", "mix", "refs", "big", "any"][i]
    att, rs = "", ""; body = ""
    if k == "hf4": fs = [F4] * R.randint(1, 5)
    elif k == "hf8": fs = [F8] * R.randint(1, 5)
    elif k == "small": fs = [R.choice([I8, U8, I16, U16, I32, F4]) for _ in range(R.randint(1, 5))]
    elif k == "mix": fs = [R.choice([F4, F8, I32, I64, F4, F8, U8]) for _ in range(R.randint(2, 3))]
    elif k == "ints": fs = [R.choice(INTS) for _ in range(R.randint(1, 6))]
    elif k == "refs": fs = [R.choice([STR, OBJ, ARR, I32, F8, U8, I64]) for _ in range(R.randint(1, 5))]
    elif k == "any": fs = [R.choice(BLIT + MISC) for _ in range(R.randint(1, 7))]
    elif k == "vec": fs = [R.choice([V64, V128, V128, V256, V512, V2, V3, V4, I32])] * R.randint(1, 4)
    elif k == "nested": c = [s for s in structs if not s.rs]; fs = [R.choice(c + BLIT) for _ in range(R.randint(1, 4))]
    elif k == "big": fs = [R.choice(BLIT + (MISC if R.random() < .3 else [])) for _ in range(R.randint(12, 45))]
    elif k == "empty": fs = []
    elif k == "refstruct": fs = [R.choice([SPAN, MSP, I32, STR, F8, I64]) for _ in range(R.randint(1, 3))] + [SPAN]; rs = "ref "
    elif k in ("generic", "tuple", "nullable"):
        c = [s for s in structs if not s.rs] + BLIT + MISC
        if k == "nullable":
            a = R.choice([x for x in c if not x.ref and "?" not in x.cs and "Nullable" not in x.cs]); return T(f"Nullable<{a.cs}>", lambda s: f"(((({s}) >> 5) & 3) == 0 ? default(Nullable<{a.cs}>) : new Nullable<{a.cs}>({a.mk(s)}))", lambda e, h: f"({e}.HasValue ? {a.h('Nullable.GetValueRefOrDefaultRef(in ' + e + ')', h)} : P.X({h}, 99))", size=a.size + 8, bit=False)
        a, b = R.choice(c), R.choice(c); g = "G2" if k == "generic" else "ValueTuple"; f1, f2 = ("a", "b") if k == "generic" else ("Item1", "Item2")
        defs.append(f"public static class {n}X {{ public static ulong H(in {g}<{a.cs}, {b.cs}> v, ulong h) {{ h = {a.h('v.' + f1, 'h')}; return {b.h('v.' + f2, 'h')}; }}\n  public static {g}<{a.cs}, {b.cs}> M(ulong s) {{ {g}<{a.cs}, {b.cs}> v = default; v.{f1} = {a.mk('P.X(s, 1)')}; v.{f2} = {b.mk('P.X(s, 2)')}; return v; }} }}")
        return T(f"{g}<{a.cs}, {b.cs}>", lambda s: f"{n}X.M({s})", lambda e, h: f"{n}X.H({e}, {h})", size=a.size + b.size, bit=False)
    elif k == "inl":
        a = R.choice([x for x in structs if not x.rs and x.size <= 32] + BLIT + MISC); c = R.choice([1, 2, 3, 4, 5, 8, 17])
        defs.append(f"[InlineArray({c})] public struct {n} {{ public {a.cs} e;\n  public static ulong H(in {n} v, ulong h) {{ for (int i = 0; i < {c}; i++) h = {a.h('v[i]', 'h')}; return h; }}\n  public static {n} M(ulong s) {{ {n} v = default; for (int i = 0; i < {c}; i++) v[i] = {a.mk('P.X(s, (ulong)i)')}; return v; }} }}")
        return T(n, lambda s: f"{n}.M({s})", lambda e, h: f"{n}.H({e}, {h})", size=a.size * c, bit=False)
    elif k == "fix":
        a = R.choice([I32, U8, F4, F8, I64, I16]); c = R.choice([1, 2, 3, 4, 5, 8, 16, 33])
        defs.append(f"public unsafe struct {n} {{ public fixed {a.cs} e[{c}];\n  public static ulong H(in {n} v, ulong h) {{ for (int i = 0; i < {c}; i++) h = {a.h('v.e[i]', 'h')}; return h; }}\n  public static {n} M(ulong s) {{ {n} v = default; for (int i = 0; i < {c}; i++) v.e[i] = {a.mk('P.X(s, (ulong)i)')}; return v; }} }}")
        cn = P + n; cdefs.append(f"typedef struct {{ {a.c} e[{c}]; }} {cn};\nstatic u64 {cn}_H({cn} v, u64 h) {{ for (int i = 0; i < {c}; i++) h = {a.ch('v.e[i]', 'h')}; return h; }}\nstatic {cn} {cn}_M(u64 s) {{ {cn} v; for (int i = 0; i < {c}; i++) v.e[i] = {a.cmk('cbx(s, (u64)i)')}; return v; }}")
        return T(n, lambda s: f"{n}.M({s})", lambda e, h: f"{n}.H({e}, {h})", cn, lambda s: f"{cn}_M({s})", lambda e, h: f"{cn}_H({e}, {h})", size=a.size * c)
    elif k == "union":
        a, b = R.choice([(F4, I32), (F8, I64), (I64, F8), (I32, U8), (F4, F4), (I64, I16)]); off = 8 if R.random() < .5 else 0; c = R.choice([F4, I32, F8])
        defs.append(f"[StructLayout(LayoutKind.Explicit)] public struct {n} {{ [FieldOffset(0)] public {a.cs} a; [FieldOffset(0)] public {b.cs} b; {'[FieldOffset(8)] public ' + c.cs + ' c;' if off else ''}\n  public static ulong H(in {n} v, ulong h) {{ h = {a.h('v.a', 'h')}; {'h = ' + c.h('v.c', 'h') + ';' if off else ''} return h; }}\n  public static {n} M(ulong s) {{ {n} v = default; v.a = {a.mk('P.X(s, 1)')}; {'v.c = ' + c.mk('P.X(s, 2)') + ';' if off else ''} return v; }} }}")
        cn = P + n; cdefs.append(f"typedef struct {{ union {{ {a.c} a; {b.c} b; }}; {'CB8 ' + c.c + ' c;' if off else ''} }} {cn};\nstatic u64 {cn}_H({cn} v, u64 h) {{ h = {a.ch('v.a', 'h')}; {'h = ' + c.ch('v.c', 'h') + ';' if off else ''} return h; }}\nstatic {cn} {cn}_M(u64 s) {{ {cn} v; v.a = {a.cmk('cbx(s, 1)')}; {'v.c = ' + c.cmk('cbx(s, 2)') + ';' if off else ''} return v; }}")
        return T(n, lambda s: f"{n}.M({s})", lambda e, h: f"{n}.H({e}, {h})", cn, lambda s: f"{cn}_M({s})", lambda e, h: f"{cn}_H({e}, {h})", size=8 + off)
    elif k == "pack": fs = [R.choice([U8, I32, F4, I64, F8, I16]) for _ in range(R.randint(2, 5))]; att = f"[StructLayout(LayoutKind.Sequential, Pack = {R.choice([1, 2, 4])})] "
    fld = [(f"f{j}", f) for j, f in enumerate(fs)]; r = "scoped in" if rs else "in"
    inl = R.choice(["", "[MethodImpl(MethodImplOptions.AggressiveInlining)] ", "[MethodImpl(MethodImplOptions.NoInlining)] "])
    defs.append(f"{att}public {rs}struct {n} {{ " + " ".join(f"public {f.cs} {x};" for x, f in fld) + f"\n  {inl}public static ulong H({r} {n} v, ulong h) {{ " + " ".join(f"h = {f.h('v.' + x, 'h')};" for x, f in fld) + f" return P.X(h, {len(fs)}); }}\n  {inl}public static {n} M(ulong s) {{ {n} v = default; " + " ".join(f"v.{x} = {f.mk('P.X(s, ' + str(j) + ')')};" for j, (x, f) in enumerate(fld)) + " return v; } }")
    if fs and all(f.c for f in fs) and not att:
        cn = P + n; cdefs.append("typedef struct { " + " ".join(f"{f.c} {x};" for x, f in fld) + f" }} {cn};\nstatic u64 {cn}_H({cn} v, u64 h) {{ " + " ".join(f"h = {f.ch('v.' + x, 'h')};" for x, f in fld) + f" return cbx(h, {len(fs)}); }}\nstatic {cn} {cn}_M(u64 s) {{ {cn} v; " + " ".join(f"v.{x} = {f.cmk('cbx(s, ' + str(j) + ')')};" for j, (x, f) in enumerate(fld)) + " return v; }")
        return T(n, lambda s: f"{n}.M({s})", lambda e, h: f"{n}.H({e}, {h})", cn, lambda s: f"{cn}_M({s})", lambda e, h: f"{cn}_H({e}, {h})", size=sum(f.size for f in fs))
    return T(n, lambda s: f"{n}.M({s})", lambda e, h: f"{n}.H({e}, {h})", size=max(1, sum(f.size for f in fs)), bit=not att and False, gen=not rs, refstruct=bool(rs))
for i in range(R.randint(8, 16)): structs.append(struct(i))
nat = [s for s in structs if s.c]; allT = BLIT + MISC; man = structs + [SPAN, MSP]
class Sig: pass
sigs = []
for i in range(NS):
    s = Sig(); s.i = i; s.native = i % 2 == 0; many = R.random() < .3; n = R.randint(9, 22) if many else R.randint(0, 8); s.shape = R.random()
    pool = (BLIT + nat * 2) if s.native else (allT + man * 3); small = R.random() < .3
    def pick():
        if small and R.random() < .7: return R.choice([I8, U8, I16, U16, I32, F4, F8])
        t = R.choice(pool)
        return t if t.size <= 128 or R.random() < .3 else R.choice(BLIT)
    s.args = [(pick(), "ref" if R.random() < .12 else "") for _ in range(n)]; s.args = [(t, "" if t.rs else r) for t, r in s.args]
    s.ret = None if R.random() < .12 else R.choice(nat * 3 + BLIT) if s.native else R.choice([x for x in man * 3 + allT if not x.rs])
    s.hasrs = any(t.rs for t, _ in s.args); s.throws = R.random() < .2; s.gc = R.random() < .3; s.over = R.random() < .4; s.lt = [t for t, r in s.args]
    sigs.append(s)
K = lambda i: f"{(seed * 1000003 + i * 7907) & 0xffffffff}UL"
def par(s, sep=", ", ptr=False): return sep.join((f"{t.cs}* a{j}" if ptr else f"ref {t.cs} a{j}") if r else f"{t.cs} a{j}" for j, (t, r) in enumerate(s.args))
def pre(x, rest): return x + (", " + rest if rest else "")
rt = lambda s: s.ret.cs if s.ret else "void"
def fnptr(s, kind="managed", ptr=False, first=None): return f"delegate* {kind}<" + "".join(([first + ", "] if first else []) + [(f"{t.cs}*, " if ptr else f"ref {t.cs}, ") if r else f"{t.cs}, " for t, r in s.args]) + rt(s) + ">"
def hashargs(s, h, nm=lambda j: f"a{j}", ptr=False, stmt="h"):
    return f"ulong {stmt} = {h}; " + " ".join(f"{stmt} = {t.h(('(*' + nm(j) + ')') if ptr and r else nm(j), stmt)};" for j, (t, r) in enumerate(s.args))
def body(s, ptr=False, extra="", who="", ref=None):
    b = hashargs(s, K(s.i), ptr=ptr) + extra + " P.last = h;"
    q = random.Random(seed * 31 + s.i * 7 + hash_(who))
    if q.random() < .4 and any(not t.rs for t, r in s.args):  # overwrite parameters, the caller's values must not change
        for j, (t, r) in enumerate(s.args):
            if not r and not t.rs and q.random() < .5: b += f" a{j} = {t.mk('P.X(h, ' + str(50 + j) + ')')}; P.Use({t.h(f'a{j}', '1')});"
    if s.throws and not ptr: b += f" if (P.thr != 0) {{ P.thr = 0; throw new CbEx(h); }}"
    if q.random() < .3: b += " P.G();"
    for j, (t, r) in enumerate(s.args):
        if r: b += f" {'*' if ptr else ''}a{j} = {t.mk('P.X(h, ' + str(100 + j) + ')')};"
    if s.ret: b += " return " + s.ret.mk("h") + ";"
    return b
def hash_(x):
    v = 7
    for c in x: v = (v * 131 + ord(c)) & 0xffffffff
    return v
NI_ = "[MethodImpl(MethodImplOptions.NoInlining)] "
def callees(own):  # static class with every kind of callee
    q = random.Random(seed * 17 + hash_(own)); L = [f"public unsafe class {own} : Base, IFoo {{ public ulong id = 5; public {own}() {{ }} public {own}(ulong x) {{ id = x; }}"]
    for s in sigs:
        ni = NI_ if q.random() < .8 else ""; A = par(s); i = s.i; r = rt(s)
        L.append(f"  {ni}public static {r} F{i}({A}) {{ {body(s, who=own + 'F')} }}")
        L.append(f"  {ni}public {r} I{i}({A}) {{ {body(s, extra=' h = P.X(h, id);', who=own + 'I')} }}")
        L.append(f"  {NI_ if q.random() < .3 else ''}public override {r} V{i}({A}) {{ {body(s, extra=' h = P.X(h, id);', who=own + 'V')} }}")
        L.append(f"  {r} IFoo.J{i}({A}) {{ {body(s, extra=' h = P.X(h, id);', who=own + 'J')} }}")
        L.append(f"  {ni}public static {r} FO{i}({pre('object o', A)}) {{ {body(s, extra=' h = P.X(h, P.HO(o, 3));', who=own + 'O')} }}")
        L.append(f"  {ni}public static {r} FG{i}<T>({pre('T o', A)}) where T : IH {{ {body(s, extra=' h = P.X(h, o.H(3) + (ulong)typeof(T).Name.Length);', who=own + 'G')} }}")
        L.append(f"  {ni}public override {r} GV{i}<T>({pre('T o', A)}) {{ {body(s, extra=' h = P.X(h, ((IH)o).H(3) + (ulong)typeof(T).Name.Length + id);', who=own + 'GV')} }}")
        w = "" if not s.ret else "return "; call = ", ".join(("ref " if rr else "") + f"a{j}" for j, (t, rr) in enumerate(s.args))
        L.append(f"  {ni}public static {r} W{i}({A}) {{ {w}F{i}({call}); }}")  # possible tail call
        order = list(range(len(s.args))); q.shuffle(order); X = ", ".join(("ref " if s.args[j][1] else "") + f"{s.args[j][0].cs} a{j}" for j in order)
        L.append(f"  {ni}public static {r} WP{i}({pre('int z', X)}) {{ {w}F{i}({call}); }}")
        if s.native:
            for cc, nm in (("CallConvCdecl", "U"), ("CallConvMemberFunction", "UM")):
                f0 = "void* self" if nm == "UM" else ""; pp = par(s, ptr=True); pp = pre(f0, pp) if f0 else pp
                if nm == "U" or s.i % 4 == 0: L.append(f"  [UnmanagedCallersOnly(CallConvs = new[] {{ typeof(CallConvCdecl){', typeof(CallConvMemberFunction)' if nm == 'UM' else ''} }})] public static {r} {nm}{i}({pp}) {{ {body(s, ptr=True, extra=' h = P.X(h, *(ulong*)self);' if nm == 'UM' else '', who=own + nm)} }}")
            L.append(f"  [DllImport(\"cbnative\", CallingConvention = CallingConvention.Cdecl, EntryPoint = \"{P}f{i}\"{', SetLastError = true' if q.random() < .3 else ''})] {'[SuppressGCTransition] ' if q.random() < .2 else ''}public static extern {r} N{i}({A});")
            L.append(f"  [DllImport(\"cbnative\", CallingConvention = CallingConvention.Cdecl, EntryPoint = \"{P}c{i}\")] public static extern {r} NC{i}({pre(fnptr(s, 'unmanaged[Cdecl]', True) + ' f', A)});")
            L.append(f"  [DllImport(\"cbnative\", CallingConvention = CallingConvention.Cdecl, EntryPoint = \"{P}c{i}\")] public static extern {r} ND{i}({pre('DN' + str(i) + ' f', A)});")
            L.append(f"  [DllImport(\"cbnative\", CallingConvention = CallingConvention.Cdecl, EntryPoint = \"{P}g{i}\")] public static extern void* NG{i}();")
    L.append("}")
    L.append(f"public struct {own}S : IH, IFoo, IStat<{own}S> {{ public ulong id, pad; public {own}S(ulong x) {{ id = x; pad = ~x; }} public ulong H(ulong h) => P.X(P.X(h, id), pad);")
    for s in sigs: L.append(f"  public {rt(s)} J{s.i}({par(s)}) {{ {body(s, extra=' h = P.X(h, id);', who=own + 'SJ')} }} public static {rt(s)} SV{s.i}({par(s)}) {{ {body(s, who=own + 'SV')} }}")
    L.append("}")
    return "\n".join(L)
sid = [0]
def site(s, q, own, tgt, direct):
    """statements of one call; own = class of this assembly, tgt = class with the callees, direct = tgt can be named here (else use the f_/d_/b_/j_ parameters)"""
    sid[0] += 1; n = sid[0]; S = []; args = s.args; ret = s.ret
    V = ["fp", "fp", "dst", "virt", "iface", "ibox", "reflect", "array", "dclosed", "multi", "conv", "gvirt"] + ["throw"] * (2 if s.throws else 0)
    if direct: V += ["static", "static", "static", "inst", "wrap", "wrapperm", "gen", "gens", "stat", "dinst", "dopen", "lambda", "loop", "async", "field"]
    if s.native: V += ["uco", "native", "ncall", "ndel", "nget", "native", "ncall", "gfp", "mem"]
    if s.hasrs: V = [v for v in V if v not in ("reflect", "async", "lambda", "conv")]
    v = q.choice(V)
    if v == "ndel" and not s.native: v = "fp"
    if v == "mem" and s.i % 4: v = "uco"
    lives = [q.choice(allT + man) for _ in range(q.choice([0, 2, 3, 5, 9]))]
    S.append(f"ulong z = P.X(s, {n});")
    if v in ("lambda", "async", "conv"): lives = [t for t in lives if not t.rs]
    for j, t in enumerate(lives): S.append(f"{t.cs} l{j} = {t.mk(f'P.X(z, {200 + j})')};")
    LH = "2UL"
    S.append("ulong lh = 2; " + " ".join(f"lh = {t.h(f'l{j}', 'lh')};" for j, t in enumerate(lives)))
    for j, (t, r) in enumerate(args): S.append(f"{t.cs} x{j} = {t.mk(f'P.X(z, {j})')};")
    S.append(hashargs(s, K(s.i), lambda j: f"x{j}", stmt="e"))
    if v == "throw" or (s.throws and v in ("static", "fp", "virt", "iface") and q.random() < .5): thr = True
    else: thr = False
    def al(ptr=False, only=None): return ", ".join((("&" if ptr else "ref ") + f"x{j}") if r else (f"x{j}" if t.rs or q.random() < .7 else t.mk(f"P.X(z, {j})")) for j, (t, r) in (enumerate(args) if only is None else [(j, args[j]) for j in only]))
    inst = "e = P.X(e, 5);"; w = "" ; f = f"{tgt}." if direct else None; i = s.i; pre_ = ""; post = ""
    if v == "throw": v = q.choice(["fp", "virt", "iface", "static"] if direct else ["fp", "virt", "iface"])
    if v == "static": c = f"{tgt}.F{i}({al()})"
    elif v == "fp": c = f"{'((' + fnptr(s) + ')&' + tgt + '.F' + str(i) + ')' if direct else 'f_'}({al()})"
    elif v == "dst": pre_ = f"D{i} d = {'P.Rnd() ? ' + tgt + '.F' + str(i) + ' : ' + own + '.F' + str(i) if direct else 'd_'};"; c = f"d({al()})"
    elif v == "multi": pre_ = f"D{i} d = {tgt + '.F' + str(i) if direct else 'd_'}; d += {own}.F{i};" ; c = f"d({al()})"
    elif v == "virt": pre_ = f"Base b = {'new ' + tgt + '()' if direct else 'b_'}; {inst}"; c = f"b.V{i}({al()})"
    elif v == "gvirt":
        pre_ = f"Base b = {'new ' + tgt + '()' if direct else 'b_'}; " ; ty = q.choice(["KR", own + "S", "KR"]); pre_ += f"{ty} o = new {ty}(z); e = P.X(e, o.H(3) + {len(ty)}UL + 5);"; c = f"b.GV{i}<{ty}>({pre('o', al())})"
    elif v == "iface": pre_ = f"IFoo b = {'new ' + tgt + '()' if direct else 'j_'}; {inst}"; c = f"b.J{i}({al()})"
    elif v == "ibox": pre_ = f"IFoo b = {'new ' + tgt + 'S(5)' if direct else 'js_'}; {inst}"; c = f"b.J{i}({al()})"
    elif v == "inst": pre_ = f"{tgt} b = new {tgt}(); {inst}"; c = f"b.I{i}({al()})"
    elif v == "dinst": pre_ = f"D{i} d = new {tgt}().I{i}; {inst}"; c = f"d({al()})"
    elif v == "dopen": pre_ = f"DO{i} d = (DO{i})Delegate.CreateDelegate(typeof(DO{i}), null, typeof(Base).GetMethod(\"V{i}\")); {inst}"; c = f"d({pre('new ' + tgt + '()', al())})"
    elif v == "dclosed": pre_ = f"object o = P.O(z); e = P.X(e, P.HO(o, 3)); D{i} d = {(tgt if direct else own)}.FO{i}; " .replace(f"= {(tgt if direct else own)}.FO{i}", f"= (D{i})Delegate.CreateDelegate(typeof(D{i}), o, typeof({(tgt if direct else own)}).GetMethod(\"FO{i}\"))"); c = f"d({al()})"
    elif v == "lambda": pre_ = f"ulong cz = z; Func<{rt(s)}> d = () => {{ ulong z = cz; return {{0}}; }};" if ret else f"ulong cz = z; Action d = () => {{ ulong z = cz; {{0}}; }};"; inner = f"{tgt}.F{i}({al()})"; pre_ = pre_.replace("{0}", inner); c = "d()"
    elif v == "loop": pre_ = "ulong q = 0; for (int k = 0; k < 3; k++) { " + (f"q ^= {ret.h(f'{tgt}.F{i}({al()})', 'e')};" if ret and not ret.cs.startswith('Nullable') else f"{tgt}.F{i}({al()});") + " " + " ".join(f"x{j} = {t.mk(f'P.X(z, {j})')};" for j, (t, r) in enumerate(args) if r) + " } P.Use(q);"; c = f"{tgt}.F{i}({al()})"
    elif v == "wrap": c = f"{tgt}.W{i}({al()})"
    elif v == "wrapperm":
        q2 = random.Random(seed * 17 + hash_(tgt)); order = None
        c = f"{tgt}.WP{i}(" + ", ".join(["z: 1"] + [f"a{j}: " + (("ref " if r else "") + f"x{j}") for j, (t, r) in enumerate(args)]) + ")"
    elif v in ("gen", "gens"): ty = "KR" if v == "gen" else tgt + "S"; pre_ = f"{ty} o = new {ty}(z); e = P.X(e, o.H(3) + {len(ty)}UL);"; c = f"{tgt}.FG{i}<{ty}>({pre('o', al())})"
    elif v == "stat": c = f"P{i}X.Call<{tgt}S>({al()})"
    elif v == "async": c = f"{own}A.R{i}({al(only=None).replace('ref ', '')}).GetAwaiter().GetResult()" if not any(r for t, r in args) else f"{tgt}.F{i}({al()})"
    elif v == "reflect":
        m_ = f"typeof({tgt}).GetMethod(\"F{i}\")" if direct else "d_.Method"; pre_ = "object[] oa = new object[] { " + ", ".join(f"x{j}" for j in range(len(args))) + " };"; c = (f"({ret.cs})" if ret else "") + f"{m_}.Invoke(null, oa)"; post = " ".join(f"x{j} = ({t.cs})oa[{j}];" for j, (t, r) in enumerate(args) if r)
    elif v == "conv": # called by precompiled/compiled framework code
        if ret and ret.gen and not any(r for t, r in args):
            pre_ = f"int[] ia = new int[] {{ 1, 2 }}; ulong cz = z;"; c = f"Array.ConvertAll<int, {ret.cs}>(ia, k => {{ ulong z = cz; return {(tgt if direct else own)}.F{i}({al()}); }})[1]"
        else: c = f"{'((' + fnptr(s) + ')&' + tgt + '.F' + str(i) + ')' if direct else 'f_'}({al()})"
    elif v in ("array", "field"): c = f"{'((' + fnptr(s) + ')&' + tgt + '.F' + str(i) + ')' if direct else 'f_'}({al()})"
    elif v == "uco": c = f"{'((' + fnptr(s, 'unmanaged[Cdecl]', True) + ')&' + tgt + '.U' + str(i) + ')' if direct else 'u_'}({al(True)})"
    elif v == "mem": pre_ = "ulong self = 77; e = P.X(e, 77);"; c = f"((" + fnptr(s, "unmanaged[Cdecl, MemberFunction]", True, "void*") + f")&{own}.UM{i})({pre('&self', al(True))})"
    elif v == "native": c = f"{own}.N{i}({al()})"
    elif v == "ncall": c = f"{own}.NC{i}({pre('&' + tgt + '.U' + str(i) if direct else 'u_', al())})"
    elif v == "ndel": pre_ = f"DN{i} d = {(tgt if direct else own)}.F{i};"; c = f"{own}.ND{i}({pre('d', al())})"; post = "GC.KeepAlive(d);"
    elif v == "gfp": pre_ = f"DN{i} d = {(tgt if direct else own)}.F{i}; var p = ({fnptr(s, 'unmanaged[Cdecl]', True)})Marshal.GetFunctionPointerForDelegate(d);"; c = f"p({al(True)})"; post = "GC.KeepAlive(d);"
    elif v == "nget": sg = q.random() < .3; c = f"(({fnptr(s, 'unmanaged[Cdecl' + (', SuppressGCTransition' if sg else '') + ']', True)}){own}.NG{i}())({al(True)})"
    else: raise Exception(v)
    S.append(pre_); keep = q.random() < .6
    if thr:
        S.append(f"P.thr = 1; bool got = false; try {{ {c}; }} catch (CbEx x) {{ got = x.H == e; }} P.Ck({n}, got ? 1UL : 0UL, 1);")
        keep = True; post = ""
        for j, (t, r) in enumerate(args): S.append(f"P.Ck({n}, {t.h(f'x{j}', '1')}, {t.h(t.mk(f'P.X(z, {j})'), '1') if not t.cs.startswith('Nullable') else t.h(f'x{j}', '1')});")
    else:
        if ret:
            simple = q.random()
            if v == "array" and ret.gen: S.append(f"var ra = new {ret.cs + '[3]' if not ret.cs.endswith('[]') else ret.cs[:-1] + '3][]'}; ra[0] = {ret.mk('z + 1')}; ra[2] = {ret.mk('z + 2')}; ra[1] = {c}; {post} {ret.cs} r = ra[1]; {{ {ret.cs} n0 = {ret.mk('z + 1')}, n2 = {ret.mk('z + 2')}; P.Ck({n}, {ret.h('ra[0]', '1')}, {ret.h('n0', '1')}); P.Ck({n}, {ret.h('ra[2]', '1')}, {ret.h('n2', '1')}); }}")
            elif v == "field" and ret.gen: S.append(f"var bx = new Bx<{ret.cs}>(); bx.a = z; bx.b = ~z; bx.v = {c}; {post} {ret.cs} r = bx.v; P.Ck({n}, bx.a, z); P.Ck({n}, bx.b, ~z);")
            else: S.append(f"{ret.cs} r = {c}; {post}")
            S.append(f"{ret.cs} w = {ret.mk('e')}; P.Ck({n}, {ret.h('r', '1')}, {ret.h('w', '1')});")
        else: S.append(f"{c}; {post} " + (f"P.Ck({n}, P.last, e);" if v not in ("native", "nget") else ""))
        if v != "multi" or not any(r for t, r in args):
            if not (v == "async"):
                for j, (t, r) in enumerate(args):
                    if r: S.append(f"{{ {t.cs} y = {t.mk('P.X(e, ' + str(100 + j) + ')')}; P.Ck({n}, {t.h(f'x{j}', '1')}, {t.h('y', '1')}); }}")
        if keep:
            for j, (t, r) in enumerate(args):
                if not r: S.append(f"{{ {t.cs} y = {t.mk(f'P.X(z, {j})')}; P.Ck({n}, {t.h(f'x{j}', '1')}, {t.h('y', '1')}); }}")
    if v == "multi" and any(r for t, r in args):  # the second target sees the changed ref arguments: don't check the result
        S = [x if not x.startswith(f"{ret.cs if ret else '@'} w =") and "P.last, e" not in x else "" for x in S]
    S.append("ulong lh2 = 2; " + " ".join(f"lh2 = {t.h(f'l{j}', 'lh2')};" for j, t in enumerate(lives)) + f" P.Ck({n}, lh2, lh);")
    if q.random() < .25: S.insert(len(S) - 1, "P.G();")
    return v, "\n    ".join(S)
HEAD = "using System; using System.Collections.Generic; using System.Numerics; using System.Reflection; using System.Runtime.CompilerServices; using System.Runtime.InteropServices; using System.Runtime.Intrinsics; using System.Threading.Tasks;\n#pragma warning disable\n"
RT = """
public class CbEx : Exception { public ulong H; public CbEx(ulong h) { H = h; } }
public interface IH { ulong H(ulong h); }
public class KR : IH { public ulong v; public string t; public KR(ulong x) { v = x; t = P.S(x); } public ulong H(ulong h) => P.HS(t, P.X(h, v)); }
public class Bx<T> { public ulong a; public T v; public ulong b; }
public struct G2<A, B> { public A a; public B b; }
public enum EB : byte { A, B }
public static class P {
  public static ulong last, use; public static int bad, checks, thr, gcs, gcEvery, rnd; public static readonly object sync = new object();
  [MethodImpl(MethodImplOptions.AggressiveInlining)] public static ulong X(ulong h, ulong v) { h = (h ^ v) * 0x9E3779B97F4A7C15UL; return h ^ (h >> 29); }
  public static ulong X(ulong h, ulong v, int _) => X(h, v);
  [MethodImpl(MethodImplOptions.NoInlining)] public static void Ck(int id, ulong a, ulong b) { checks++; use = X(use, a); if (a != b) { if (bad++ < 40) Console.WriteLine("BAD site " + id + " " + a.ToString("x") + " expected " + b.ToString("x")); } }
  [MethodImpl(MethodImplOptions.NoInlining)] public static void Use(ulong x) { use ^= 1; }
  [MethodImpl(MethodImplOptions.NoInlining)] public static bool Rnd() => (rnd++ & 1) == 0;
  [MethodImpl(MethodImplOptions.NoInlining)] public static void G() { if (gcEvery != 0 && ++gcs % gcEvery == 0) GC.Collect(gcs % 3); else use += (ulong)new byte[100].Length; }
  [MethodImpl(MethodImplOptions.NoInlining)] public static string S(ulong s) => (s >> 13 & 15) == 0 ? null : "t" + (s >> 40);
  [MethodImpl(MethodImplOptions.NoInlining)] public static object O(ulong s) => (s >> 14 & 3) switch { 0 => (object)(long)(s >> 3), 1 => S(s), 2 => new int[] { (int)(s >> 5) }, _ => (object)(double)(int)(s >> 40) };
  public static int[] AI(ulong s) { var a = new int[(int)(s >> 21 & 7)]; for (int i = 0; i < a.Length; i++) a[i] = (int)(s >> i + 8); return a; }
  public static long[] AL(ulong s) { var a = new long[(int)(s >> 23 & 3) + 1]; for (int i = 0; i < a.Length; i++) a[i] = (long)(s >> i + 5); return a; }
  public static ulong HS(string v, ulong h) { if (v == null) return X(h, 1234); foreach (char c in v) h = X(h, c); return h; }
  public static ulong HO(object v, ulong h) => v switch { null => X(h, 11), long l => X(h, (ulong)l), string t => HS(t, h), int[] a => HA(a, h), double d => X(h, BitConverter.DoubleToUInt64Bits(d)), _ => 0 };
  public static ulong HA(ReadOnlySpan<int> v, ulong h) { foreach (int c in v) h = X(h, (ulong)(long)c); return X(h, (ulong)v.Length); }
  public static ulong HL(ReadOnlySpan<long> v, ulong h) { foreach (long c in v) h = X(h, (ulong)c); return X(h, (ulong)v.Length); }
  public static Int128 I128(ulong s) => new Int128(s * 3, ~s); public static ulong H128(Int128 v, ulong h) => X(X(h, (ulong)v), (ulong)(v >> 64));
  public static ulong HD(decimal d, ulong h) { Span<int> b = stackalloc int[4]; decimal.GetBits(d, b); foreach (int c in b) h = X(h, (ulong)(long)c); return h; }
  public static Vector64<int> V64(ulong s) => Vector64.Create(s * 5).AsInt32(); public static Vector128<ulong> V128(ulong s) => Vector128.Create(s, ~s); public static Vector256<ulong> V256(ulong s) => Vector256.Create(s, ~s, s * 3, s * 7);
  public static Vector512<ulong> V512(ulong s) => Vector512.Create(V256(s), V256(s + 9));
  public static ulong HV(Vector128<ulong> v, ulong h) => X(X(h, v.GetElement(0)), v.GetElement(1)); public static ulong HV(Vector256<ulong> v, ulong h) => HV(v.GetUpper(), HV(v.GetLower(), h)); public static ulong HV(Vector512<ulong> v, ulong h) => HV(v.GetUpper(), HV(v.GetLower(), h));
  static float Fl(ulong s, int i) => (int)(s >> 43 + i) * 0.25f; public static Vector2 V2(ulong s) => new Vector2(Fl(s, 0), Fl(s, 1)); public static Vector3 V3(ulong s) => new Vector3(Fl(s, 0), Fl(s, 1), Fl(s, 2)); public static Vector4 V4(ulong s) => new Vector4(Fl(s, 0), Fl(s, 1), Fl(s, 2), Fl(s, 3));
  public static ulong HF(float a, float b, float c, float d, ulong h) => X(X(X(X(h, BitConverter.SingleToUInt32Bits(a)), BitConverter.SingleToUInt32Bits(b)), BitConverter.SingleToUInt32Bits(c)), BitConverter.SingleToUInt32Bits(d));
}
"""
NAT = any(s.native for s in sigs)
common = [RT] + defs + ["public interface IStat<TS> where TS : IStat<TS> { " + " ".join(f"static abstract {rt(s)} SV{s.i}({par(s)});" for s in sigs) + " }"]
common.append("public interface IFoo { " + " ".join(f"{rt(s)} J{s.i}({par(s)});" for s in sigs) + " }")
common.append("public abstract class Base { " + " ".join(f"public abstract {rt(s)} V{s.i}({par(s)}); public abstract {rt(s)} GV{s.i}<T>({pre('T o', par(s))});" for s in sigs) + " }")
for s in sigs:
    a = ", ".join(("ref " if r else "") + f"a{j}" for j, (t, r) in enumerate(s.args))
    common.append(f"public delegate {rt(s)} D{s.i}({par(s)}); public delegate {rt(s)} DO{s.i}({pre('Base b', par(s))});" + (f" [UnmanagedFunctionPointer(CallingConvention.Cdecl)] public delegate {rt(s)} DN{s.i}({par(s)});" if s.native else ""))
    common.append(f"public static class P{s.i}X {{ [MethodImpl(MethodImplOptions.NoInlining)] public static {rt(s)} Call<TS>({par(s)}) where TS : IStat<TS> {{ {'return ' if s.ret else ''}TS.SV{s.i}({a}); }} }}")
kinds = {}
def asyncs(own, tgt):
    L = [f"public static class {own}A {{"]
    for s in sigs:
        if s.hasrs or any(r for t, r in s.args): continue
        a = ", ".join(f"a{j}" for j in range(len(s.args)))
        L.append(f"  public static async Task{'<' + s.ret.cs + '>' if s.ret else ''} R{s.i}({par(s)}) {{ await Task.CompletedTask; if (P.Rnd()) await Task.Yield(); {hashargs(s, K(s.i))} {(s.ret.cs + ' r = ') if s.ret else ''}{tgt}.F{s.i}({a}); {'await Task.CompletedTask; return r;' if s.ret else ''} }}")
    return "\n".join(L + ["}"])
def sites(own, tgt, direct, rr):
    L, C = [f"public static unsafe class {own}C {{"], []
    for s in sigs:
        for k in range(NK if direct else max(1, NK // 2)):
            v, b = site(s, rr, own, tgt, direct); kinds[v] = kinds.get(v, 0) + 1; nm = f"C{s.i}_{k}"
            p = "ulong s" if direct else f"ulong s, {fnptr(s)} f_, D{s.i} d_, Base b_, IFoo j_, IFoo js_" + (f", {fnptr(s, 'unmanaged[Cdecl]', True)} u_" if s.native else "")
            L.append(f"  {NI_}public static void {nm}({p}) {{ // {v}\n    {b}\n  }}")
            C.append(f"{own}C.{nm}(s" + ("" if direct else f", &{tgt}.F{s.i}, {tgt}.F{s.i}, new {tgt}(), new {tgt}(), new {tgt}S(5)" + (f", &{tgt}.U{s.i}" if s.native else "")) + ");")
    return "\n".join(L + ["}"]), C
rr = random.Random(seed * 101 + 5)
aS, aC = sites("KA", "KM", False, rr); aD, aDC = sites("KA", "KA", True, rr); aD = aD.replace("class KAC", "class KAD"); aDC = [c.replace("KAC.", "KAD.") for c in aDC][::3]
mS, mC = sites("KM", "KA", True, rr)
open(f"{out}/a{seed}.cs", "w").write(HEAD + "\n".join(common) + "\n" + callees("KA") + "\n" + asyncs("KA", "KA") + "\n" + aS + "\n" + aD + "\npublic static class UA { [MethodImpl(MethodImplOptions.NoInlining)] public static void UseInterpA() { } }\n")
runs = aC + mC + aDC; rr.shuffle(runs); 
main = "public static class Prog { [MethodImpl(MethodImplOptions.NoInlining)] public static void UseInterpM() { }\n" + "\n".join(f"  {NI_}static unsafe void Part{i}(ulong s) {{ {' '.join(runs[i::8])} }}" for i in range(8)) + """
  public static int Main(string[] args) { int n = args.Length > 0 ? int.Parse(args[0]) : 3; P.gcEvery = args.Length > 1 ? int.Parse(args[1]) : 0; UA.UseInterpA(); UseInterpM(); return Go(n); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int Go(int n) { int ex = 0;
    for (int r = 0; r < n; r++) { ulong s = P.X((ulong)r, """ + K(999) + """); """ + " ".join(f"try {{ Part{i}(s); }} catch (Exception x) {{ if (ex++ < 3) Console.WriteLine(\"EXC \" + x); }}" for i in range(8)) + """ if (n > 5 && r < 6) System.Threading.Thread.Sleep(20); }
    """ + (f"int nb = NatBad(); " if NAT else "int nb = 0; ") + """Console.WriteLine($"checks {P.checks} bad {P.bad} native {nb} exceptions {ex} sum {P.use:x}"); return P.bad + ex + nb == 0 ? 100 : 101; }
""" + (f"  [DllImport(\"cbnative\", CallingConvention = CallingConvention.Cdecl, EntryPoint = \"{P}bad\")] static extern int NatBad();\n" if NAT else "") + "}\n"
open(f"{out}/m{seed}.cs", "w").write(HEAD + callees("KM") + "\n" + asyncs("KM", "KA") + "\n" + mS + "\n" + main)
C = ["/* seed %d */" % seed] + cdefs + [f"static int {P}nbad;", f"CBEXPORT int {P}bad(void) {{ return {P}nbad; }}"]
for s in sigs:
    if not s.native: continue
    pa = [f"{t.c}{'*' if r else ''} a{j}" for j, (t, r) in enumerate(s.args)]; ty = ", ".join(f"{t.c}{'*' if r else ''}" for t, r in s.args) or "void"; r_ = s.ret.c if s.ret else "void"
    h = f"u64 h = {K(s.i).replace('UL', 'ULL')}; " + " ".join(f"h = {t.ch(('(*a%d)' % j) if r else 'a%d' % j, 'h')};" for j, (t, r) in enumerate(s.args))
    wr = " ".join(f"*a{j} = {t.cmk('cbx(h, ' + str(100 + j) + ')')};" for j, (t, r) in enumerate(s.args) if r)
    C.append(f"CBEXPORT {r_} {P}f{s.i}({', '.join(pa) or 'void'}) {{ {h} {wr} {'return ' + s.ret.cmk('h') + ';' if s.ret else ''} }}")
    C.append(f"CBEXPORT void* {P}g{s.i}(void) {{ return (void*){P}f{s.i}; }}")
    chk = " ".join(f"if ({t.ch('a%d' % j, '1')} != b{j}) {P}nbad++;" for j, (t, r) in enumerate(s.args) if not r); sv = " ".join(f"volatile u64 b{j} = {t.ch('a%d' % j, '1')};" for j, (t, r) in enumerate(s.args) if not r)
    C.append(f"CBEXPORT {r_} {P}c{s.i}({', '.join([f'{r_} (*f)({ty})'] + pa)}) {{ {h} {sv} volatile u64 g0 = h, g1 = ~h; {r_ + ' r = ' if s.ret else ''}f({', '.join(f'a{j}' for j in range(len(s.args)))}); if (g0 != h || g1 != ~h) {P}nbad++; {chk} " + (f"{{ {s.ret.c} w = {s.ret.cmk('h')}; if ({s.ret.ch('r', '1')} != {s.ret.ch('w', '1')}) {P}nbad++; }} return r;" if s.ret else "") + " }")
open(f"{out}/n{seed}.c", "w").write("\n".join(C) + "\n")
if o.get("V"): print(kinds)
