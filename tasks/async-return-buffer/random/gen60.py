#!/usr/bin/env python3
"""gen60.py <seed> <methods> <folder>: writes P.cs and Q.cs. P has random callers "x = await F()", Q has the methods F.
F returns, or throws, before or after it is suspended. Each caller has a twin without async, the program compares the results."""
import random,sys,os
seed,N,out=int(sys.argv[1]),int(sys.argv[2]),sys.argv[3]; R=random.Random(seed); os.makedirs(out,exist_ok=True)
T={'B1':('byte A','(byte)v'),'B3':('byte A, B, C','(byte)v|(byte)(v+1)|(byte)(v+2)'),'B5':('byte A, B, C, D, E','(byte)v|1|2|3|(byte)(v+4)'),'B6':('short A, B, C','(short)v|(short)(v+1)|7'),'B7':('byte A, B, C, D, E, F, G','(byte)v|1|2|3|4|5|(byte)(v+6)'),
 'I3':('int A, B, C','v|v+1|v+2'),'L1':('long A','v+(1L<<40)'),'L2':('long A, B','v|~v'),'L3':('long A, B, C','v|~v|v*3L'),'L4':('long A, B, C, D','v|~v|v*3L|5'),'L9':('long A, B, C, D, E, F, G, H, I','v|1|2|3|4|5|6|7|~v'),
 'F2':('float A, B','v|v+0.5f'),'F4':('float A, B, C, D','v|v+0.5f|2|3'),'D3':('double A, B, C','v|v+0.25|3'),'D4':('double A, B, C, D','v|v+0.25|3|4'),'R1':('string A','"r"+v'),'R2':('string A, B','"r"+v|"s"+v'),'R3':('string A, B, C','"r"+v|"s"+v|"t"+v'),
 'RI':('string A; public int B','"r"+v|v'),'IR':('byte A; public string B; public byte C','(byte)v|"q"+v|(byte)(v+9)'),'R5':('string A; public long B; public object C; public decimal D','"r"+v|v|"o"+v|v*1.5m')}
def fields(k): return [x.strip().split()[-1] for p in T[k][0].split(';') for x in p.replace('public','').split(',')]
types=[f"public struct {k} {{ public {T[k][0]}; public {k}(int v) {{ this = default; {' '.join(f'{f} = {e};' for f,e in zip(fields(k),T[k][1].split('|')))} }} public override string ToString() => $\"{'/'.join('{'+f+'}' for f in fields(k))}\"; }}" for k in T]
q=['using System; using System.Runtime.CompilerServices; using System.Threading.Tasks;','public class E : Exception { public int V; public E(int v) { V = v; } }',*types,'public struct W<X> { public int A; public X F; public byte B, C, D; public override string ToString() => $"{A}<{F}>{B}.{C}.{D}"; }',
'''public static class H { static object[] keep = new object[64]; static int n;
  [MethodImpl(MethodImplOptions.NoInlining)] public static void Move() { for (int i = 0; i < 20; i++) keep[n++ & 63] = new byte[100 + i]; if ((n & 0xfff) < 20) GC.Collect(0); }
  // bits of mode: 1 yields, 2 waits for a task that yields, 4 fails, 8 catches an own failure after it yields, 16 yields after 1 and 2 again
  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task Wait(int m) { if ((m & 2) != 0) { await Task.Yield(); Move(); } }
  public static void Fail(int v, int m) { if ((m & 4) != 0) throw new E(v); } }''','public static class Q {']
for k in T:
    A='[MethodImpl(MethodImplOptions.NoInlining)] public static '
    body='if ((m & 1) != 0) await Task.Yield(); H.Move(); await H.Wait(m); if ((m & 8) != 0) { try { await Task.Yield(); throw new E(1); } catch (E) { H.Move(); } } if ((m & 16) != 0) await Task.Yield(); H.Fail(v, m);'
    q+=[f'  {A}async Task<{k}> G{k}(int v, int m) {{ {body} return new {k}(v); }}',f'  {A}{k} S{k}(int v, int m) {{ H.Fail(v, m); return new {k}(v); }}',
        f'  {A}async Task<{k}> X{k}(int v, int m) {{ {k} x = new {k}(v + 50); try {{ x = await G{k}(v, m); }} catch (E) {{ await Task.Yield(); H.Move(); throw; }} finally {{ v++; }} return x; }}']
