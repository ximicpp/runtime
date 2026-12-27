# table.py OUT: minimum over the rounds, geometric mean of the ratios to L20 (loop, no combined instructions, clang 20 = the default on x64)
import glob,math,sys,collections,re
F='L20 L23 func23 V23 V23o'.split(); O=sys.argv[1]
print(next((l.strip() for l in open(O+'/lscpu.txt') if l.startswith('Model name')),''))
for k,t in (('b','17 benchmarks'),('w','25 programs')):
    D=collections.defaultdict(lambda: collections.defaultdict(list)); C=collections.defaultdict(set)
    for p in glob.glob(f'{O}/*-{k}-*.txt'):
        f=re.match(r'(\w+)-',p.split('/')[-1])[1]
        for l in open(p):
            x=l.rstrip('\n').split('\t')
            if len(x)==4: D[f][x[0]].append(float(x[2])); C[x[0]].add(x[3])
    if not D: continue
    n=[x for x in D['L20'] if all(x in D[f] for f in F)]
    print(t,len(n),'programs, rounds',{f:len(D[f][n[0]]) for f in F} if n else '','different checksums:',[x for x in C if len(C[x])>1])
    for f in F: print('  %-7s %.3f'%(f,math.exp(sum(math.log(min(D[f][x])/min(D['L20'][x])) for x in n)/len(n))),' '.join('%s %.2f'%(x,min(D[f][x])/min(D['L20'][x])) for x in n) if k=='b' else '')
