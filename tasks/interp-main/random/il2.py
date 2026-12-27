"""il2.py seed [methods]: like il1.py, plus int32 values where a native int is stored, passed or returned, and handlers that end with a call that throws. random valid IL that C# compilers don't emit: explicit tail calls, calli, values on the stack across branches, filters with
code, fault blocks, calls at the end of try regions, unordered compares, overflow conversions, int32 with native int, prefixes, localloc, constrained calls"""
import random,sys
sd=int(sys.argv[1]); R=random.Random(sd); FR=sd%4!=0; NM=int(sys.argv[2]) if len(sys.argv)>2 else 50
T={'i4':'int32','i8':'int64','r4':'float32','r8':'float64','ni':'native int','st':'string','S':'valuetype [Hlp]S','P':'valuetype [Hlp]P','D':'valuetype [Hlp]D'}
ST={'i4':'I','i8':'L','r4':'Q','r8':'R','st':'Z','S':'SS','P':'PP','D':'DD'}; NUM=['i4','i8','r4','r8','ni']; out=[]
class M:
    def __init__(s,k):
        s.k=k; s.n=0; s.ret=R.choice(['i4','i8','r8','r4','S','st','ni','P','D','i8','i4']); s.args=[R.choice(list(T)) for _ in range(R.choice([0,1,2,3,4,5,6,7,9,12]))]; s.ref=R.random()<.25
        if s.ref: s.args.append('&i4')
        s.loc=[t for t in T for _ in range(2)]; s.cnt=0; s.b=[]; s.intry=0; s.hasloc=False
    def sig(s): return f"{T[s.ret]} T::M{s.k:03}({', '.join('int32&' if a=='&i4' else T[a] for a in s.args)})"
    def lab(s): s.n+=1; return f'L{s.n}'
    def e(s,*l): s.b.extend(l)
    def var(s,t,store=False,addr=False):
        c=[f'loc {i}' for i,x in enumerate(s.loc) if x==t]+[f'arg {i}' for i,x in enumerate(s.args) if x==t]; k,i=R.choice(c).split(); return ('st' if store else 'ld')+k+('a' if addr else '')+' '+i
    def const(s,t):
        if t=='i4': s.e('ldc.i4 '+str(R.choice([0,1,-1,2,7,31,255,-128,65535,2147483647,-2147483648,R.randrange(-10**6,10**6)])))
        elif t=='i8': s.e('ldc.i8 '+str(R.choice([0,1,-1,2**33,-2**63,2**63-1,4294967295,R.randrange(-10**12,10**12)])))
        elif t=='ni': s.const('i4'); s.e(R.choice(['conv.i','conv.u']))
        elif t in('r4','r8'): s.e(f'ldc.{t} '+R.choice(['0.0','-0.0','1.5','-2.25','1e10','(00 00 C0 7F)' if t=='r4' else '(00 00 00 00 00 00 F8 7F)','3.0','1e-5']))
        elif t=='st': s.e(R.choice(['ldstr "abc"','ldstr ""','ldnull','ldstr "q"']))
        else: s.e(s.var(t))
    def nx(s,d):  # a value for a native int location, often an int32 without a conversion
        s.x("i4" if R.random()<.55 else "ni",d)
    def vx(s,t,d): return s.nx(d) if t=="ni" else s.x(t,d)
    def x(s,t,d):
        if d<=0 or R.random()<.12: return s.const(t) if R.random()<.35 else s.e(s.var(t) if t=='ni' or R.random()<.75 else f'ldsfld {T[t]} [Hlp]H::{ST[t]}')
        o=R.random()
        if o<.07: return s.tern(t,d-1)
        if o<.13 and s.k: return s.call(t,d-1)
        if o<.16: s.x(t,d-1); s.e('dup'); s.e(s.var(t,True)); return
        if o<.19: s.x(t,d-1); s.x(R.choice(list(T)),d-2); s.e('pop'); return
        if o<.23: s.e(s.var(t,addr=True)); s.e(*R.choice([[],['volatile.'],['unaligned. 1']])); s.e(f'ldobj {T[t]}' if t!='st' else 'ldind.ref'); return
        if t in('S','P','D'):
            if o<.4 and t=='S': s.e('ldsfld class [Hlp]C0 [Hlp]H::'+R.choice(['C']*60+['Cn'])); s.x('S',d-1); s.x('i4',d-1); s.e('callvirt instance valuetype [Hlp]S [Hlp]C0::G(valuetype [Hlp]S, int32)'); return
            if o<.55 and t!='D': s.e('ldsfld class [Hlp]C0 [Hlp]H::C',f'ldfld {T[t]} [Hlp]C0::{t}'); return
            if o<.7 and t=='S': s.e('ldsfld valuetype [Hlp]S[] [Hlp]H::AS'); s.idx(d-1,2); s.e('ldelem [Hlp]S'); return
            if o<.8: s.x(t,d-1); s.e(f'box [Hlp]{t}',f'unbox.any [Hlp]{t}'); return
            return s.e(s.var(t))
        if t=='st':
            if o<.6: s.x('i4',d-1); s.e('call string [Hlp]H::Str(int32)'); return
            if o<.7: s.e(s.var('S',addr=True)); s.e('constrained. [Hlp]S','callvirt instance string [System.Runtime]System.Object::ToString()'); return
            if o<.8: s.e('ldsfld object[] [Hlp]H::Ao'); s.idx(d-1,3); s.e('ldelem.ref',R.choice(['isinst']*9+['castclass'])+' [System.Runtime]System.String'); return
            return s.const(t)
        if t in('r4','r8'):
            if o<.55:
                a,b=(t,t) if R.random()<.7 else (('r4','r8') if R.random()<.5 else ('r8','r4')); s.x(a,d-1); s.x(b,d-1); s.e(R.choice(['add','sub','mul','div','rem' if R.random()<.3 else 'add']))
                if a!=b: s.e('conv.'+t)
                return
            if o<.62: s.x(t,d-1); s.e('neg'); return
            if o<.67 and t=='r8': s.e('ldsfld float64[] [Hlp]H::Ar'); s.idx(d-1,3); s.e('ldelem.r8'); return
            if o<.675: s.x(t,d-1); s.e('ckfinite'); return
            a=R.choice(NUM); s.x(a,d-1); s.e(*(['conv.r.un'] if a in('i4','i8','ni') and R.random()<.3 else []),'conv.'+t); return
        # integers
        if o<.45:
            ov=R.random()<.03; op=R.choice(['add','sub','mul','and','or','xor']) if not ov else R.choice(['add','sub','mul'])+R.choice(['.ovf','.ovf.un']); a=b=t
            if t=='ni' and R.random()<.5: a,b=('i4','ni') if R.random()<.5 else ('ni','i4')
            s.x(a,d-1); s.x(b,d-1); s.e(op); return
        if o<.52: s.x(t,d-1); s.x(t,d-1); (s.e(*{'i4':['ldc.i4 6','or'],'i8':['ldc.i8 6','or'],'ni':['ldc.i4 6','or']}[t]) if R.random()<.93 else 0); s.e(R.choice(['div','rem','div.un','rem.un'])); return
        if o<.6: s.x(t,d-1); s.x('i4',d-1); s.e('ldc.i4 '+('31' if t=='i4' else '63'),'and',R.choice(['shl','shr','shr.un'])); return
        if o<.65: s.x(t,d-1); s.e(R.choice(['neg','not'])); return
        if t=='i4':
            if o<.78: return s.cmp(d-1)
            if o<.81: s.x('st',d-1); s.e('call int32 [Hlp]H::Len(string)'); return
            if o<.86: a,y,n=R.choice([('Ai','int32[]',4),('Ab','uint8[]',5),('As','int16[]',2)]); s.e(f'ldsfld {y} [Hlp]H::{a}'); s.idx(d-1,n); s.e({'Ai':R.choice(['ldelem.i4','ldelem.u4']),'Ab':R.choice(['ldelem.u1','ldelem.i1']),'As':R.choice(['ldelem.i2','ldelem.u2'])}[a]); return
            if o<.88: s.e(s.var('S',addr=True)); s.e('constrained. [Hlp]S','callvirt instance int32 [System.Runtime]System.Object::GetHashCode()'); return
            if o<.9: s.e(s.var('P',addr=True)); s.e(R.choice(['ldfld int16 [Hlp]P::X','ldfld uint8 [Hlp]P::Y','ldfld int8 [Hlp]P::Z'])); return
            if o<.92: s.e('ldsfld class [Hlp]C0 [Hlp]H::C'); s.x('i4',d-1); s.e(R.choice(['callvirt instance int32 [Hlp]C0::F(int32)','callvirt instance int32 [Hlp]II::F(int32)'])); return
            if o<.93: s.e('ldsfld class [Hlp]C0 [Hlp]H::C','dup','ldvirtftn instance int32 [Hlp]C0::F(int32)','stloc fp','stloc c0','ldloc c0'); s.x('i4',0); s.e('ldloc fp','calli instance int32(int32)'); return
        if t=='i8' and o<.75: s.e('ldsfld class [System.Runtime]System.Func`3<int32,int64,int64> [Hlp]H::'+R.choice(['Fn']*60+['FnN'])); s.x('i4',d-1); s.x('i8',d-1); s.e('callvirt instance !2 class [System.Runtime]System.Func`3<int32,int64,int64>::Invoke(!0, !1)'); return
        if t=='i8' and o<.8: s.e('ldsfld int64[] [Hlp]H::Al'); s.idx(d-1,3); s.e('ldelem.i8'); return
        if t=='i8' and o<.84: s.e(s.var('S',addr=True)); s.e('ldfld int64 [Hlp]S::A'); return
        a=R.choice(NUM); s.x(a,d-1); c={'i4':['i1','u1','i2','u2','i4','u4'],'i8':['i8','u8'],'ni':['i','u']}[t]; k=R.choice(c)
        s.e('conv.ovf.'+k+R.choice(['','.un']) if R.random()<.04 else 'conv.'+k)
    def idx(s,d,n):
        if R.random()<.025: s.x('i4',d)
        else: s.x('i4',d); s.e('ldc.i4 '+str(n-1 if n!=3 else 1),'and') if n!=5 else s.e('ldc.i4 3','and')
    def pair(s,d): t=R.choice(NUM+['i4','i4']); s.x(t,d); s.x(t,d); return t
    def cmp(s,d):
        if R.random()<.1: s.x('st',d); s.e('ldnull',R.choice(['ceq','cgt.un'])); return
        s.pair(d); s.e(R.choice(['ceq','cgt','cgt.un','clt','clt.un']))
    def br(s,l,d):
        o=R.random()
        if o<.6: t=s.pair(d); s.e(R.choice(['beq','bne.un','bge','bge.un','bgt','bgt.un','ble','ble.un','blt','blt.un'])+' '+l)
        elif o<.75: s.x(R.choice(['i4','i8','ni','st']),d); s.e(R.choice(['brtrue','brfalse'])+' '+l)
        else: s.cmp(d); s.e(R.choice(['brtrue','brfalse'])+' '+l)
    def tern(s,t,d):
        a,b=s.lab(),s.lab(); s.br(a,d); s.x(t,d); s.e('br '+b,a+':'); s.x(t,d); s.e(b+':')
    def pargs(s,m,d):
        for a in m.args:
            if a=='&i4': s.e(s.var('i4',addr=True) if not s.tail or not s.ref else f'ldarg {len(s.args)-1}')
            else: s.vx(a,d)
    tail=False
    def call(s,t,d):
        c=[m for m in ms[max(0,s.k-12):s.k] if m.ret==t]
        if not c: return s.const(t)
        m=R.choice(c); s.pargs(m,min(d,1))
        if R.random()<.25: s.e(f'ldftn {m.sig()}',f"calli {T[m.ret]}({', '.join('int32&' if a=='&i4' else T[a] for a in m.args)})")
        else: s.e(f'call {m.sig()}')
    def thrower(s):
        o=R.random()
        if o<.4: s.x('i4',1); s.e('call void [Hlp]H::T(int32)')
        elif o<.7: s.x('i8',1); s.e('call void [Hlp]H::T2(int64)')
        elif o<.78: s.e('call void [Bad]Bad::Inv()')
        elif o<.84: s.e('ldsfld class [Hlp]C0 [Hlp]H::Cn','callvirt instance int32 [System.Runtime]System.Object::GetHashCode()','pop')
        elif o<.9: s.e('ldsfld class [System.Runtime]System.Func`3<int32,int64,int64> [Hlp]H::FnN'); s.x('i4',0); s.x('i8',0); s.e('callvirt instance !2 class [System.Runtime]System.Func`3<int32,int64,int64>::Invoke(!0, !1)','pop')
        else: s.x('i4',1); s.x('i4',1); s.e('div','pop')
    def mark(s): s.cnt+=1; s.e(f'ldc.i4 {s.cnt}','call void [Hlp]H::Mark(int32)')
    def block(s,d,n=None,tight=False):
        for _ in range(n or R.randrange(1,4)): s.stmt(d)
        if tight and R.random()<.6: s.thrower()
    def stmt(s,d):
        o=R.random()
        if d<=0 or o<.38: t=R.choice(list(T)+["ni","ni"]); s.vx(t,3); s.e(s.var(t,True)); return
        if o<.41 and R.random()<.6: return s.nst()
        if o<.43: t=R.choice(list(ST)); s.x(t,2); s.e(f'stsfld {T[t]} [Hlp]H::{ST[t]}'); return
        if o<.47: t=R.choice(['S','P','D','i8','r8']); s.e(s.var(t,addr=True)); s.x(t,2); s.e(*R.choice([[],['volatile.'],['unaligned. 2']]),f'stobj {T[t]}'); return
        if o<.49: t=R.choice(['S','P','D']); s.e(s.var(t,addr=True)); (s.e(f'initobj [Hlp]{t}') if R.random()<.5 else s.e(s.var(t,addr=True),f'cpobj [Hlp]{t}')); return
        if o<.51: s.e(s.var('S',addr=True)); s.x('i4',2); s.e('call instance void [Hlp]S::Add(int32)'); return
        if o<.53: s.e(s.var('i4',addr=True)+'',s.var('i8',addr=True),'call void [Hlp]H::Ref(int32&, int64&)'); return
        if o<.56: a,y,n,e,t=R.choice([('Ai','int32[]',4,'i4','i4'),('Ab','uint8[]',5,'i1','i4'),('As','int16[]',2,'i2','i4'),('Al','int64[]',3,'i8','i8'),('Ar','float64[]',3,'r8','r8')]); s.e(f'ldsfld {y} [Hlp]H::{a}'); s.idx(1,n); s.x(t,2); s.e('stelem.'+e); return
        if o<.6:
            if s.intry or R.random()<.12: s.thrower()
            s.mark(); return
        if o<.7:
            a,b=s.lab(),s.lab(); s.br(a,2); s.block(d-1); s.e('br '+b,a+':'); s.block(d-1); s.e(b+':'); return
        if o<.75:
            s.lp+=1; i=s.lp; a,b=s.lab(),s.lab(); s.e('ldc.i4 0',f'stloc n{i}',a+':'); s.block(d-1); s.e(f'ldloc n{i}','ldc.i4 1','add','dup',f'stloc n{i}',f'ldc.i4 {R.randrange(2,6)}','blt '+a,b+':'); return
        if o<.79:
            l=[s.lab() for _ in range(R.randrange(2,5))]; z=s.lab(); s.x('i4',2); s.e('ldc.i4 7','and',f"switch ({', '.join(l)})"); s.block(d-1,1); s.e('br '+z)
            for q in l: s.e(q+':'); s.block(d-1,1); s.e('br '+z)
            s.e(z+':'); return
        s.tryb(d)
    def nst(s):
        q=R.randrange(6)
        if q==0: s.nx(2); s.e("stsfld native int T::N")
        elif q==1: s.e(s.var("ni",addr=True)); s.nx(2); s.e(*R.choice([[],["volatile."],["unaligned. 4"]]),"stind.i")
        elif q==2: s.e("ldsfld native int[] T::NA"); s.idx(1,4); s.nx(2); s.e(R.choice(["stelem.i","stelem [System.Runtime]System.IntPtr"]))
        elif q==3: s.e("ldsflda valuetype T/NP T::NS"); s.nx(2); s.e("stfld native int T/NP::"+R.choice("AB"))
        elif q==4: s.e(s.var("ni",addr=True)); s.x("ni",1); s.e("call native int [System.Threading]System.Threading.Interlocked::Exchange(native int&, native int)",s.var("ni",True))
        else: s.e(s.var("ni",addr=True)); s.x("ni",1); s.x("ni",1); s.e("call native int [System.Threading]System.Threading.Interlocked::CompareExchange(native int&, native int, native int)",s.var("ni",True))
        if R.random()<.5: s.e(*R.choice([["ldsfld native int T::N"],["ldsflda valuetype T/NP T::NS","ldfld native int T/NP::A"],["ldsflda valuetype T/NP T::NS","ldfld native int T/NP::B"],["ldsfld native int[] T::NA","ldc.i4.1","ldelem.i"]]),"conv.i8",s.var("i8",True))
    lp=0
    def he(s):
        if R.random()<.12: s.e("ldc.i4 "+str(R.randrange(1,9)),"call void "+R.choice(["[Hlp]H::T(int32)","T::Th(int32)","T::Th(int32)"]))
    def tryb(s,d):
        z=s.lab(); k=R.choice(['catch','catch','catch' if FR else 'filter','finally','fault','catch2','ff']); s.intry+=1
        if R.random()<(.3 if s.intry>1 else .06): s.thrower()
        if k in('catch','catch2','filter'):
            s.e('.try','{'); s.block(d-1,tight=True); s.e('leave '+z,'}')
            if k=='filter':
                s.e('filter','{'); 
                if R.random()<.5: s.e('call void [Hlp]H::E(object)')
                else: s.e('pop')
                if R.random()<.3: s.thrower()
                s.cmp(1); s.e('endfilter','}','{','call void [Hlp]H::E(object)'); s.mark(); s.block(d-1,1); s.e('leave '+z,'}')
            else:
                if k=='catch2': s.e('catch [System.Runtime]System.InvalidOperationException','{','pop'); s.mark(); s.block(d-1,1,True); s.e('leave '+z,'}')
                s.e('catch '+R.choice(['[System.Runtime]System.Exception','[System.Runtime]System.ArithmeticException','[System.Runtime]System.SystemException']),'{','call void [Hlp]H::E(object)'); s.mark(); s.block(0 if k=="catch2" else d-1,1); s.he()
                if R.random()<.15: s.e('rethrow')
                else: s.e('leave '+z)
                s.e('}')
        elif k=='ff': s.e('.try','{','.try','{'); s.block(d-1,1,True); s.e('leave '+z,'}','finally','{'); s.mark(); s.block(d-1,1); s.he(); s.e("endfinally","}","}","finally","{"); s.mark(); s.he(); s.e('endfinally','}')
        else: s.e('.try','{'); s.block(d-1,tight=True); s.e('leave '+z,'}',k,'{'); s.mark(); s.block(d-1,1); s.he(); s.e("endfinally","}")
        s.e(z+':'); s.intry-=1
        if R.random()<.5: s.mark()
    def body(s):
        l=s.lab(); s.e('call void [Hlp]H::Enter()','ldsfld int32 [Hlp]H::Depth','ldc.i4.1','bne.un '+l,'call void T::Rst()',l+':')
        for i,t in enumerate(s.loc):
            if R.random()<.7: s.x(t,0) if t in('S','P','D') else s.const(t); s.e(f'stloc {i}')
        if not FR and R.random()<.12: n=R.choice([8,24,100]); s.e(f'ldc.i4 {n}','conv.u','localloc','stloc buf','ldloc buf','ldc.i4 171',f'ldc.i4 {n}','initblk','ldloc buf','ldc.i4 4','add',s.var('i4'),'unaligned. 1','stind.i4','ldloc buf','ldc.i4 3','add','unaligned. 1','ldind.i4',s.var('i4',True))
        s.block(3,R.randrange(2,6))
        if s.ref: s.e(f'ldarg {len(s.args)-1}'); s.x('i4',2); s.e('stind.i4')
        c=[m for m in ms[max(0,s.k-25):s.k] if m.ret==s.ret and (not m.ref or s.ref)]; o=R.random()
        if c and o<.5:
            m=R.choice(c); s.tail=True; s.pargs(m,1); s.tail=False; q=R.random()
            if q<.7: s.e(*([] if FR else ['tail.']),f'call {m.sig()}','ret')
            else: s.e(f'ldftn {m.sig()}',*([] if FR else ['tail.']),f"calli {T[m.ret]}({', '.join('int32&' if a=='&i4' else T[a] for a in m.args)})",'ret')
        elif o<.6 and s.ret=='S': s.e('ldsfld class [Hlp]C0 [Hlp]H::C'); s.x('S',1); s.x('i4',1); s.e(*([] if FR else ['tail.']),'callvirt instance valuetype [Hlp]S [Hlp]C0::G(valuetype [Hlp]S, int32)','ret')
        elif o<.6 and s.ret=='i8': s.e('ldsfld class [System.Runtime]System.Func`3<int32,int64,int64> [Hlp]H::Fn'); s.x('i4',1); s.x('i8',1); s.e(*([] if FR else ['tail.']),'callvirt instance !2 class [System.Runtime]System.Func`3<int32,int64,int64>::Invoke(!0, !1)','ret')
        else: s.vx(s.ret,2); s.e("ret")
        L=', '.join(f'{T[t]} v{i}' for i,t in enumerate(s.loc))+''.join(f', int32 n{i}' for i in range(1,s.lp+1))+', native int buf, native int fp, class [Hlp]C0 c0'
        p=', '.join('int32&' if a=='&i4' else T[a] for a in s.args)
        return f".method public static {T[s.ret]} M{s.k:03}({p}) cil managed {R.choice(['','noinlining','','aggressiveinlining'])} {{ .maxstack 60\n.locals init ({L})\n"+'\n'.join(s.b)+'\n}\n'
