# gen2.py SEED METHODS [sw] > prog.cs (sw: with switch statements, some of whose cases go back to a label): programs with int, uint, long, ulong, float and double arithmetic, checked arithmetic, division, comparisons as values, shifts.
# The order of exceptions counts: the driver prints which exception came.
import random,sys,re
var=lambda e: re.search(r'\b[pvi]\d',e)
seed=int(sys.argv[1]); N=int(sys.argv[2]); SW=len(sys.argv)>3; r=random.Random(seed)
T=['int','uint','long','ulong','float','double']; W=[5,2,4,2,3,4]
KI=[0,1,-1,2,3,5,7,-3,10,100,255,256,32767,65535,0x7fffffff,-0x80000000,-0x7fffffff,0x40000000,12345678]
KL=KI+[0x7fffffffffffffff,-0x8000000000000000,1<<32,-(1<<32),(1<<33)+5,-(1<<31)-1,0x80000000,123456789012345]
KF=['0','-0.0','1','-1','0.5','1.5','2','3','0.1','-7.25','1e10','-1e-3','NaN','Inf','-Inf','1e30','16777217','Min','Max']
def lit(t,small=False):
    if t in('float','double'):
        k=r.choice(KF) if r.random()<0.6 else str(round(r.uniform(-50,50),2)); q='float' if t=='float' else 'double'; s='f' if t=='float' else 'd'
        k={'NaN':q+'.NaN','Inf':q+'.PositiveInfinity','-Inf':q+'.NegativeInfinity','Min':q+'.Epsilon','Max':q+'.MaxValue'}.get(k,k)
        return k if '.' in k and q in k else f'({k}{s})' if k[0]=='-' else k+s
    v=(r.choice(KI) if t in('int','uint') else r.choice(KL)) if r.random()<0.6 and not small else r.randint(-40,40)
    if t=='int': return f'({v})' if v>-0x80000000 else 'int.MinValue'
    if t=='uint': return f'{v&0xffffffff}u'
    if t=='long': return f'({v}L)' if v>-(1<<63) else 'long.MinValue'
    return f'{v&0xffffffffffffffff}ul'
