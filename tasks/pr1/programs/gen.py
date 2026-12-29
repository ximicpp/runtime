# gen.py SEED METHODS > prog.cs: int32 programs that the first backend can compile (add, compare, branches, loops, switch, constants), with a few things that it has to refuse
import random,sys
seed=int(sys.argv[1]); N=int(sys.argv[2]); r=random.Random(seed)
K=[0,1,-1,2,3,5,7,-3,10,100,255,256,32767,65535,0x7fffffff,-0x80000000,-0x7fffffff,0x40000000,12345678]
class M:
    def __init__(s,n,inl):
        s.n=n; s.inl=inl; s.np=r.randint(0,6); s.nl=r.randint(1,7); s.loops=0; s.labels=0; s.ro=set(); s.depth=0; s.refuse=r.random()<0.12; s.uns=r.random()<0.25; s.clean=r.random()<0.8; s.calls=r.random()<0.3; s.sw=(not s.clean) or r.random()<0.25; s.nloopvars=0; s.used=set()
        s.vars=[f'p{i}' for i in range(s.np)]+[f'v{i}' for i in range(s.nl)]
    def const(s): return str(r.choice(K)) if r.random()<0.6 else str(r.randint(-300,300))
    def rd(s):
        c=s.vars+list(s.ro)
        if s.clean: c=[v for v in c if v not in s.used]   # x + x becomes a shift, which the backend refuses
        if not c: return s.const()
        v=r.choice(c); s.used.add(v); return v
    def wr(s): return r.choice(s.vars)
    def expr(s,d=0):
        x=r.random()
        if d>(2 if s.clean else 3) or x<(0.45 if s.clean else 0.3): return s.rd() if r.random()<0.75 else s.const()
        if x<0.72: return f'({s.expr(d+1)} + {s.expr(d+1)})'
        if x<0.78: return f'({s.expr(d+1)} {"+ -" if s.clean else "-"}{r.randint(1,99)})'
        if x<0.84: return f'({s.wr()} = {s.expr(d+1)})'
        if x<0.88: return r.choice([f'{s.wr()}++',f'++{s.wr()}',f'({s.wr()} += -1)' if s.clean else f'{s.wr()}--'])
        if x<0.92 and INL and not s.inl and (s.calls or not s.clean):
            c=r.choice(INL); return f'{c.n}({", ".join(s.expr(d+2) for _ in range(c.np))})'
        if x<0.95: return f'({s.cond(d+1)} ? {s.expr(d+1)} : {s.expr(d+1)})'
        if s.refuse and not s.clean: return r.choice([f'checked({s.rd()} + unchecked({s.expr(d+1)}))',f'({s.expr(d+1)} * 3)',f'(int)(byte){s.rd()}',f'({s.rd()} ^ {s.rd()})',f'(int)checked((uint){s.rd()} + (uint){s.rd()})'])
        return f'({s.expr(d+1)} + {s.const()})'
    def cond(s,d=0):
        o=r.choice(['<','<=','>','>=','==','!=']); a,b=s.expr(d+1),s.expr(d+1)
        x=r.random()
        if x<0.2: a,b=f'(uint)({a})',f'(uint)({b})'
        c=f'{a} {o} {b}'
        if d<2 and r.random()<(0.01 if s.clean else 0.2): c=f'({c}) {r.choice(["&&","||"])} ({s.cond(d+1)})'
        if r.random()<0.07: c=f'!({c})'
        return c
    def block(s,ind,n=None,loop=False):
        return ''.join(s.stmt(ind+1,loop) for _ in range(n if n else r.randint(1,4)))
    def stmt(s,ind,loop):
        t='  '*ind; x=r.random(); s.depth+=1; s.used=set()
        try:
            deep=s.depth>4
            if deep or x<0.38: return f'{t}{s.wr()} {r.choice(["=","=","+="])} {s.expr()};\n'
            if x<0.42: return f'{t}{s.wr()}{r.choice(["++"," += -1" if s.clean else "--"])};\n'
            if x<0.62:
                e=f' else {{\n{s.block(ind,loop=loop)}{t}}}' if r.random()<0.5 else ''
                return f'{t}if ({s.cond()}) {{\n{s.block(ind,loop=loop)}{t}}}{e}\n'
            if x<0.80 and s.loops<3:
                s.loops+=1; s.nloopvars+=1; i=f'i{s.nloopvars}'; k=r.randint(0,5); n=r.randint(1,9); f=r.random()
                s.ro.add(i); b=s.block(ind,loop=True); s.ro.discard(i); s.loops-=1
                if f<0.45: return f'{t}for (int {i} = {k}; {i} < {k+n}; {i}++) {{\n{b}{t}}}\n'
                if f<0.6: return f'{t}for (int {i} = {k+n}; {i} >= {k}; {i} += -1) {{\n{b}{t}}}\n'
                if f<0.8: return f'{t}{{ int {i} = {k}; while ({r.choice(["true","true",s.cond()])}) {{ if (++{i} > {k+n}) break;\n{b}{t}}} }}\n'
                return f'{t}{{ int {i} = {k}; do {{ {i}++;\n{b}{t}}} while ({i} < {k+n}); }}\n'
            if x<0.90 and not s.sw: return f'{t}{s.wr()} = {s.expr()};\n'
            if x<0.90:
                m=r.randint(1,3) if s.clean else r.randint(2,9); lo=r.choice([0,0,1,-2,5]); cs=[lo+j for j in range(m)] if r.random()<0.75 else r.sample(range(-50,200),m)
                out=f'{t}switch ({s.expr(2)}) {{\n'
                for c in cs:
                    if r.random()<0.15: out+=f'{t}  case {c}:\n'; continue
                    end=r.choice(['break;','break;','break;',f'return {s.expr(2)};','continue;' if loop else 'break;',f'goto case {r.choice(cs)};' if False else 'break;'])
                    out+=f'{t}  case {c}:\n{s.block(ind+1,r.randint(1,2),loop=False)}{t}    {end}\n'
                out+=f'{t}  default: {s.wr()} += {s.const()}; break;\n{t}}}\n'
                return out
            if x<0.94 and loop: return f'{t}if ({s.cond()}) {r.choice(["break","continue"])};\n'
            if x<0.96: return f'{t}if ({s.cond()}) return {s.expr()};\n'
            if x<0.985:
                s.labels+=1; l=f'L{s.labels}'; b=f'{t}{s.wr()} += {s.expr()};\n'
                return f'{t}if ({s.cond()}) goto {l};\n{b}{t}{l}: {s.wr()} += 1;\n'
            return f'{t}{s.wr()} = {s.expr()};\n'
        finally: s.depth-=1
    def text(s):
        a=', '.join(f'int p{i}' for i in range(s.np)); init=[]
        for i in range(s.nl):
            if s.uns and r.random()<0.6: init.append(f'  int v{i}; Unsafe.SkipInit(out v{i});\n')
            else: init.append(f'  int v{i} = {r.choice([s.const(),"0"]+[f"p{j}" for j in range(s.np)])};\n')
        s.loops=0; b=s.block(0,r.randint(1,2) if s.inl else r.randint(2,6) if s.clean else r.randint(3,9)); 
        res=' + '.join(s.vars) if r.random()<0.8 else s.expr()
        at='AggressiveInlining' if s.inl else 'NoInlining'
        return f'  [MethodImpl(MethodImplOptions.{at})] static int {s.n}({a}) {{ unchecked {{\n{"".join(init)}{b}  return {res};\n  }} }}\n'
