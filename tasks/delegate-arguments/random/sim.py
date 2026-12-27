"""Simulates GenerateShuffleArrayPortable for System V x64 and looks for cycles that contain integer registers, floating point registers and stack slots."""
import random, sys, collections
# argument kinds: list of eightbytes ('I'/'F'), or ('M', slots) for a struct that always goes on the stack
KINDS = {'long': 'I', 'double': 'F', 'II': 'II', 'IF': 'IF', 'FI': 'FI', 'FF': 'FF', 'M3': 3, 'M1': 1}
def place(args, this):
    g = 1 if this else 0; f = 0; st = 0; out = []
    for a in args:
        k = KINDS[a]
        if isinstance(k, str):
            ng, nf = k.count('I'), k.count('F')
            if g + ng <= 6 and f + nf <= 8:
                loc = []
                for c in k:
                    if c == 'I': loc.append(g); g += 1
                    else: loc.append(6 + f); f += 1
                out += loc; continue
            n = len(k)
        else: n = k
        out += [14 + st + i for i in range(n)]; st += n
    return out
def cycles(args):
    s, d = place(args, True), place(args, False)
    prev = {b: a for a, b in zip(s, d) if a != b}; src = set(prev.values()); seen = set(); res = []
    for n in list(prev):          # chains
        if n not in src:
            while n in prev and n not in seen: seen.add(n); n = prev[n]
            seen.add(n)
    for n in sorted(prev):
        if n not in seen:
            c = []
            while n not in seen: seen.add(n); c.append(n); n = prev[n]
            res.append(c)
    return res
kind = lambda n: 'I' if n < 6 else 'F' if n < 14 else 'S'
if __name__ == '__main__':
    r = random.Random(int(sys.argv[1]) if len(sys.argv) > 1 else 1); cnt = collections.Counter(); ex = {}
    for _ in range(int(sys.argv[2]) if len(sys.argv) > 2 else 1000000):
        n = r.randint(2, 20); w = [r.random() ** 2 for _ in KINDS]; a = r.choices(list(KINDS), w, k=n)
        cs = cycles(a); cnt['%d cycles' % len(cs)] += 1
        for c in cs:
            k = ''.join(sorted(set(map(kind, c)))) + ' len>=%d' % (len(c) if len(c) < 3 else 3); h = kind(c[0]); cnt[k] += 1
            # value kept in the helper: start slot; it goes to the slot whose source is the start slot
            to = kind(c[-1]); cnt['helper %s -> %s' % (h, to)] += 1
            for key in (k[:3].strip(), 'helper %s -> %s' % (h, to)):
                if key not in ex or len(a) < len(ex[key]): ex[key] = a
    for k, v in sorted(cnt.items()): print(v, k)
    for k, v in ex.items(): print(k, ':', v)