I=('int','uint','long','ulong')
class M:
    def __init__(s,n,inl):
        s.n=n; s.inl=inl; s.ret=r.choices(T,W)[0]; s.p=[r.choices(T,W)[0] for _ in range(r.randint(0,6))]; s.l=[r.choices(T,W)[0] for _ in range(r.randint(1,6))]; s.nl=0; s.depth=0; s.chk=r.random()<0.35; s.div=r.random()<0.6
        s.v=[(f'p{i}',t) for i,t in enumerate(s.p)]+[(f'v{i}',t) for i,t in enumerate(s.l)]; s.ro=[]
    def rd(s,t):
        c=[n for n,x in s.v+s.ro if x==t]; return r.choice(c) if c else None
    def ex(s,t,d=0):
        x=r.random()
        if d>3 or x<0.28: return (s.rd(t) if r.random()<0.8 else None) or lit(t)
        a=lambda e=0: s.ex(t,d+1+e)
        if t in I:
            if x<0.55:
                o=r.choice(['+','+','-','*','&','|','^']); l,y=a(),a(); e=f'({l} {o} {y})'
                if s.chk and o in '+-*' and r.random()<0.5 and var(e): return f'checked(unchecked({l}) {o} unchecked({y}))'
                return e
            if x<0.65: return f'({a()} {r.choice(["<<",">>",">>>"])} {s.ex("int",d+2) if r.random()<0.5 else r.randint(0,63 if "ong" in t else 31)})'
            if x<0.74 and s.div:
                den=a(1) if r.random()<0.35 else lit(t,True); den=den if not den.strip("()uLl")=='0' else '1' if t!='uint' else '1u'
                num=a(); return f'({num} {r.choice("//%")} {den})' if var(num) else num
            if x<0.79: return f'(-{a()})' if t in('int','long') else f'(~{a()})'
            if x<0.82: return f'(~{a()})'
            if x<0.86 and t=='int': return f'({s.cond(d+1)} ? 1 : 0)'
            if x<0.90 and t in('int','uint'): return f'unchecked(({t})({s.ex("uint" if t=="int" else "int",d+1)}))'
            if x<0.90: return f'unchecked(({t})({s.ex("ulong" if t=="long" else "long",d+1)}))'
        else:
            if x<0.70: return f'({a()} {r.choice("+-*/+*")} {a()})'
            if x<0.80: return f'(-{a()})'
        if x<0.94: return f'({s.cond(d+1)} ? {a()} : {a()})'
        c=[n for n,q in s.v if q==t]
        if x<0.97 and c: return f'({r.choice(c)} = {a()})'
        if INL and not s.inl:
            c=[m for m in INL if m.ret==t]
            if c: m=r.choice(c); return f'{m.n}({", ".join(s.ex(q,d+2) for q in m.p)})'
        return s.rd(t) or lit(t)
    def cond(s,d=0):
        t=r.choices(T,W)[0]; o=r.choice(['<','<=','>','>=','==','!=']); c=f'{s.ex(t,d+1)} {o} {s.ex(t,d+1)}'; x=r.random()
        if x<0.12: c=f'!({c})'
        elif x<0.2 and d<2: c=f'({c}) {r.choice(["&&","||","&","|","^","=="])} ({s.cond(d+1)})'
        return c
    def st(s,ind,loop):
        t='  '*ind; x=r.random(); s.depth+=1
        try:
            if SW and s.depth<4 and r.random()<0.3: return s.sw(ind,loop)
            n,q=r.choice(s.v)
            if s.depth>4 or x<0.45: return f'{t}{n} = {s.ex(q)};\n'
            if x<0.52: return f'{t}{n} {r.choice(["+=","-=","*="])} {s.ex(q)};\n'
            if x<0.56: return f'{t}{n}{r.choice(["++","--"])};\n'
            if x<0.75:
                e=f' else {{\n{s.bl(ind,loop)}{t}}}' if r.random()<0.5 else ''
                return f'{t}if ({s.cond()}) {{\n{s.bl(ind,loop)}{t}}}{e}\n'
            if x<0.88 and s.nl<3:
                s.nl+=1; i=f'i{s.nl}'; q=r.choice(['int','int','long','uint','double']); k=r.randint(0,3); n=r.randint(1,7); suf={'int':'','long':'L','uint':'u','double':'d'}[q]
                s.ro.append((i,q)); b=s.bl(ind,True); s.ro.pop()
                return f'{t}for ({q} {i} = {k}{suf}; {i} < {k+n}{suf}; {i}++) {{\n{b}{t}}}\n'
            if x<0.93 and loop: return f'{t}if ({s.cond()}) {r.choice(["break","continue"])};\n'
            if x<0.96: return f'{t}if ({s.cond()}) return {s.ex(s.ret)};\n'
            return f'{t}_ = {s.ex(q)};\n'
        finally: s.depth-=1
    def sw(s,ind,loop):
        t='  '*ind; k=r.randint(4,9); base=r.choice([0,0,0,1,-2,5,100]); s.nsw=getattr(s,'nsw',0)+1; me=s.nsw; lab=f'L{me}'; back=r.random()<0.45; has=lambda: r.random()<0.85
        q=r.choice(['int','int','int','uint','long']); base=max(base,0) if q=='uint' else base; e=s.ex(q); e=f'({e} & {r.choice([3,7,15])}{"L" if q=="long" else "u" if q=="uint" else ""})' if r.random()<0.75 else e
        if base and r.random()<0.7: e=f'({e} + ({base}))' if q!='uint' else f'({e} + {base}u)'
        cs=[i for i in range(k) if has()] or [0]; o=f'{t}switch ({e}) {{\n'; pend=[]
        for i,c in enumerate(cs):
            o+=f'{t}  case {base+c}:'; 
            if r.random()<0.25 and i+1<len(cs): o+='\n'; continue
            x=r.random(); body=s.bl(ind+1,loop) if r.random()<0.7 else ''
            end=f'goto {lab};' if back and x<0.4 else 'continue;' if loop and x<0.5 else f'goto case {base+r.choice(cs[i:])};' if x<0.6 and i+1<len(cs) and False else f'return {s.ex(s.ret)};' if x<0.65 else 'break;'
            o+=f'\n{body}{t}    {end}\n'
        x=r.random()
        if x<0.6: o+=f'{t}  default:\n{s.bl(ind+1,loop) if x<0.4 else ""}{t}    '+(f'goto {lab};' if back and x<0.3 else 'break;')+'\n'
        o+=f'{t}}}\n'
        if back: c=f'c{me}'; o=f'{t}int {c} = 0;\n{t}{lab}: {c}++;\n{s.bl(ind-1,False)}{t}if ({c} < {r.randint(2,6)}) {{\n{o}{t}}}\n'
        return f'{t}{{\n{o}{t}}}\n'
    def bl(s,ind,loop): return ''.join(s.st(ind+1,loop) for _ in range(r.randint(1,3)))
    def text(s):
        a=', '.join(f'{t} p{i}' for i,t in enumerate(s.p)); init=''.join(f'  {t} v{i} = {lit(t) if r.random()<0.6 else (r.choice([n for n,q in s.v[:len(s.p)] if q==t] or ["default"]))};\n' for i,t in enumerate(s.l))
        b=''.join(s.st(1,False) for _ in range(r.randint(1,2) if s.inl else r.randint(2,6)))
        same=[n for n,q in s.v if q==s.ret]; res=' + '.join(same) if same and r.random()<0.7 else s.ex(s.ret)
        return f'  [MethodImpl(MethodImplOptions.{"AggressiveInlining" if s.inl else "NoInlining"})] static {s.ret} {s.n}({a}) {{ unchecked {{\n{init}{b}  return {res};\n  }} }}\n'
