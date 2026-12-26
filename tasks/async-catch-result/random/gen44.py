#!/usr/bin/env python3
"""gen44.py <seed> <methods> <folder> [wide]: writes P.cs and Q.cs, random runtime async methods A<i> in two assemblies, each with a twin S<i> without async.
The programs compare every result with the twin. P has the layers 0 and 2, Q has 1 and 3. A method calls only methods of lower layers; Q calls P through Slot.
Without "wide" it leaves out two shapes that main gets wrong for other reasons: a GC in an exception filter (137662, 139877) and a nested try in a
later catch of the same try (139854)."""
import random,sys,os
seed,N,out=int(sys.argv[1]),int(sys.argv[2]),sys.argv[3]; WIDE=len(sys.argv)>4; FA='H.Code(e)' if WIDE else 'a'; R=random.Random(seed)
T={'string':'H.Mix(s, a + "," + b)','int':'a ^ b','long':'((long)a << 33) ^ b','double':'a * 0.5 + b','byte':'(byte)a','bool':'(a & 1) == 0','object':'(a & 1) == 0 ? (object)s : a','int[]':'new[] { a, b, s.Length }',
   'Big':'new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") }','Bytes':'new Bytes { X = (byte)a, Y = (byte)b, Z = 7 }','(string, int)':'(H.Mix(s, "t"), a)','Pair<string>':'new Pair<string> { A = H.Mix(s, "p"), B = b }','Pair<object>':'new Pair<object> { A = (object)a, B = b }','decimal':'a * 1.5m','Guid':'new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10)'}
class M: pass
ms=[]
for i in range(N):
    m=M(); m.i=i; m.layer=0 if i<N*3//10 else 1 if i<N*6//10 else 2 if i<N*8//10 else 3; m.t=R.choice(list(T)); m.task=R.choice(('Task','Task','ValueTask')); m.gen=R.random()<.15; m.n=0; m.calls=0; ms.append(m)
def expr(): return R.choice(('a','b','a ^ b','a * 31 + 7','b + 3','(a & 255) + v','s.Length + a','c.X + b'))
THROW=['H.Throw(a);','throw new E1(b);','throw new E2(a + 1);','a += c.Null[1];','a /= a - a;','a += c.Arr[(b & 7) + 3];','s = (string)(object)c;','a += int.Parse("x");','H.ThrowThrough(a);','H.ThrowDeep(b, 3);','c.O = null; s = c.O.ToString();']
# nodes: ('raw',text) ('yield',kind) ('move',) ('call',j,arg,form) ('if',cond,[..]) ('for',var,n,[..]) ('try',[..],[(head,[..])],[..]|None) ('ret',) ('rethrow',)
def call(m):
    c=[x for x in ms if x.layer<m.layer]; m.calls+=1; return ('call',R.choice(c),expr(),R.choice((0,0,0,1,2,2)))
def stmt(m,d,loop,fin,cat):
    x=R.random()
    if x<.20: return ('raw',R.choice(('a = a * 31 + %d;','b ^= a + %d;','s = H.Mix(s, a + "%d");','c.X += a + %d;','a = H.CatchInside(a + %d);','c.O = s + "%d"; s = c.O + "o";','a += c.Arr.Length * %d;'))%R.randrange(100))
    if x<.36: return ('yield',R.choice((0,0,1,2)))
    if x<.50: return ('move',)
    if x<.60 and m.layer and m.calls<2 and not loop: return call(m)
    if x<.66: return ('if',f'(a & {R.choice((1,3,7))}) == {R.randrange(2)}',[('raw',R.choice(THROW))])
    if x<.70 and not fin: return ('if',f'(b & 7) == {R.randrange(8)}',[('ret',)])
    if x<.73 and cat and not fin: return ('if',f'(b & 3) == {R.randrange(4)}',[('rethrow',)])
    if d>=3: return ('move',)
    if x<.80 and not loop: m.n+=1; return ('for',f'i{m.n}',R.randrange(2,4),block(m,d+1,True,fin,False))
    return tryy(m,d,loop,fin,cat)