q+=[f'  [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<X> Gen<X>(X x, int v, int m) {{ {body} return x; }}','}']
p=['using System; using System.Collections.Generic; using System.Runtime.CompilerServices; using System.Threading.Tasks;','public static class P {']
for k in T: p+=[f'  [MethodImpl(MethodImplOptions.NoInlining)] static async Task<{k}> T{k}(int v, int m) => await Q.G{k}(v, m);']
MODES=[0,1,1,2,3,4,5,5,5,6,6,7,8,9,12,13,17,21,21,20]
for i in range(N):
    n=R.randrange(1,5); L=[(f'x{j}',R.choice(list(T)),R.choice('llllwwa')) for j in range(n)]; c=[0]
    def name(l): return l[0] if l[2]=='l' else l[0]+'.F' if l[2]=='w' else l[0]+'[1]'
    def asg(A):
        def f(l,m,g,d): 
            if g=='Gen': return (f'await Q.Gen(new {l[1]}({d}), {d}, {m})' if A else f'Q.S{l[1]}({d}, {m})')
            return f'await {"P" if g=="T" else "Q"}.{g}{l[1]}({d}, {m})' if A else f'Q.S{l[1]}({d}, {m})'
        return f
    def stmt(d,loop):
        x=R.random()
        if x<.55: l=R.choice(L); return ('set',l,R.choice(MODES),R.choice(('G','G','G','X','T','Gen')),f'a + {R.randrange(90)}')
        if x<.62: return ('raw',R.choice(('H.Move();','a = a * 7 + 1;','if ((a & 3) == 1) throw new E(a);')))
        if x<.70: l=R.choice(L); return ('raw',f'log += {name(l)} + ";";')
        if x<.78 and not loop and d<3: c[0]+=1; return ('for',f'i{c[0]}',R.randrange(2,4),block(d+1,True))
        if d>=3: return ('raw','a++;')
        return tr(d,loop)
    def block(d,loop): return [stmt(d,loop) for _ in range(R.randrange(1,4))]
    def tr(d,loop): c[0]+=1; return ('try',block(d+1,loop),R.choice(('catch (E e_) { a += e_.V; ','catch (E e_) when ((e_.V & 1) == 0) { a ^= e_.V; ','catch { a++; ','finally { a--; ')).replace('e_',f'e{c[0]}'),block(d+1,loop) if R.random()<.4 else [])
    top=[tr(0,False) for _ in range(R.randrange(1,4))]+[stmt(0,False)]
    def emit(b,A):
        o=[]
        for s in b:
            if s[0]=='raw': o.append(s[1])
            elif s[0]=='set': o.append(f'{name(s[1])} = {asg(A)(s[1],s[2],s[3],s[4])};')
            elif s[0]=='for': o.append(f'for (int {s[1]} = 0; {s[1]} < {s[2]}; {s[1]}++) {{ {emit(s[3],A)} }}')
            else: o.append(f'try {{ {emit(s[1],A)} }} {s[2]}{emit(s[3],A)} }}')
        return ' '.join(o)
    decl=' '.join(f'{l[1]} {l[0]} = new {l[1]}({j*11+1});' if l[2]=='l' else f'W<{l[1]}> {l[0]} = new W<{l[1]}> {{ A = {j}, F = new {l[1]}({j*11+1}), B = 11, C = 12, D = 13 }};' if l[2]=='w' else f'{l[1]}[] {l[0]} = {{ new {l[1]}(1), new {l[1]}({j*11+1}), new {l[1]}(3) }};' for j,l in enumerate(L))
    end='log += '+' + "|" + '.join(l[0] if l[2]!='a' else f'string.Join(",", {l[0]})' for l in L)+' + "|" + a;'
    for A in (True,False): p.append(f"  [MethodImpl(MethodImplOptions.NoInlining)] static {'async Task<string>' if A else 'string'} {'AS'[not A]}{i}(int a) {{ string log = \"\"; {decl} try {{ {emit(top,A)} }} catch (E e) {{ log += \"E\" + e.V; }} {end} return log; }}")
p.append('  static readonly (Func<int, Task<string>>, Func<int, string>)[] all = { '+', '.join(f'(A{i}, S{i})' for i in range(N))+''' };
  static async Task<int> Run(int rounds) { int bad = 0; for (int r = 0; r < rounds; r++) for (int i = 0; i < all.Length; i++) for (int a = 0; a < 4; a++) { string s = all[i].Item2(a), t; try { t = await all[i].Item1(a); } catch (Exception e) { t = e.GetType().Name; } if (s != t && bad++ < 20) Console.WriteLine($"WRONG {i} a={a} round {r}\\n  expected {s}\\n  got      {t}"); } return bad; }
  static int Main(string[] x) { int bad = Run(x.Length > 0 ? int.Parse(x[0]) : 40).GetAwaiter().GetResult(); Console.WriteLine($"{all.Length} methods, {bad} wrong"); return bad == 0 ? 100 : 101; } }''')
open(out+'/P.cs','w').write('\n'.join(p)+'\n'); open(out+'/Q.cs','w').write('\n'.join(q)+'\n')