ms=[]; bodies=[]
for k in range(NM): m=M(k); bodies.append(m.body()); ms.append(m)
print('''.assembly extern System.Runtime { .publickeytoken = (B0 3F 5F 7F 11 D5 0A 3A ) .ver 4:0:0:0 }
.assembly extern System.Threading { .publickeytoken = (B0 3F 5F 7F 11 D5 0A 3A ) .ver 4:0:0:0 }
.assembly extern Hlp {} .assembly extern Bad {} .assembly F {}
.class public auto ansi T extends [System.Runtime]System.Object {
.class nested public sequential ansi sealed NP extends [System.Runtime]System.ValueType { .field public native int A .field public native int B }
.field public static native int N .field public static native int[] NA .field public static valuetype T/NP NS
.method public static void Rst() cil managed noinlining { ldc.i4 4 newarr [System.Runtime]System.IntPtr stsfld native int[] T::NA ldc.i4.0 conv.i stsfld native int T::N ldsflda valuetype T/NP T::NS initobj T/NP ret }
.method public static void Th(int32 x) cil managed { ldstr "Th" newobj instance void [System.Runtime]System.InvalidOperationException::.ctor(string) throw }
'''+''.join(bodies)+'''.method public static void Main(string[] a) cil managed { .entrypoint
ldtoken T
call class [System.Runtime]System.Type [System.Runtime]System.Type::GetTypeFromHandle(valuetype [System.Runtime]System.RuntimeTypeHandle)
ldarg.0
call void [Hlp]H::Run(class [System.Runtime]System.Type, string[])
ret
} }''')