def block(m,d,loop,fin,cat): return [stmt(m,d,loop,fin,cat) for _ in range(R.randrange(1,4))]
def tryy(m,d,loop,fin,cat):
    body=block(m,d+1,loop,fin,False)
    if R.random()<.8: body.append(('raw',R.choice(THROW)) if R.random()<.7 else ('if',f'(a & 3) != {R.randrange(4)}',[('raw',R.choice(THROW))]))
    cs=[]; k=R.random()
    if k<.85:
        if R.random()<.5: cs.append(('E1'+R.choice(('',f' when (H.Filter(e.V, {R.randrange(2,7 if WIDE else 4)}))')),block(m,d+1,loop,fin,True)))
        if not cs or R.random()<.7: cs.append(('Exception'+R.choice(('','',f' when (H.Filter({FA}, {R.randrange(2,7 if WIDE else 4)}))')),block(m,3 if cs and not WIDE else d+1,loop,fin,True)))
    f=block(m,d+1,loop,True,False) if not cs or R.random()<.3 else None
    return ('try',body,cs,f)
def emit(m,b,A,ind):
    o=[]; p='    '*ind; st=lambda x: f' H.{x}(ref st);' if A else ''
    for n in b:
        k=n[0]
        if k=='raw': o.append(p+n[1])
        elif k=='yield':
            if A: o.append(p+('await Task.Yield();','await H.Inline();','await Task.Run(() => H.Move()).ConfigureAwait(false);')[n[1]]+' st = 1;')
        elif k=='move': o.append(p+'H.Move();'+st('Moved'))
        elif k=='ret': o.append(p+('H.Hit(st); ' if A else '')+f"return {'x' if m.gen else T[m.t]};")
        elif k=='rethrow': o.append(p+'throw;')
        elif k=='if': o+=[p+f'if ({n[1]})',p+'{']+emit(m,n[2],A,ind+1)+[p+'}']
        elif k=='for': o+=[p+f'for (int {n[1]} = 0; {n[1]} < {n[2]}; {n[1]}++)',p+'{']+emit(m,n[3],A,ind+1)+[p+'}']
        elif k=='call':
            j,arg,form=n[1:]; far=(m.layer&1) and not (j.layer&1); new=form==2; cx='c2' if new else 'c'
            f=f'Slot.T[{j.i}].Go' if far else f"{'PQ'[j.layer&1]}.A{j.i}"
            g=(f"{f}S" if far else f"{'PQ'[j.layer&1]}.S{j.i}")
            a2='' if far or not j.gen else ', '+{'string':'s','int':'a','(string, int)':'(s, a)','object':'(object)s'}[j.t]
            inv=f'{f if A else g}({cx}, {arg}{a2})'; vt=j.task=='ValueTask' and not far
            if new and A: o+=[p+'{',p+f"    var c2 = new Ctx {{ X = c.X }}; var t = {inv}{'.AsTask()' if vt else ''}; H.Move();{st('Moved')}",p+'    s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;',p+'}']
            elif new: o+=[p+'{',p+f'    var c2 = new Ctx {{ X = c.X }}; s = H.Mix(s, H.Show({inv})); c.X ^= c2.X;',p+'}']
            elif A: o.append(p+f"s = H.Mix(s, H.Show(await {inv}{'.ConfigureAwait(false)' if form==1 else ''})); st = 1;")
            else: o.append(p+f's = H.Mix(s, H.Show({inv}));')
        elif k=='try':
            o+=[p+'try',p+'{']+emit(m,n[1],A,ind+1)+[p+'}']
            for h,cb in n[2]:
                ty,_,w=h.partition(' '); w=w.replace('(e.V',f'(e{ind}.V').replace('Code(e)',f'Code(e{ind})'); o+=[p+f'catch ({ty} e{ind}){" "+w if w else ""}',p+'{',p+'    '+(st('Caught').strip()+' ' if A else '')+f"a += {f'e{ind}.V' if ty=='E1' else f'H.Code(e{ind})'};"]+emit(m,cb,A,ind+1)+[p+f'    a ^= H.Code(e{ind});',p+'}']
            if n[3] is not None: o+=[p+'finally',p+'{']+emit(m,n[3],A,ind+1)+[p+'}']
    return o
