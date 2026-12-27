import random,sys
seed=int(sys.argv[1]); R=random.Random(seed); N=int(sys.argv[2])
prim={'int':lambda v:f'{v}','long':lambda v:f'{v}L','byte':lambda v:f'(byte){v&255}','sbyte':lambda v:f'(sbyte){v%100}','short':lambda v:f'(short){v}','double':lambda v:f'{v}.5','float':lambda v:f'{v}.25f','object':lambda v:f'(object)"o{v}"','string':lambda v:f'"s{v}"','Int128':lambda v:f'((Int128){v}<<65)+{v}','char':lambda v:f"(char){v%60000}",'bool':lambda v:'true' if v&1 else 'false','nint':lambda v:f'(nint){v}'}
o=['using System; using System.Runtime.CompilerServices; using System.Runtime.Intrinsics; using System.Threading.Tasks;']
S=[]
for i in range(40):
    fs=[R.choice([*prim]) for _ in range(R.choice([1,1,2,2,2,3,3,4,5]))]
    if R.random()<.3: fs=[R.choice(['float','double'])]*len(fs)
    S.append((f'St{i}',fs)); o.append(f'struct St{i} {{ '+' '.join(f'public {t} F{k};' for k,t in enumerate(fs))+f' public override string ToString() => $"('+','.join(f'{{F{k}}}' for k in range(len(fs)))+')"; }')
def ty():
    r=R.random()
    if r<.62: return R.choice([*prim])
    if r<.95: return R.choice(S)[0]
    return R.choice(['Vector128<int>','Vector128<double>','Vector64<int>'])
def val(t):
    v=R.randrange(1,30000)
    if t in prim: return prim[t](v)
    if t.startswith('St'):
        fs=S[int(t[2:])][1]; return f'new {t} {{ '+', '.join(f'F{k} = {prim[f](R.randrange(1,30000))}' for k,f in enumerate(fs))+' }'
    return t.split('<')[0]+'.Create('+('1.5*' if 'double' in t else '')+str(v)+')'
o.append('class I { public string N = "I"; }')
B=[]
for i in range(N):
    ps=[ty() for _ in range(R.choice([0,1,1,2,2,3,3,4,4,5,5,6,7,8,9,11]))]; r=R.choice(['string','void','int','double']+[ty() for _ in range(3)]); 
    o.append(f'delegate {r} D{i}({", ".join(f"{t} a{k}" for k,t in enumerate(ps))});')
    body='P.Add($"'+f'{i}:'+'|'.join(f'{{a{k}}}' for k in range(len(ps)))+'");'+('' if r=='void' else f' return {val(r)};')
    B.append(f'[MethodImpl(MethodImplOptions.NoInlining)] static {r} F{i}({", ".join(f"{t} a{k}" for k,t in enumerate(ps))}) {{ {body} }}')
    a=', '.join(val(t) for t in ps); c=f'd({a})'
    B.append(f'[MethodImpl(MethodImplOptions.NoInlining)] static void C{i}() {{ D{i} d = F{i}; '+(f'{c}; ' if r=='void' else f'P.Add("=" + {c}); ')+f'd += F{i}; '+(f'{c};' if r=='void' else f'P.Add("=" + {c});')+' }')
o.append('static class P { static ulong h = 14695981039346656037; public static void Add(string s) { foreach (char c in s) h = (h ^ c) * 1099511628211; }')
o+=B
o.append('static int Main(string[] a) { System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture; bool v = a.Length > 0;')
for i in range(N): o.append(f'C{i}(); if (v) Console.WriteLine("{i} " + h);')
o.append('Console.WriteLine(h); return 0; } }'); print('\n'.join(o))
