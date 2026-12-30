.assembly extern System.Runtime { .publickeytoken = (B0 3F 5F 7F 11 D5 0A 3A) .ver 11:0:0:0 }
.assembly extern Lib { }
.assembly BadIL { }
.module BadIL.dll
.class public auto ansi BadIL extends [System.Runtime]System.Object implements IBadIL {
  .method public static int32 M(int32 k) cil managed noinlining { .maxstack 8 add ret }
  .method public static void V(int32 k) cil managed noinlining { .maxstack 8 pop ret }
  .method public static int32 L(int32 k) cil managed noinlining { .maxstack 8 .locals init (valuetype [Lib]LibVtGone v) ldc.i4.1 ret }
  .method public static void LV(int32 k) cil managed noinlining { .maxstack 8 .locals init (valuetype [Lib]LibVtGone v) ret }
  .method public static string G<T>(int32 k) cil managed noinlining { .maxstack 8 add ret }
  .method public instance int32 I() cil managed noinlining { .maxstack 8 add ret }
  .method public hidebysig newslot virtual instance int32 Vi() cil managed { .maxstack 8 add ret }
  .method public hidebysig newslot virtual final instance int32 If() cil managed { .maxstack 8 add ret }
  .method public specialname rtspecialname instance void .ctor() cil managed { ldarg.0 call instance void [System.Runtime]System.Object::.ctor() ret }
}
.class interface public abstract auto ansi IBadIL { .method public hidebysig newslot abstract virtual instance int32 If() cil managed { } }
.class public auto ansi BadCt extends [System.Runtime]System.Object { .method public specialname rtspecialname instance void .ctor() cil managed noinlining { .maxstack 8 add ret } }
.class public auto ansi BadCc extends [System.Runtime]System.Object { .field public static int32 x .method public specialname rtspecialname static void .cctor() cil managed { .maxstack 8 add ret } .method public static int32 M(int32 k) cil managed noinlining { ldsfld int32 BadCc::x ret } }