INL=[]; t=[]
for i in range(max(2,N//8)): m=M(f'S{i}',True); m.p=m.p[:3]; m.v=[(f'p{i}',q) for i,q in enumerate(m.p)]+[(f'v{i}',q) for i,q in enumerate(m.l)]; t.append(m.text()); INL.append(m)
ms=[]
for i in range(N): m=M(f'F{i}',False); t.append(m.text()); ms.append(m)
print('// seed',seed); print('using System; using System.Runtime.CompilerServices;\nstatic class P {')
for q in T: print(f'  static readonly {q}[] A{q} = {{ '+', '.join(lit(q) for _ in range(23))+' };')
print('''  static ulong H; static string X;
  static void Add(ulong x) { H = (H ^ x) * 1099511628211UL; }
  static void Add(int x) => Add((ulong)(uint)x); static void Add(uint x) => Add((ulong)x); static void Add(long x) => Add((ulong)x);
  static void Add(float x) => Add(float.IsNaN(x) ? 77UL : BitConverter.SingleToUInt32Bits(x)); static void Add(double x) => Add(double.IsNaN(x) ? 78UL : BitConverter.DoubleToUInt64Bits(x));
  [MethodImpl(MethodImplOptions.NoInlining)] static int Dirty(int a) { int b = a + 7, c = b + a, d = c + b, e = d + c, f = e + d, g = f + e, h = g + f, i = h + g, j = i + h, k = j + i, l = k + j; for (int n = 0; n < 3; n++) { b += c; c += d; d += e; e += f; f += g; g += h; h += i; i += j; j += k; k += l; l += b; } return b + c + d + e + f + g + h + i + j + k + l; }
  static void E(Exception e) { string n = e.GetType().Name; X += n[0]; Add((ulong)n.Length); }''')
print(''.join(t)); print('  static int Main() {')
for m in ms:
    print(f'    H = 0; X = ""; for (int k = 0; k < 30; k++) {{ Dirty(k); try {{ Add({m.n}({", ".join(f"A{q}[(k * {r.randint(1,9)} + {r.randint(0,22)}) % 23]" for q in m.p)})); }} catch (ArithmeticException e) {{ E(e); }} }} Console.WriteLine("{m.n} " + H + " " + X);')
print('    return 100;\n  }\n}')
