"""gencyc.py SEED N: like gendel.py, but only signatures whose shuffle has a cycle (from sim.py); one third with two cycles if found."""
import os, random, sys, sim
seed, N = int(sys.argv[1]), int(sys.argv[2]); REF = "long" if "NOREF" in os.environ else "string"; r = random.Random(seed); del sim.KINDS['M1']
def find():
    one, two = [], []
    K = list(sim.KINDS)
    while len(one) < N or (len(two) < N // 3 and find.tries < 3000000):
        find.tries += 1
        a = r.choices(K, [r.random() ** 2 for _ in K], k=r.randint(3, 20)); c = sim.cycles(a)
        if len(c) > 1: two.append(a)
        elif c and len(one) < N * 4: one.append(a)
    r.shuffle(one); fs = [a for a in one if any(sim.kind(n) == 'F' for n in sim.cycles(a)[0])]
    t = two[:N // 3]; f = fs[:N // 3]; return t + f + one[:N - len(t) - len(f)], len(t), len(f)
find.tries = 0
I = lambda: r.choice(["long", "int", REF]); F = lambda: r.choice(["double", "float"])
sigs, nt, nf = find(); print("// %d signatures: %d with two cycles, %d with a floating point cycle" % (len(sigs), nt, nf))
sys.argv = ['gendel.py', str(seed), str(len(sigs))]; src = open('gendel.py').read()
it = iter(sigs)
def conv(k):
    f = {'II': lambda: (I(), r.choice(["long", REF])), 'IF': lambda: (r.choice(["long", REF]), F()), 'FI': lambda: ("double", I()), 'FF': lambda: ("double", F()), 'M3': lambda: ("long", REF, "double")}
    if k == 'long': return I()
    if k == 'double': return F()
    t = f[k](); n = "S_" + "_".join(t); g['structs'][n] = t; return n
g = {}
src = src.replace("def sig():\n", "def sig(): return [conv(k) for k in next(it)]\ndef sig_unused():\n")
g.update(conv=conv, it=it); exec(compile(src, 'gendel.py', 'exec'), g)