GEN=('string','int','(string, int)','object')
src={'P':[], 'Q':[]}
for m in ms:
    if m.gen: m.t=R.choice(GEN)
    b=([('yield',R.choice((0,0,1,2)))] if R.random()<.85 else [])+[stmt(m,0,False,False,False) for _ in range(R.randrange(2,5))]+[tryy(m,0,False,False,False)]
    if R.random()<.7: b.append(('move',))
    if m.layer and not m.calls: b.insert(R.randrange(len(b)),call(m))
    b.append(('ret',)); L=src['PQ'[m.layer&1]]; ty='T' if m.gen else m.t; g='<T>' if m.gen else ''; x=', T x' if m.gen else ''
    for A in (True,False):
        L+=['    [MethodImpl(MethodImplOptions.NoInlining)]',f"    public static {'async '+m.task+'<'+ty+'>' if A else ty} {'AS'[not A]}{m.i}{g}(Ctx c, int v{x})",'    {',f"        int a = v, b = c.X; string s = \"m{m.i}\";{' int st = 0;' if A else ''}"]+emit(m,b,A,2)+['    }']
def direct(m,A):
    x='' if not m.gen else ', '+{'string':'"g" + v','int':'v','(string, int)':'("g" + v, v)','object':'(object)("g" + v)'}[m.t]; return f"{'PQ'[m.layer&1]}.{'A' if A else 'S'}{m.i}(c, v{x})"
head='using System; using System.Collections.Generic; using System.Runtime.CompilerServices; using System.Threading; using System.Threading.Tasks;\n'
slots=''.join(f"class Slot{m.i} : Slot {{ public override async Task<string> Go(Ctx c, int v) => H.Show(await {direct(m,True)}); public override string GoS(Ctx c, int v) => H.Show({direct(m,False)}); }}\n" for m in ms)
main=f'''    static int s_checks, s_wrong;
    [MethodImpl(MethodImplOptions.NoInlining)] static void PStart() {{ }}
    static string Twin(Slot m, Ctx c, int v) {{ try {{ return m.GoS(c, v) + "|" + c.X; }} catch (Exception e) {{ return "!" + H.Code(e) + "|" + c.X; }} }}
    static async Task<string> Async(Slot m, Ctx c, int v) {{ try {{ return await m.Go(c, v) + "|" + c.X; }} catch (Exception e) {{ return "!" + H.Code(e) + "|" + c.X; }} }}
    static async Task Work(int start, int rounds)
    {{
        for (int r = 0; r < rounds; r++) for (int i = 0; i < Slot.T.Length; i++)
        {{
            int v = start + r * 7 + i; string want = Twin(Slot.T[i], new Ctx {{ X = v }}, v), got = await Async(Slot.T[i], new Ctx {{ X = v }}, v);
            Interlocked.Increment(ref s_checks); if (want != got) {{ Interlocked.Increment(ref s_wrong); Console.WriteLine($"WRONG A{{i}}({{v}}): {{got}} instead of {{want}}"); }}
        }}
    }}
    static int Main(string[] args)
    {{
        PStart(); Q.QStart(); H.Filter(1, 2); int rounds = int.Parse(args[0]), threads = int.Parse(args[1]); Slot.T = new Slot[] {{ {', '.join(f'new Slot{m.i}()' for m in ms)} }};
        Task.Run(() => Work(0, 1)).Wait();  // one after the other first, so that every method is prepared
        var t = new Task[threads]; for (int i = 0; i < threads; i++) {{ int n = i; t[i] = Task.Run(() => Work(n * 1000, rounds)); }}
        Task.WaitAll(t); Console.WriteLine($"{{s_checks}} checks, {{s_wrong}} wrong, {{H.Hits}} hits, {{H.Catches}} catches, {{H.Moves}} moves");
        return s_wrong == 0 && s_checks == (rounds * threads + 1) * {N} && H.Hits > 0 ? 100 : 101;
    }}
'''
os.makedirs(out,exist_ok=True)
open(f'{out}/P.cs','w').write(head+slots+'public static class P\n{\n'+main+'\n'.join(src['P'])+'\n}\n')
open(f'{out}/Q.cs','w').write(head+'public static class Q\n{\n    [MethodImpl(MethodImplOptions.NoInlining)] public static void QStart() { }\n'+'\n'.join(src['Q'])+'\n}\n')
