using System; using System.Runtime.CompilerServices;
class C{ public int i;public long l;public float f;public double d;public byte b;public C n;public object o;public S3 s;public int[] a; }
struct S3{ public long x; public string s; public int y; } struct S1{ public object o; } struct S2{ public object o; public int i; }
static class P{ static long h; static int[] ai=new int[8]; static double[] ad=new double[8]; static object[] ao=new object[8]; static string[] ast=new string[8]; static S3[] a3=new S3[4]; static byte[] ab=new byte[8]; static C[] ac=new C[8]; static long g; static int gi; static object go;
 [MethodImpl(MethodImplOptions.NoInlining)] static void H(long x){ h=h*1000003+x; }
 static void HO(object x){ H(x==null?1:x is string s?s.Length*7+s[0]:x is C q?q.i+3:x.GetHashCode()&0); }
 [MethodImpl(MethodImplOptions.NoInlining)] static bool Fl(Exception e,int v){ H(v); H(e.GetType().Name.Length); return (v&1)==0; }
 [MethodImpl(MethodImplOptions.NoInlining)] static int Th(int v){ if((v&3)==3) throw new ArgumentException("t"); return v+1; }
 [MethodImpl(MethodImplOptions.NoInlining)] static S3 M3(int v){ if((v&7)==5) throw new ArgumentException("m"); return new S3{x=v,s="m"+(v&3),y=v*3}; }
 [MethodImpl(MethodImplOptions.NoInlining)] static S1 M1(int v){ if((v&7)==6) throw new ArgumentException("m1"); return new S1{o="w"+(v&3)}; }
 [MethodImpl(MethodImplOptions.NoInlining)] static S2 M2(object v,S1 w,int k,S3 z){ return new S2{o=(k&1)==0?w.o:v,i=k+z.y}; }
 static T In<T>(T v)=>v;
 static void Init(int k){ for(int i=0;i<8;i++){ ai[i]=i*3-k; ad[i]=i*0.5-k; ao[i]=(i&1)==0?"a"+i:new C{i=i}; ast[i]="q"+i; ab[i]=(byte)(i*k); ac[i]=((i+k)%3)==0?null:new C{i=i-k,l=i,f=i,d=k,b=(byte)k,o="o"+i,a=(i&1)==0?null:ai,s=new S3{x=i,s="z"+i,y=k}}; } for(int i=0;i<8;i++) if(ac[i]!=null) ac[i].n=ac[(i+1)&7]; for(int i=0;i<4;i++) a3[i]=new S3{x=i,s="y"+i,y=i*k}; g=k; gi=k*5-7; go="go"; }
 [MethodImpl(MethodImplOptions.NoInlining)] static int F0(int k,C p,C q,ref int r0){ unchecked{ int i=0,j=k+1; long l=k; double x=0.5; object ox="i"; S3 s=default; S2 t=default;
  l=l-(k+0); p=p.n;
  try { p.o=(object)"lit"; for(int z2=0;z2<1;z2++) { ab[q.n.i]=(byte)(k+(i+12)); p=ox as C; } i=Th((k*j+(int)l)); } finally { H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); l^=5; }
  if(i<j) { i=r0; } j=ai[j];
  H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); return i+j; } }
 [MethodImpl(MethodImplOptions.NoInlining)] static int F1(int k,C p,C q,ref int r0){ unchecked{ int i=0,j=k+1; long l=k; double x=0.5; object ox="i"; S3 s=default; S2 t=default;
  t=default(S2); if(ox==go) { t=M2(p.o,M1(((int)l-gi)),j,q.s); } i=k;
  try { if(k>2) { q.s=p.s; } q.i*=j; j=(j%(j+(j+gi))); } finally { H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); ox=s.s; }
  ab[ai[k]]=(byte)(k+ab[k&7]); i=(ai[r0]%(j+k));
  H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); return i+j; } }
 [MethodImpl(MethodImplOptions.NoInlining)] static int F2(int k,C p,C q,ref int r0){ unchecked{ int i=0,j=k+1; long l=k; double x=0.5; object ox="i"; S3 s=default; S2 t=default;
  ox=M1((k+i)).o; l=l+(i*5+gi); H((ab[k&7]%(j+i)));
  try { i=checked(j*q.a[i]); j=(M3((int)l).y-ai[i]); } catch(DivideByZeroException) { H(2); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); if(l>i) { if(p==null) { H((12-(int)l)); } } i=ai[q.a[i]]; ao[p.i]=ao[(int)l];  } catch(OverflowException) { H(4);    } catch(Exception e20920014) when(Fl(e20920014,k+3)) { H(7); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);  }
  ai[ai[j]]=M3(gi).y; l=l*(int)q.f;
  H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); return i+j; } }
 [MethodImpl(MethodImplOptions.NoInlining)] static int F3(int k,C p,C q,ref int r0){ unchecked{ int i=1,j=k+1; long l=k; double x=0.5; object ox=null; S3 s=default; S2 t=default;
  l=((int)l/(k-ab[k&7])); x=p.d; gi=ai[i];
  try { j=((i*j+i)+k); for(int z2=0;z2<1;z2++) { i=ai[(int)q.f]; s=a3[(gi+ab[k&7])]; } } catch(DivideByZeroException e459040625) when(Fl(e459040625,k+2)) { H(2); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); i++; j--; l+=i; s=default(S3); }
  p.d=q.d+x; gi+=(i/(k-j));
  try { try { i=i; x=x+q.d; } catch(DivideByZeroException) { H(2);    } catch(Exception) { H(7); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); H((int)l); gi=Th((-1));  } } catch(IndexOutOfRangeException) { H(1); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); H(M3(gi).y);  } catch(ArgumentException e603526756) when(Fl(e603526756,k+3)) { H(5);   } catch(ArrayTypeMismatchException e178335684) when(Fl(e178335684,k+2)) { H(6);   }
  l=l+ai[12]; p.a[ai[(int)l]]-=r0; ox=M2(ox,M1(7),i,s).o;
  H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); return i+j; } }
 [MethodImpl(MethodImplOptions.NoInlining)] static int F4(int k,C p,C q,ref int r0){ unchecked{ int i=1,j=-1; long l=k; double x=0.5; object ox=null; S3 s=default; S2 t=default;
  p.o=p.o;
  try { t=default(S2); t=M2(p.o,M1((int)l),j,q.s); t=new S2{o=q.n,i=(j+i)}; } catch(DivideByZeroException) { H(2); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);   } catch(ArgumentException e799549830) when(Fl(e799549830,j+2)) { H(5);  s=q.n.s; p=ox as C; }
  i=M3(checked(i*ab[k&7])).y; l=(k-j); x=x+q.d;
  H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); return i+j; } }
 [MethodImpl(MethodImplOptions.NoInlining)] static int F5(int k,C p,C q,ref int r0){ unchecked{ int i=k,j=k+1; long l=k; double x=0.5; object ox=null; S3 s=default; S2 t=default;
  s=q.n.s;
  try { q=(C)(object)M3((k*i+i)).s; } catch(OverflowException) { H(4); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); l=l*k;  }
  go=go; j=j; l=k;
  try { for(int z2=0;z2<1;z2++) { if(ox==go) { ox=ao[q.a[j]]; } } } catch(NullReferenceException) { H(0); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); i=gi;  } catch(OverflowException e967501178) when(Fl(e967501178,j+2)) { H(4); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);  }
  j=(Th(r0)-M3((-1)).y); if(i<j) { H((j%(j+j))); }
  H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); return i+j; } }
 [MethodImpl(MethodImplOptions.NoInlining)] static int F6(int k,C p,C q,ref int r0){ unchecked{ int i=0,j=1; long l=k; double x=0.5; object ox="i"; S3 s=default; S2 t=default;
  ab[(int)q.f]=(byte)(k+p.n.i); l=l-checked(j*1); p.d=q.d+x;
  try { if(l>i) { p=ac[ai[(int)l]]; } x=p.d; l=l*(i*i+gi); } catch(IndexOutOfRangeException e817986750) when(Fl(e817986750,i+0)) { H(1); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);  } catch(DivideByZeroException) { H(2); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); try { H(ab[k&7]); i=(ai[gi]+r0); } catch(OverflowException) { H(4); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); t=default(S2);  }  }
  ab[Th((int)l)]=(byte)(k+(i*k+k));
  try { try { go=go; } catch(IndexOutOfRangeException) { H(1);    } catch(OverflowException) { H(4);   throw; } } catch(DivideByZeroException) { H(2); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); i=q.n.i; H(q.n.i);  } catch(InvalidCastException) { H(3); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);   } catch(OverflowException e504184324) when(Fl(e504184324,i+0)) { H(4);   }
  p.s=p.s;
  H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); return i+j; } }
 [MethodImpl(MethodImplOptions.NoInlining)] static int F7(int k,C p,C q,ref int r0){ unchecked{ int i=k,j=k+1; long l=k; double x=0.5; object ox=null; S3 s=default; S2 t=default;
  s=default(S3); t=M2(p.o,M1((int)q.f),j,q.s); ai[(i/(k-ab[k&7]))]=(i-(int)l);
  try { i=gi; l=l*(j-ab[k&7]); } catch(InvalidCastException) { H(3);  ai[M3(r0).y]-=(i+r0); l=l-j;  } catch(ArrayTypeMismatchException e808844439) when(Fl(e808844439,k+2)) { H(6);   }
  j=r0;
  H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); return i+j; } }
 [MethodImpl(MethodImplOptions.NoInlining)] static int F8(int k,C p,C q,ref int r0){ unchecked{ int i=0,j=k+1; long l=k; double x=0.5; object ox=null; S3 s=default; S2 t=default;
  x=x+q.d; ((object[])ast)[ai[j]]=In(p.o);
  try { try { p.i+=Th(r0); j=((ab[k&7]*k+k)+(ab[k&7]%(j+r0))); } finally { H(i);  } if(ox==go) { s=M3(i); } } finally { H(i); l^=5; }
  ab[r0]=(byte)(k+checked(j*k));
  H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); return i+j; } }
 [MethodImpl(MethodImplOptions.NoInlining)] static int F9(int k,C p,C q,ref int r0){ unchecked{ int i=1,j=1; long l=k; double x=0.5; object ox=null; S3 s=default; S2 t=default;
  q.s=M3((i*k+j));
  try { p.d=ad[(i%(j+ab[k&7]))]; } catch(ArgumentException e606299549) when(Fl(e606299549,i+3)) { H(5); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); for(int z2=0;z2<3;z2++) { for(int z1=0;z1<3;z1++) { ab[q.n.i]=(byte)(k+Th(j)); j=ai[(int)l]; H(i); } try { p.d=q.d+x; q=(C)(object)ox; } catch(DivideByZeroException) { H(2); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);   } catch(InvalidCastException) { H(3);    } catch(ArrayTypeMismatchException) { H(6); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); p.d=q.d+x; ox=(object)"lit";  } } }
  p.a[(k/(k-j))]*=ai[i]; x=x*2+p.f;
  try { try { j=i; l=l-q.a[12]; t=M2(ox,M1(i),k,s); } catch(DivideByZeroException e168286914) when(Fl(e168286914,i+2)) { H(2); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); p=q.n; p.d=q.d+x; s=a3[(k+k)]; } catch(InvalidCastException e752296621) when(Fl(e752296621,j+2)) { H(3); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); x=ad[(gi%(j+r0))]; } catch(OverflowException) { H(4);    } s=q.n.s; p=p.n; } catch(NullReferenceException) { H(0); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);   }
  p.d=x; p.d=x; i++; j--; l+=i;
  H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); return i+j; } }
 [MethodImpl(MethodImplOptions.NoInlining)] static int F10(int k,C p,C q,ref int r0){ unchecked{ int i=k,j=-1; long l=k; double x=0.5; object ox="i"; S3 s=default; S2 t=default;
  i=(int)q.f; ox=ox; q=null;
  try { l=checked(k*i); } catch(IndexOutOfRangeException) { H(1); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);   } catch(ArgumentException) { H(5); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);  throw; }
  p.s=p.s; p=ox as C;
  H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); return i+j; } }
 [MethodImpl(MethodImplOptions.NoInlining)] static int F11(int k,C p,C q,ref int r0){ unchecked{ int i=0,j=-1; long l=k; double x=0.5; object ox="i"; S3 s=default; S2 t=default;
  l=l-q.n.i;
  try { t=new S2{o=M1(ac[k&7].i).o,i=k}; j=((ab[k&7]*k+k)%(j+(i%(j+0)))); ab[r0]=(byte)(k+(r0-j)); } catch(InvalidCastException) { H(3); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);  throw; } catch(OverflowException) { H(4); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);   } catch(Exception) { H(7); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);  throw; }
  i++; j--; l+=i;
  try { ab[q.i]=(byte)(k+(int)q.f); l=l+ab[k&7]; ab[(i+j)]=(byte)(k+(gi/(k-k))); } catch(IndexOutOfRangeException) { H(1); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);   } catch(OverflowException) { H(4); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);  throw; } catch(ArgumentException) { H(5);    }
  l=l+M3(i).y; p.s=p.s; i=r0;
  H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); return i+j; } }
 [MethodImpl(MethodImplOptions.NoInlining)] static int F12(int k,C p,C q,ref int r0){ unchecked{ int i=k,j=1; long l=k; double x=0.5; object ox=null; S3 s=default; S2 t=default;
  i=(M3(gi).y/(k-(int)l)); ox=ast[ab[k&7]]; p.a[(j+j)]=((int)l+j);
  try { i=ai[checked(j*k)]; j=q.n.i; } finally { H(i); l^=5; }
  i=q.n.i; l=l-ai[k];
  try { for(int z2=0;z2<2;z2++) { ab[ab[k&7]]=(byte)(k+(i*gi+i)); } } catch(ArgumentException e714610889) when(Fl(e714610889,i+0)) { H(5); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);  }
  t=M2(ox,M1(i),k,s);
  H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); return i+j; } }
 [MethodImpl(MethodImplOptions.NoInlining)] static int F13(int k,C p,C q,ref int r0){ unchecked{ int i=1,j=1; long l=k; double x=0.5; object ox=null; S3 s=default; S2 t=default;
  i=M3(p.a[gi]).y; if(q!=null) { p=ac[(int)p.f]; } ((object[])ast)[Th(j)]=M2(ox,M1((int)p.f),(k-j),s).o;
  try { s=a3[(i-i)]; q.s=p.s; } catch(DivideByZeroException) { H(2); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); ab[ac[k&7].i]=(byte)(k+Th(7)); try { j=q.a[(int)q.f]; t=M2(p.o,M1((i+gi)),j,q.s); } finally { H(i); i+=3; }  } finally { H(i); l^=5; }
  j=ai[(r0-j)]; x=p.f;
  H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); return i+j; } }
 [MethodImpl(MethodImplOptions.NoInlining)] static int F14(int k,C p,C q,ref int r0){ unchecked{ int i=1,j=k+1; long l=k; double x=0.5; object ox=null; S3 s=default; S2 t=default;
  x=ad[q.a[i]]; i=ab[k&7];
  try { l=l+ai[i]; } catch(InvalidCastException) { H(3); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); j=((k+r0)-(i/(k-gi)));  } catch(ArgumentException) { H(5); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);   } catch(ArrayTypeMismatchException) { H(6); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);   }
  i=(ai[3]-(int)l); ox=ao[(int)q.f]; i=p.a[ai[gi]];
  H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); return i+j; } }
 [MethodImpl(MethodImplOptions.NoInlining)] static int F15(int k,C p,C q,ref int r0){ unchecked{ int i=0,j=-1; long l=k; double x=0.5; object ox=null; S3 s=default; S2 t=default;
  ab[ai[3]]=(byte)(k+i);
  try { t=M2(ox,M1(i),k,s); i=p.n.i; } catch(DivideByZeroException) { H(2); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); i=r0; x=ad[(i/(k-i))]; ao[p.n.i]=p.o;  }
  ab[ai[j]]=(byte)(k+gi); j=q.a[p.a[j]];
  H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); return i+j; } }
 [MethodImpl(MethodImplOptions.NoInlining)] static int F16(int k,C p,C q,ref int r0){ unchecked{ int i=k,j=1; long l=k; double x=0.5; object ox="i"; S3 s=default; S2 t=default;
  ox=M2(ox,M1((gi*r0+r0)),j,s).o; q.s=p.s;
  try { i++; j--; l+=i; ox=ast[checked((-2)*gi)]; } finally { H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); ox=s.s; }
  p.i*=(j*ab[k&7]+3);
  H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); return i+j; } }
 [MethodImpl(MethodImplOptions.NoInlining)] static int F17(int k,C p,C q,ref int r0){ unchecked{ int i=1,j=1; long l=k; double x=0.5; object ox=null; S3 s=default; S2 t=default;
  a3[checked(1*i)]=M3((j+i)); H(3); i=i;
  try { i=q.i; x=x+q.d; } catch(NullReferenceException e87179696) when(Fl(e87179696,j+1)) { H(0); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);  } catch(IndexOutOfRangeException) { H(1);   throw; }
  j=(ab[k&7]*(j+j)+(gi/(k-j))); ox=(object)"lit";
  try { i=q.n.i; } catch(IndexOutOfRangeException e761267053) when(Fl(e761267053,i+3)) { H(1); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);  }
  p.s=s; l=l+i;
  H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); return i+j; } }
 [MethodImpl(MethodImplOptions.NoInlining)] static int F18(int k,C p,C q,ref int r0){ unchecked{ int i=k,j=1; long l=k; double x=0.5; object ox="i"; S3 s=default; S2 t=default;
  x=ad[(i%(j+j))]; p.s=s; j=(ab[k&7]-(r0-i));
  try { l=l*M3((int)l).y; p=(C)(object)p.o; } catch(NullReferenceException e476309711) when(Fl(e476309711,k+1)) { H(0); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);  }
  q=q.n; if(ox==go) { s=M3(Th(ab[k&7])); }
  try { go=In(p.o); p=ox as C; } finally { H(i); ox=s.s; }
  ab[i]=(byte)(k+(j*ab[k&7]+j)); i++; j--; l+=i;
  H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); return i+j; } }
 [MethodImpl(MethodImplOptions.NoInlining)] static int F19(int k,C p,C q,ref int r0){ unchecked{ int i=1,j=-1; long l=k; double x=0.5; object ox="i"; S3 s=default; S2 t=default;
  q.i*=(i%(j+i)); gi+=(2+j); H(q.n.i);
  try { p.i+=q.n.i; s=M3(Th(j)); } finally { H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); ox=s.s; }
  i++; j--; l+=i;
  H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); return i+j; } }
 [MethodImpl(MethodImplOptions.NoInlining)] static int F20(int k,C p,C q,ref int r0){ unchecked{ int i=0,j=1; long l=k; double x=0.5; object ox="i"; S3 s=default; S2 t=default;
  s=a3[i];
  try { ab[M3(ab[k&7]).y]=(byte)(k+(ab[k&7]-gi)); go=s.s; } catch(IndexOutOfRangeException e564718037) when(Fl(e564718037,j+0)) { H(1); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); i++; j--; l+=i; } catch(ArgumentException) { H(5);  H(r0);  } catch(Exception) { H(7); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); j=ai[ai[i]]; t=M2(p.o,M1(j),j,q.s); i=ai[checked(j*(int)l)];  }
  j=((ab[k&7]*(int)l+(int)l)+ai[j]);
  H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); return i+j; } }
 [MethodImpl(MethodImplOptions.NoInlining)] static int F21(int k,C p,C q,ref int r0){ unchecked{ int i=k,j=1; long l=k; double x=0.5; object ox="i"; S3 s=default; S2 t=default;
  q=q.n; ox=s.s; j=ai[(int)l];
  try { for(int z2=0;z2<1;z2++) { x=p.f; i=ai[checked(gi*ab[k&7])]; i=Th(p.n.i); } p.d=x; } catch(InvalidCastException) { H(3); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);   } catch(OverflowException) { H(4); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);   }
  p.n.i*=p.a[r0];
  try { x=p.d; ox=go; } finally { H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); l^=5; }
  if(p==null) { p.n.i+=(int)l; } l=l*(int)l;
  H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); return i+j; } }
 [MethodImpl(MethodImplOptions.NoInlining)] static int F22(int k,C p,C q,ref int r0){ unchecked{ int i=1,j=k+1; long l=k; double x=0.5; object ox="i"; S3 s=default; S2 t=default;
  j=(M3(gi).y*(k+j)+(i%(j+k))); l=(r0/(k-ab[k&7]));
  try { s=default(S3); } catch(InvalidCastException e759805321) when(Fl(e759805321,i+3)) { H(3); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);  } catch(ArgumentException e350302336) when(Fl(e350302336,j+0)) { H(5); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);  }
  i=checked((int)l*j); l=l+(j/(k-j));
  try { if(k>2) { i++; j--; l+=i; } } finally { H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); l^=5; }
  t=new S2{o=go,i=i}; s=M3((k*7+gi));
  H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); return i+j; } }
 [MethodImpl(MethodImplOptions.NoInlining)] static int F23(int k,C p,C q,ref int r0){ unchecked{ int i=1,j=-1; long l=k; double x=0.5; object ox=null; S3 s=default; S2 t=default;
  l=l+p.n.i; if(p.i>j) { H(Th(i)); } x=x*2+p.f;
  try { p.d=x; s=a3[p.a[12]]; } catch(DivideByZeroException) { H(2); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);   }
  s=p.s;
  try { i=(q.a[0]*q.n.i+(gi-j)); } catch(IndexOutOfRangeException) { H(1); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);   } finally { H(i); ox=s.s; }
  p.i=j;
  H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); return i+j; } }
 [MethodImpl(MethodImplOptions.NoInlining)] static int F24(int k,C p,C q,ref int r0){ unchecked{ int i=1,j=k+1; long l=k; double x=0.5; object ox="i"; S3 s=default; S2 t=default;
  p.d=x; l=ai[j];
  try { l=l+p.a[(int)l]; } catch(ArrayTypeMismatchException e384931958) when(Fl(e384931958,i+2)) { H(6); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);  }
  p.a[((-1)-0)]+=(k+2); i=(p.i/(k-(k/(k-i))));
  try { i=(int)p.f; ((object[])ast)[i]=s.s; } finally { H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); ox=s.s; }
  ox=go; H(ac[k&7].i);
  H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); return i+j; } }
 [MethodImpl(MethodImplOptions.NoInlining)] static int F25(int k,C p,C q,ref int r0){ unchecked{ int i=0,j=-1; long l=k; double x=0.5; object ox=null; S3 s=default; S2 t=default;
  i=i; p.i+=ai[j];
  try { i++; j--; l+=i; ai[checked(k*k)]*=i; } catch(NullReferenceException) { H(0); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);   } catch(IndexOutOfRangeException) { H(1); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);   }
  l=(int)l;
  H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); return i+j; } }
 [MethodImpl(MethodImplOptions.NoInlining)] static int F26(int k,C p,C q,ref int r0){ unchecked{ int i=k,j=k+1; long l=k; double x=0.5; object ox="i"; S3 s=default; S2 t=default;
  l=l*j; l=l+(i%(j+j));
  try { ox=s.s; if(i<j) { q=ac[Th((int)l)]; } j=(ai[ab[k&7]]+q.a[r0]); } finally { H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); i+=3; }
  i=checked(gi*(i*j+k));
  H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); return i+j; } }
 [MethodImpl(MethodImplOptions.NoInlining)] static int F27(int k,C p,C q,ref int r0){ unchecked{ int i=0,j=k+1; long l=k; double x=0.5; object ox="i"; S3 s=default; S2 t=default;
  i=(ai[gi]-(r0/(k-k)));
  try { a3[(int)q.f]=s; } finally { H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); i+=3; }
  go=s.s;
  try { i=i; H(ai[5]); } catch(NullReferenceException) { H(0); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);   } catch(InvalidCastException) { H(3);  x=p.d; j=(q.a[i]/(k-p.n.i)); s=a3[(i%(j+j))];  }
  j=j; l=(i/(k-i));
  H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); return i+j; } }
 [MethodImpl(MethodImplOptions.NoInlining)] static int F28(int k,C p,C q,ref int r0){ unchecked{ int i=0,j=-1; long l=k; double x=0.5; object ox=null; S3 s=default; S2 t=default;
  j=(int)q.f; j=M3((int)q.f).y; p.s=p.s;
  try { H(ab[k&7]); ab[q.n.i]=(byte)(k+(r0%(j+k))); } catch(InvalidCastException) { H(3); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);   }
  ox=(object)"lit";
  H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); return i+j; } }
 [MethodImpl(MethodImplOptions.NoInlining)] static int F29(int k,C p,C q,ref int r0){ unchecked{ int i=0,j=1; long l=k; double x=0.5; object ox="i"; S3 s=default; S2 t=default;
  i=Th(q.n.i); j=ai[checked(9*0)]; H(p.n.i);
  try { ab[ab[k&7]]=(byte)(k+(k-r0)); p.d=q.d+x; ab[gi]=(byte)(k+M3(ab[k&7]).y); } finally { H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); ox=s.s; }
  x=p.d;
  try { H((ab[k&7]%(j+gi))); l=l*Th(i); } catch(NullReferenceException) { H(0); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);   } catch(IndexOutOfRangeException) { H(1);  j=checked(ai[5]*(9+j)); a3[(int)p.f]=M3((int)l); H(M3((int)l).y);  }
  p.d=x; i=r0; l=(j*k+j);
  H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); return i+j; } }
 [MethodImpl(MethodImplOptions.NoInlining)] static int F30(int k,C p,C q,ref int r0){ unchecked{ int i=0,j=-1; long l=k; double x=0.5; object ox="i"; S3 s=default; S2 t=default;
  t=default(S2);
  try { for(int z2=0;z2<1;z2++) { if(ox==go) { p.d=ad[(ab[k&7]*ab[k&7]+k)]; } } t=new S2{o=M2(ox,M1((j*r0+ab[k&7])),((int)l/(k-i)),s).o,i=(j%(j+r0))}; } catch(IndexOutOfRangeException) { H(1); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);   } catch(InvalidCastException) { H(3); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); x=x*2+p.f; for(int z2=0;z2<2;z2++) { j=ai[checked((int)l*ab[k&7])]; }  }
  p.i+=i; x=x+q.d;
  H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); return i+j; } }
 [MethodImpl(MethodImplOptions.NoInlining)] static int F31(int k,C p,C q,ref int r0){ unchecked{ int i=1,j=1; long l=k; double x=0.5; object ox=null; S3 s=default; S2 t=default;
  ab[ac[k&7].i]=(byte)(k+((int)l/(k-k))); q=null; i=ai[(int)q.f];
  try { s=p.s; for(int z2=0;z2<2;z2++) { j=(ai[i]-(int)l); } } catch(DivideByZeroException) { H(2);  H(checked(i*k)); t=M2(p.o,M1((gi/(k-i))),j,q.s);  }
  l=l+(r0%(j+i));
  H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); return i+j; } }
 [MethodImpl(MethodImplOptions.NoInlining)] static int F32(int k,C p,C q,ref int r0){ unchecked{ int i=0,j=1; long l=k; double x=0.5; object ox="i"; S3 s=default; S2 t=default;
  if(p==null) { q=q.n; } ai[((int)l/(k-ab[k&7]))]+=ai[gi]; q.s=p.s;
  try { j=j; s=M3(ab[k&7]); } finally { H(i); i+=3; }
  q.i=ai[ab[k&7]]; l=q.n.i; if(k>2) { ox=M2(ox,M1((int)q.f),(k*ab[k&7]+i),s).o; }
  H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); return i+j; } }
 [MethodImpl(MethodImplOptions.NoInlining)] static int F33(int k,C p,C q,ref int r0){ unchecked{ int i=1,j=1; long l=k; double x=0.5; object ox="i"; S3 s=default; S2 t=default;
  l=p.a[k]; x=ad[Th(j)];
  try { q=q.n; H(checked(j*i)); } catch(NullReferenceException) { H(0); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);   } catch(OverflowException e163195950) when(Fl(e163195950,j+0)) { H(4); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);  } catch(ArgumentException) { H(5);  i=M3((i/(k-5))).y; H(((int)l%(j+i))); H((i-k));  }
  l=l+(-2);
  H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); return i+j; } }
 [MethodImpl(MethodImplOptions.NoInlining)] static int F34(int k,C p,C q,ref int r0){ unchecked{ int i=0,j=1; long l=k; double x=0.5; object ox=null; S3 s=default; S2 t=default;
  j=M3(checked(i*(int)l)).y; l=l*M3(k).y;
  try { i++; j--; l+=i; s=M3(M3(r0).y); } catch(InvalidCastException) { H(3); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);   }
  x=x+q.d; if(l>i) { i++; j--; l+=i; } if(ox==go) { ab[k]=(byte)(k+(j/(k-gi))); }
  try { q.i*=k; } finally { H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);  }
  j=M3(ac[k&7].i).y; q.s=p.s; H((2+ab[k&7]));
  H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); return i+j; } }
 [MethodImpl(MethodImplOptions.NoInlining)] static int F35(int k,C p,C q,ref int r0){ unchecked{ int i=0,j=k+1; long l=k; double x=0.5; object ox=null; S3 s=default; S2 t=default;
  x=x*2+p.f; go=p.o;
  try { p.d=ad[(k%(j+(int)l))]; x=p.d; } catch(NullReferenceException) { H(0); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); try { p.d=ad[checked(i*k)]; t=M2(p.o,M1(checked(k*(int)l)),j,q.s); } finally { H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); l^=5; } for(int z2=0;z2<1;z2++) { x=x+q.d; t=new S2{o=p.o,i=k}; H(ai[i]); } try { ab[ai[i]]=(byte)(k+((int)l-r0)); ab[(ab[k&7]-k)]=(byte)(k+q.i); l=l+q.a[j]; } catch(OverflowException e179358557) when(Fl(e179358557,i+1)) { H(4);  j=(((int)l/(k-j))%(j+(int)p.f)); j=ai[ai[i]]; ab[p.a[k]]=(byte)(k+(gi%(j+gi))); } catch(ArrayTypeMismatchException) { H(6); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);   } catch(Exception e375034562) when(Fl(e375034562,j+1)) { H(7);  i++; j--; l+=i; }  }
  ((object[])ast)[((int)l*j+j)]=ao[p.n.i]; l=j;
  try { for(int z2=0;z2<1;z2++) { ((object[])ast)[k]=ox; } j=ai[Th(k)]; } catch(ArgumentException) { H(5);    }
  t=new S2{o=go,i=ai[j]}; i=ai[(3/(k-k))]; go=In(p.o);
  H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); return i+j; } }
 [MethodImpl(MethodImplOptions.NoInlining)] static int F36(int k,C p,C q,ref int r0){ unchecked{ int i=1,j=-1; long l=k; double x=0.5; object ox="i"; S3 s=default; S2 t=default;
  p.d=x; i=checked(checked(k*gi)*ai[j]); q.s=p.s;
  try { s=a3[p.i]; } catch(IndexOutOfRangeException) { H(1); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); x=x+q.d;  } catch(OverflowException e68981058) when(Fl(e68981058,j+3)) { H(4);  for(int z2=0;z2<2;z2++) { i++; j--; l+=i; } j=ai[((int)l*j+gi)]; } catch(Exception) { H(7); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); p.i-=(i%(j+r0)); throw; } finally { H(i); l^=5; }
  p.o=p.o; ab[ai[i]]=(byte)(k+(ab[k&7]/(k-k)));
  H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); return i+j; } }
 [MethodImpl(MethodImplOptions.NoInlining)] static int F37(int k,C p,C q,ref int r0){ unchecked{ int i=k,j=-1; long l=k; double x=0.5; object ox="i"; S3 s=default; S2 t=default;
  p.d=x;
  try { ao[((int)l+i)]=(object)"lit"; a3[(ab[k&7]+j)]=s; } catch(IndexOutOfRangeException e876729936) when(Fl(e876729936,i+0)) { H(1); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);  } catch(ArrayTypeMismatchException) { H(6);    } catch(Exception) { H(7); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);   }
  i=ai[0]; p.s=M3(((int)l-(-1))); t=M2(ox,M1(i),k,s);
  try { j=r0; j=ai[(j*i+k)]; j=k; } catch(DivideByZeroException e93995848) when(Fl(e93995848,i+1)) { H(2); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); i=((k%(j+2))+Th(k)); try { p.d=x; for(int z1=0;z1<1;z1++) { t=M2(ox,M1(i),k,s); i++; j--; l+=i; ox=(object)"lit"; } } catch(DivideByZeroException e340126081) when(Fl(e340126081,i+3)) { H(2); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);  } catch(InvalidCastException e655226536) when(Fl(e655226536,k+3)) { H(3); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);  } catch(ArrayTypeMismatchException e285205877) when(Fl(e285205877,k+2)) { H(6); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);  } } catch(InvalidCastException e473308876) when(Fl(e473308876,i+0)) { H(3);   } catch(OverflowException) { H(4);  ai[(i/(k-k))]-=(r0-j);  }
  p.s=s; i=(q.n.i+p.a[r0]); go=p.o;
  H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); return i+j; } }
 [MethodImpl(MethodImplOptions.NoInlining)] static int F38(int k,C p,C q,ref int r0){ unchecked{ int i=k,j=-1; long l=k; double x=0.5; object ox=null; S3 s=default; S2 t=default;
  l=l+ai[gi];
  try { p.n.i+=k; x=p.f; p.o=M2(ox,M1(q.a[j]),M3(gi).y,s).o; } catch(DivideByZeroException) { H(2);    } catch(OverflowException) { H(4); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);   } catch(ArgumentException e807911496) when(Fl(e807911496,i+0)) { H(5); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);  }
  l=l+ai[gi]; j=checked(ai[0]*checked(i*(int)l)); p.d=ad[(r0*i+j)];
  try { if(k>2) { j=M3(k).y; } ab[(j/(k-(int)l))]=(byte)(k+(k+k)); } catch(InvalidCastException) { H(3); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); i++; j--; l+=i; p=p.n;  } catch(Exception e741335471) when(Fl(e741335471,i+1)) { H(7); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); p.d=x; p=(C)(object)ao[ai[i]]; }
  x=p.f; ab[(i-i)]=(byte)(k+(r0-k));
  H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); return i+j; } }
 [MethodImpl(MethodImplOptions.NoInlining)] static int F39(int k,C p,C q,ref int r0){ unchecked{ int i=1,j=k+1; long l=k; double x=0.5; object ox=null; S3 s=default; S2 t=default;
  x=x*2+p.f; x=p.d;
  try { l=l-ai[r0]; } catch(InvalidCastException e428398536) when(Fl(e428398536,j+0)) { H(3); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);  } catch(OverflowException) { H(4);  i++; j--; l+=i;  }
  i=M3(k).y; t=M2(ox,M1(i),k,s);
  try { p.i+=j; } catch(InvalidCastException) { H(3); H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i);   }
  l=l+(k-k); i=(12+1); j=p.i;
  H(i);H(j);H(l);H(r0);H(x<9e9?(long)(x*8):3);HO(ox);HO(s.s);H(s.x);H(s.y);HO(t.o);H(t.i); return i+j; } }
 static int Main(){ for(int k=0;k<7;k++){
  Init(k); h=3; try{ H(F0(k,ac[k],ac[7-k],ref ai[k])); } catch(Exception e){ H(e.GetType().Name.Length*100); } foreach(int x in ai) H(x); foreach(object x in ao) HO(x); H(gi); foreach(var x in a3){ H(x.x);H(x.y);HO(x.s); } foreach(var x in ac) if(x!=null){ H(x.i);HO(x.o);HO(x.s.s); } Console.WriteLine("F0 "+k+" "+h);
  Init(k); h=3; try{ H(F1(k,ac[k],ac[7-k],ref ai[k])); } catch(Exception e){ H(e.GetType().Name.Length*100); } foreach(int x in ai) H(x); foreach(object x in ao) HO(x); H(gi); foreach(var x in a3){ H(x.x);H(x.y);HO(x.s); } foreach(var x in ac) if(x!=null){ H(x.i);HO(x.o);HO(x.s.s); } Console.WriteLine("F1 "+k+" "+h);
  Init(k); h=3; try{ H(F2(k,ac[k],ac[7-k],ref ai[k])); } catch(Exception e){ H(e.GetType().Name.Length*100); } foreach(int x in ai) H(x); foreach(object x in ao) HO(x); H(gi); foreach(var x in a3){ H(x.x);H(x.y);HO(x.s); } foreach(var x in ac) if(x!=null){ H(x.i);HO(x.o);HO(x.s.s); } Console.WriteLine("F2 "+k+" "+h);
  Init(k); h=3; try{ H(F3(k,ac[k],ac[7-k],ref ai[k])); } catch(Exception e){ H(e.GetType().Name.Length*100); } foreach(int x in ai) H(x); foreach(object x in ao) HO(x); H(gi); foreach(var x in a3){ H(x.x);H(x.y);HO(x.s); } foreach(var x in ac) if(x!=null){ H(x.i);HO(x.o);HO(x.s.s); } Console.WriteLine("F3 "+k+" "+h);
  Init(k); h=3; try{ H(F4(k,ac[k],ac[7-k],ref ai[k])); } catch(Exception e){ H(e.GetType().Name.Length*100); } foreach(int x in ai) H(x); foreach(object x in ao) HO(x); H(gi); foreach(var x in a3){ H(x.x);H(x.y);HO(x.s); } foreach(var x in ac) if(x!=null){ H(x.i);HO(x.o);HO(x.s.s); } Console.WriteLine("F4 "+k+" "+h);
  Init(k); h=3; try{ H(F5(k,ac[k],ac[7-k],ref ai[k])); } catch(Exception e){ H(e.GetType().Name.Length*100); } foreach(int x in ai) H(x); foreach(object x in ao) HO(x); H(gi); foreach(var x in a3){ H(x.x);H(x.y);HO(x.s); } foreach(var x in ac) if(x!=null){ H(x.i);HO(x.o);HO(x.s.s); } Console.WriteLine("F5 "+k+" "+h);
  Init(k); h=3; try{ H(F6(k,ac[k],ac[7-k],ref ai[k])); } catch(Exception e){ H(e.GetType().Name.Length*100); } foreach(int x in ai) H(x); foreach(object x in ao) HO(x); H(gi); foreach(var x in a3){ H(x.x);H(x.y);HO(x.s); } foreach(var x in ac) if(x!=null){ H(x.i);HO(x.o);HO(x.s.s); } Console.WriteLine("F6 "+k+" "+h);
  Init(k); h=3; try{ H(F7(k,ac[k],ac[7-k],ref ai[k])); } catch(Exception e){ H(e.GetType().Name.Length*100); } foreach(int x in ai) H(x); foreach(object x in ao) HO(x); H(gi); foreach(var x in a3){ H(x.x);H(x.y);HO(x.s); } foreach(var x in ac) if(x!=null){ H(x.i);HO(x.o);HO(x.s.s); } Console.WriteLine("F7 "+k+" "+h);
  Init(k); h=3; try{ H(F8(k,ac[k],ac[7-k],ref ai[k])); } catch(Exception e){ H(e.GetType().Name.Length*100); } foreach(int x in ai) H(x); foreach(object x in ao) HO(x); H(gi); foreach(var x in a3){ H(x.x);H(x.y);HO(x.s); } foreach(var x in ac) if(x!=null){ H(x.i);HO(x.o);HO(x.s.s); } Console.WriteLine("F8 "+k+" "+h);
  Init(k); h=3; try{ H(F9(k,ac[k],ac[7-k],ref ai[k])); } catch(Exception e){ H(e.GetType().Name.Length*100); } foreach(int x in ai) H(x); foreach(object x in ao) HO(x); H(gi); foreach(var x in a3){ H(x.x);H(x.y);HO(x.s); } foreach(var x in ac) if(x!=null){ H(x.i);HO(x.o);HO(x.s.s); } Console.WriteLine("F9 "+k+" "+h);
  Init(k); h=3; try{ H(F10(k,ac[k],ac[7-k],ref ai[k])); } catch(Exception e){ H(e.GetType().Name.Length*100); } foreach(int x in ai) H(x); foreach(object x in ao) HO(x); H(gi); foreach(var x in a3){ H(x.x);H(x.y);HO(x.s); } foreach(var x in ac) if(x!=null){ H(x.i);HO(x.o);HO(x.s.s); } Console.WriteLine("F10 "+k+" "+h);
  Init(k); h=3; try{ H(F11(k,ac[k],ac[7-k],ref ai[k])); } catch(Exception e){ H(e.GetType().Name.Length*100); } foreach(int x in ai) H(x); foreach(object x in ao) HO(x); H(gi); foreach(var x in a3){ H(x.x);H(x.y);HO(x.s); } foreach(var x in ac) if(x!=null){ H(x.i);HO(x.o);HO(x.s.s); } Console.WriteLine("F11 "+k+" "+h);
  Init(k); h=3; try{ H(F12(k,ac[k],ac[7-k],ref ai[k])); } catch(Exception e){ H(e.GetType().Name.Length*100); } foreach(int x in ai) H(x); foreach(object x in ao) HO(x); H(gi); foreach(var x in a3){ H(x.x);H(x.y);HO(x.s); } foreach(var x in ac) if(x!=null){ H(x.i);HO(x.o);HO(x.s.s); } Console.WriteLine("F12 "+k+" "+h);
  Init(k); h=3; try{ H(F13(k,ac[k],ac[7-k],ref ai[k])); } catch(Exception e){ H(e.GetType().Name.Length*100); } foreach(int x in ai) H(x); foreach(object x in ao) HO(x); H(gi); foreach(var x in a3){ H(x.x);H(x.y);HO(x.s); } foreach(var x in ac) if(x!=null){ H(x.i);HO(x.o);HO(x.s.s); } Console.WriteLine("F13 "+k+" "+h);
  Init(k); h=3; try{ H(F14(k,ac[k],ac[7-k],ref ai[k])); } catch(Exception e){ H(e.GetType().Name.Length*100); } foreach(int x in ai) H(x); foreach(object x in ao) HO(x); H(gi); foreach(var x in a3){ H(x.x);H(x.y);HO(x.s); } foreach(var x in ac) if(x!=null){ H(x.i);HO(x.o);HO(x.s.s); } Console.WriteLine("F14 "+k+" "+h);
  Init(k); h=3; try{ H(F15(k,ac[k],ac[7-k],ref ai[k])); } catch(Exception e){ H(e.GetType().Name.Length*100); } foreach(int x in ai) H(x); foreach(object x in ao) HO(x); H(gi); foreach(var x in a3){ H(x.x);H(x.y);HO(x.s); } foreach(var x in ac) if(x!=null){ H(x.i);HO(x.o);HO(x.s.s); } Console.WriteLine("F15 "+k+" "+h);
  Init(k); h=3; try{ H(F16(k,ac[k],ac[7-k],ref ai[k])); } catch(Exception e){ H(e.GetType().Name.Length*100); } foreach(int x in ai) H(x); foreach(object x in ao) HO(x); H(gi); foreach(var x in a3){ H(x.x);H(x.y);HO(x.s); } foreach(var x in ac) if(x!=null){ H(x.i);HO(x.o);HO(x.s.s); } Console.WriteLine("F16 "+k+" "+h);
  Init(k); h=3; try{ H(F17(k,ac[k],ac[7-k],ref ai[k])); } catch(Exception e){ H(e.GetType().Name.Length*100); } foreach(int x in ai) H(x); foreach(object x in ao) HO(x); H(gi); foreach(var x in a3){ H(x.x);H(x.y);HO(x.s); } foreach(var x in ac) if(x!=null){ H(x.i);HO(x.o);HO(x.s.s); } Console.WriteLine("F17 "+k+" "+h);
  Init(k); h=3; try{ H(F18(k,ac[k],ac[7-k],ref ai[k])); } catch(Exception e){ H(e.GetType().Name.Length*100); } foreach(int x in ai) H(x); foreach(object x in ao) HO(x); H(gi); foreach(var x in a3){ H(x.x);H(x.y);HO(x.s); } foreach(var x in ac) if(x!=null){ H(x.i);HO(x.o);HO(x.s.s); } Console.WriteLine("F18 "+k+" "+h);
  Init(k); h=3; try{ H(F19(k,ac[k],ac[7-k],ref ai[k])); } catch(Exception e){ H(e.GetType().Name.Length*100); } foreach(int x in ai) H(x); foreach(object x in ao) HO(x); H(gi); foreach(var x in a3){ H(x.x);H(x.y);HO(x.s); } foreach(var x in ac) if(x!=null){ H(x.i);HO(x.o);HO(x.s.s); } Console.WriteLine("F19 "+k+" "+h);
  Init(k); h=3; try{ H(F20(k,ac[k],ac[7-k],ref ai[k])); } catch(Exception e){ H(e.GetType().Name.Length*100); } foreach(int x in ai) H(x); foreach(object x in ao) HO(x); H(gi); foreach(var x in a3){ H(x.x);H(x.y);HO(x.s); } foreach(var x in ac) if(x!=null){ H(x.i);HO(x.o);HO(x.s.s); } Console.WriteLine("F20 "+k+" "+h);
  Init(k); h=3; try{ H(F21(k,ac[k],ac[7-k],ref ai[k])); } catch(Exception e){ H(e.GetType().Name.Length*100); } foreach(int x in ai) H(x); foreach(object x in ao) HO(x); H(gi); foreach(var x in a3){ H(x.x);H(x.y);HO(x.s); } foreach(var x in ac) if(x!=null){ H(x.i);HO(x.o);HO(x.s.s); } Console.WriteLine("F21 "+k+" "+h);
  Init(k); h=3; try{ H(F22(k,ac[k],ac[7-k],ref ai[k])); } catch(Exception e){ H(e.GetType().Name.Length*100); } foreach(int x in ai) H(x); foreach(object x in ao) HO(x); H(gi); foreach(var x in a3){ H(x.x);H(x.y);HO(x.s); } foreach(var x in ac) if(x!=null){ H(x.i);HO(x.o);HO(x.s.s); } Console.WriteLine("F22 "+k+" "+h);
  Init(k); h=3; try{ H(F23(k,ac[k],ac[7-k],ref ai[k])); } catch(Exception e){ H(e.GetType().Name.Length*100); } foreach(int x in ai) H(x); foreach(object x in ao) HO(x); H(gi); foreach(var x in a3){ H(x.x);H(x.y);HO(x.s); } foreach(var x in ac) if(x!=null){ H(x.i);HO(x.o);HO(x.s.s); } Console.WriteLine("F23 "+k+" "+h);
  Init(k); h=3; try{ H(F24(k,ac[k],ac[7-k],ref ai[k])); } catch(Exception e){ H(e.GetType().Name.Length*100); } foreach(int x in ai) H(x); foreach(object x in ao) HO(x); H(gi); foreach(var x in a3){ H(x.x);H(x.y);HO(x.s); } foreach(var x in ac) if(x!=null){ H(x.i);HO(x.o);HO(x.s.s); } Console.WriteLine("F24 "+k+" "+h);
  Init(k); h=3; try{ H(F25(k,ac[k],ac[7-k],ref ai[k])); } catch(Exception e){ H(e.GetType().Name.Length*100); } foreach(int x in ai) H(x); foreach(object x in ao) HO(x); H(gi); foreach(var x in a3){ H(x.x);H(x.y);HO(x.s); } foreach(var x in ac) if(x!=null){ H(x.i);HO(x.o);HO(x.s.s); } Console.WriteLine("F25 "+k+" "+h);
  Init(k); h=3; try{ H(F26(k,ac[k],ac[7-k],ref ai[k])); } catch(Exception e){ H(e.GetType().Name.Length*100); } foreach(int x in ai) H(x); foreach(object x in ao) HO(x); H(gi); foreach(var x in a3){ H(x.x);H(x.y);HO(x.s); } foreach(var x in ac) if(x!=null){ H(x.i);HO(x.o);HO(x.s.s); } Console.WriteLine("F26 "+k+" "+h);
  Init(k); h=3; try{ H(F27(k,ac[k],ac[7-k],ref ai[k])); } catch(Exception e){ H(e.GetType().Name.Length*100); } foreach(int x in ai) H(x); foreach(object x in ao) HO(x); H(gi); foreach(var x in a3){ H(x.x);H(x.y);HO(x.s); } foreach(var x in ac) if(x!=null){ H(x.i);HO(x.o);HO(x.s.s); } Console.WriteLine("F27 "+k+" "+h);
  Init(k); h=3; try{ H(F28(k,ac[k],ac[7-k],ref ai[k])); } catch(Exception e){ H(e.GetType().Name.Length*100); } foreach(int x in ai) H(x); foreach(object x in ao) HO(x); H(gi); foreach(var x in a3){ H(x.x);H(x.y);HO(x.s); } foreach(var x in ac) if(x!=null){ H(x.i);HO(x.o);HO(x.s.s); } Console.WriteLine("F28 "+k+" "+h);
  Init(k); h=3; try{ H(F29(k,ac[k],ac[7-k],ref ai[k])); } catch(Exception e){ H(e.GetType().Name.Length*100); } foreach(int x in ai) H(x); foreach(object x in ao) HO(x); H(gi); foreach(var x in a3){ H(x.x);H(x.y);HO(x.s); } foreach(var x in ac) if(x!=null){ H(x.i);HO(x.o);HO(x.s.s); } Console.WriteLine("F29 "+k+" "+h);
  Init(k); h=3; try{ H(F30(k,ac[k],ac[7-k],ref ai[k])); } catch(Exception e){ H(e.GetType().Name.Length*100); } foreach(int x in ai) H(x); foreach(object x in ao) HO(x); H(gi); foreach(var x in a3){ H(x.x);H(x.y);HO(x.s); } foreach(var x in ac) if(x!=null){ H(x.i);HO(x.o);HO(x.s.s); } Console.WriteLine("F30 "+k+" "+h);
  Init(k); h=3; try{ H(F31(k,ac[k],ac[7-k],ref ai[k])); } catch(Exception e){ H(e.GetType().Name.Length*100); } foreach(int x in ai) H(x); foreach(object x in ao) HO(x); H(gi); foreach(var x in a3){ H(x.x);H(x.y);HO(x.s); } foreach(var x in ac) if(x!=null){ H(x.i);HO(x.o);HO(x.s.s); } Console.WriteLine("F31 "+k+" "+h);
  Init(k); h=3; try{ H(F32(k,ac[k],ac[7-k],ref ai[k])); } catch(Exception e){ H(e.GetType().Name.Length*100); } foreach(int x in ai) H(x); foreach(object x in ao) HO(x); H(gi); foreach(var x in a3){ H(x.x);H(x.y);HO(x.s); } foreach(var x in ac) if(x!=null){ H(x.i);HO(x.o);HO(x.s.s); } Console.WriteLine("F32 "+k+" "+h);
  Init(k); h=3; try{ H(F33(k,ac[k],ac[7-k],ref ai[k])); } catch(Exception e){ H(e.GetType().Name.Length*100); } foreach(int x in ai) H(x); foreach(object x in ao) HO(x); H(gi); foreach(var x in a3){ H(x.x);H(x.y);HO(x.s); } foreach(var x in ac) if(x!=null){ H(x.i);HO(x.o);HO(x.s.s); } Console.WriteLine("F33 "+k+" "+h);
  Init(k); h=3; try{ H(F34(k,ac[k],ac[7-k],ref ai[k])); } catch(Exception e){ H(e.GetType().Name.Length*100); } foreach(int x in ai) H(x); foreach(object x in ao) HO(x); H(gi); foreach(var x in a3){ H(x.x);H(x.y);HO(x.s); } foreach(var x in ac) if(x!=null){ H(x.i);HO(x.o);HO(x.s.s); } Console.WriteLine("F34 "+k+" "+h);
  Init(k); h=3; try{ H(F35(k,ac[k],ac[7-k],ref ai[k])); } catch(Exception e){ H(e.GetType().Name.Length*100); } foreach(int x in ai) H(x); foreach(object x in ao) HO(x); H(gi); foreach(var x in a3){ H(x.x);H(x.y);HO(x.s); } foreach(var x in ac) if(x!=null){ H(x.i);HO(x.o);HO(x.s.s); } Console.WriteLine("F35 "+k+" "+h);
  Init(k); h=3; try{ H(F36(k,ac[k],ac[7-k],ref ai[k])); } catch(Exception e){ H(e.GetType().Name.Length*100); } foreach(int x in ai) H(x); foreach(object x in ao) HO(x); H(gi); foreach(var x in a3){ H(x.x);H(x.y);HO(x.s); } foreach(var x in ac) if(x!=null){ H(x.i);HO(x.o);HO(x.s.s); } Console.WriteLine("F36 "+k+" "+h);
  Init(k); h=3; try{ H(F37(k,ac[k],ac[7-k],ref ai[k])); } catch(Exception e){ H(e.GetType().Name.Length*100); } foreach(int x in ai) H(x); foreach(object x in ao) HO(x); H(gi); foreach(var x in a3){ H(x.x);H(x.y);HO(x.s); } foreach(var x in ac) if(x!=null){ H(x.i);HO(x.o);HO(x.s.s); } Console.WriteLine("F37 "+k+" "+h);
  Init(k); h=3; try{ H(F38(k,ac[k],ac[7-k],ref ai[k])); } catch(Exception e){ H(e.GetType().Name.Length*100); } foreach(int x in ai) H(x); foreach(object x in ao) HO(x); H(gi); foreach(var x in a3){ H(x.x);H(x.y);HO(x.s); } foreach(var x in ac) if(x!=null){ H(x.i);HO(x.o);HO(x.s.s); } Console.WriteLine("F38 "+k+" "+h);
  Init(k); h=3; try{ H(F39(k,ac[k],ac[7-k],ref ai[k])); } catch(Exception e){ H(e.GetType().Name.Length*100); } foreach(int x in ai) H(x); foreach(object x in ao) HO(x); H(gi); foreach(var x in a3){ H(x.x);H(x.y);HO(x.s); } foreach(var x in ac) if(x!=null){ H(x.i);HO(x.o);HO(x.s.s); } Console.WriteLine("F39 "+k+" "+h);
  } return 100; } }