INL=[]; t=[]
for i in range(max(2,N//6)):
    m=M(f'S{i}',True); m.np=r.randint(0,3); m.vars=[f'p{i}' for i in range(m.np)]+[f'v{i}' for i in range(m.nl)]; t.append(m.text()); INL.append(m)
ms=[]
for i in range(N): m=M(f'F{i}',False); t.append(m.text()); ms.append(m)
print('// seed',seed); print('using System; using System.Runtime.CompilerServices;\nstatic class P {\n  static readonly int[] A = { '+', '.join(map(str,K))+' };\n  static long H; static void Add(int x) { H = H * 1000003 + x; }')
print('  // leaves numbers on the stack of the interpreter\n  [MethodImpl(MethodImplOptions.NoInlining)] static int Dirty(int a) { int b = a + 7, c = b + a, d = c + b, e = d + c, f = e + d, g = f + e, h = g + f, i = h + g, j = i + h, k = j + i, l = k + j; for (int n = 0; n < 3; n++) { b += c; c += d; d += e; e += f; f += g; g += h; h += i; i += j; j += k; k += l; l += b; } return b + c + d + e + f + g + h + i + j + k + l; }')
print(''.join(t)); print('  static int Main() {')
for m in ms:
    print(f'    H = 0; for (int k = 0; k < 24; k++) {{ Dirty(k); try {{ Add({m.n}({", ".join(f"A[(k * {r.randint(1,9)} + {r.randint(0,18)}) % 19]" for _ in range(m.np))})); }} catch (OverflowException) {{ Add(991); }} }} Console.WriteLine("{m.n} " + H);')
print('    return 100;\n  }\n}')
