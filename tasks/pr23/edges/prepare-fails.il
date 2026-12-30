.assembly extern System.Runtime { .publickeytoken = (B0 3F 5F 7F 11 D5 0A 3A ) }
.assembly extern System.Console { .publickeytoken = (B0 3F 5F 7F 11 D5 0A 3A ) }
.assembly ce { }
.class public auto ansi C extends [System.Runtime]System.Object
{
  .field private static int32 touch
  .method private static void Bad() cil managed noinlining { pop ret }
  .method public instance void BadI() cil managed noinlining { pop pop ret }
  .method public virtual newslot instance void BadV() cil managed noinlining { pop pop ret }
  .method private static int32 BadR() cil managed noinlining { pop ldc.i4.0 ret }
  .method public specialname rtspecialname instance void .ctor() cil managed { ldarg.0 call instance void [System.Runtime]System.Object::.ctor() ret }
  .method private static string Last() cil managed noinlining {
    .locals init (string s)
    .try { ldsfld int32 C::touch ldc.i4.1 add stsfld int32 C::touch call void C::Bad() leave.s N } catch [System.Runtime]System.InvalidProgramException { pop ldstr "ok" stloc.0 leave.s E }
    N: ldstr "none" ret E: ldloc.0 ret }
  .method private static string Only() cil managed noinlining {
    .locals init (string s)
    .try { call void C::Bad() leave.s N } catch [System.Runtime]System.InvalidProgramException { pop ldstr "ok" stloc.0 leave.s E }
    N: ldstr "none" ret E: ldloc.0 ret }
  .method private static string Before() cil managed noinlining {
    .locals init (string s)
    call void C::Bad() .try { ldsfld int32 C::touch ldc.i4.1 add stsfld int32 C::touch leave.s N } catch [System.Runtime]System.InvalidProgramException { pop ldstr "WRONG" stloc.0 leave.s E }
    N: ldstr "none" ret E: ldloc.0 ret }
  .method private static string LastR() cil managed noinlining {
    .locals init (string s)
    .try { call int32 C::BadR() pop leave.s N } catch [System.Runtime]System.InvalidProgramException { pop ldstr "ok" stloc.0 leave.s E }
    N: ldstr "none" ret E: ldloc.0 ret }
  .method private static string LastI(class C c) cil managed noinlining {
    .locals init (string s)
    .try { ldarg.0 call instance void C::BadI() leave.s N } catch [System.Runtime]System.InvalidProgramException { pop ldstr "ok" stloc.0 leave.s E }
    N: ldstr "none" ret E: ldloc.0 ret }
  .method private static string LastV(class C c) cil managed noinlining {
    .locals init (string s)
    .try { ldarg.0 callvirt instance void C::BadV() leave.s N } catch [System.Runtime]System.InvalidProgramException { pop ldstr "ok" stloc.0 leave.s E }
    N: ldstr "none" ret E: ldloc.0 ret }
  .method private static string BeforeV(class C c) cil managed noinlining {
    .locals init (string s)
    ldarg.0 callvirt instance void C::BadV() .try { ldsfld int32 C::touch ldc.i4.1 add stsfld int32 C::touch leave.s N } catch [System.Runtime]System.InvalidProgramException { pop ldstr "WRONG" stloc.0 leave.s E }
    N: ldstr "none" ret E: ldloc.0 ret }
  .method private static string LastD(class [System.Runtime]System.Action a) cil managed noinlining {
    .locals init (string s)
    .try { ldarg.0 callvirt instance void [System.Runtime]System.Action::Invoke() leave.s N } catch [System.Runtime]System.InvalidProgramException { pop ldstr "ok" stloc.0 leave.s E }
    N: ldstr "none" ret E: ldloc.0 ret }
  .method private static string LastFn() cil managed noinlining {
    .locals init (string s, native int p)
    .try { ldftn void C::Bad() stloc.1 ldloc.1 calli void() leave.s N } catch [System.Runtime]System.InvalidProgramException { pop ldstr "ok" stloc.0 leave.s E }
    N: ldstr "none" ret E: ldloc.0 ret }
  .method private static string LastDN(class [System.Runtime]System.Action a) cil managed noinlining {
    .locals init (string s)
    .try { ldarg.0 call instance void [System.Runtime]System.Action::Invoke() leave.s N } catch [System.Runtime]System.NullReferenceException { pop ldstr "ok" stloc.0 leave.s E }
    N: ldstr "none" ret E: ldloc.0 ret }
  .method private static string BeforeDN(class [System.Runtime]System.Action a) cil managed noinlining {
    .locals init (string s)
    ldarg.0 call instance void [System.Runtime]System.Action::Invoke() .try { ldsfld int32 C::touch ldc.i4.1 add stsfld int32 C::touch leave.s N } catch [System.Runtime]System.NullReferenceException { pop ldstr "WRONG" stloc.0 leave.s E }
    N: ldstr "none" ret E: ldloc.0 ret }
  .method private static string BeforeIN(class C c) cil managed noinlining {
    .locals init (string s)
    ldarg.0 callvirt instance void C::BadV() .try { ldsfld int32 C::touch ldc.i4.1 add stsfld int32 C::touch leave.s N } catch [System.Runtime]System.NullReferenceException { pop ldstr "WRONG" stloc.0 leave.s E }
    N: ldstr "none" ret E: ldloc.0 ret }
  .method private static void T(string name, class [System.Runtime]System.Func`1<string> f) cil managed noinlining {
    .locals init (string s)
    .try { ldarg.1 callvirt instance !0 class [System.Runtime]System.Func`1<string>::Invoke() stloc.0 leave.s D } catch [System.Runtime]System.Exception { callvirt instance class [System.Runtime]System.Type [System.Runtime]System.Exception::GetType() callvirt instance string [System.Runtime]System.Type::get_Name() stloc.0 ldstr "out:" ldloc.0 call string [System.Runtime]System.String::Concat(string, string) stloc.0 leave.s D }
    D: ldarg.0 ldstr ": " ldloc.0 call string [System.Runtime]System.String::Concat(string, string, string) call void [System.Console]System.Console::WriteLine(string) ret }
  .method public static void Main() cil managed {
    .entrypoint
    .locals init (class C c, class [System.Runtime]System.Action a)
    newobj instance void C::.ctor() stloc.0
    ldnull ldftn void C::Bad() newobj instance void [System.Runtime]System.Action::.ctor(object, native int) stloc.1
    ldstr "Last" ldnull ldftn string C::Last() newobj instance void class [System.Runtime]System.Func`1<string>::.ctor(object, native int) call void C::T(string, class [System.Runtime]System.Func`1<string>)
    ldstr "Only" ldnull ldftn string C::Only() newobj instance void class [System.Runtime]System.Func`1<string>::.ctor(object, native int) call void C::T(string, class [System.Runtime]System.Func`1<string>)
    ldstr "Before" ldnull ldftn string C::Before() newobj instance void class [System.Runtime]System.Func`1<string>::.ctor(object, native int) call void C::T(string, class [System.Runtime]System.Func`1<string>)
    ldstr "LastR" ldnull ldftn string C::LastR() newobj instance void class [System.Runtime]System.Func`1<string>::.ctor(object, native int) call void C::T(string, class [System.Runtime]System.Func`1<string>)
    ldstr "LastFn" ldnull ldftn string C::LastFn() newobj instance void class [System.Runtime]System.Func`1<string>::.ctor(object, native int) call void C::T(string, class [System.Runtime]System.Func`1<string>)
    ldstr "LastI" ldloc.0 ldftn string C::LastI(class C) newobj instance void class [System.Runtime]System.Func`1<string>::.ctor(object, native int) call void C::T(string, class [System.Runtime]System.Func`1<string>)
    ldstr "LastV" ldloc.0 ldftn string C::LastV(class C) newobj instance void class [System.Runtime]System.Func`1<string>::.ctor(object, native int) call void C::T(string, class [System.Runtime]System.Func`1<string>)
    ldstr "BeforeV" ldloc.0 ldftn string C::BeforeV(class C) newobj instance void class [System.Runtime]System.Func`1<string>::.ctor(object, native int) call void C::T(string, class [System.Runtime]System.Func`1<string>)
    ldstr "LastD" ldloc.1 ldftn string C::LastD(class [System.Runtime]System.Action) newobj instance void class [System.Runtime]System.Func`1<string>::.ctor(object, native int) call void C::T(string, class [System.Runtime]System.Func`1<string>)
    ldstr "LastDN" ldnull ldftn string C::LastDN(class [System.Runtime]System.Action) newobj instance void class [System.Runtime]System.Func`1<string>::.ctor(object, native int) call void C::T(string, class [System.Runtime]System.Func`1<string>)
    ldstr "BeforeDN" ldnull ldftn string C::BeforeDN(class [System.Runtime]System.Action) newobj instance void class [System.Runtime]System.Func`1<string>::.ctor(object, native int) call void C::T(string, class [System.Runtime]System.Func`1<string>)
    ldstr "BeforeIN" ldnull ldftn string C::BeforeIN(class C) newobj instance void class [System.Runtime]System.Func`1<string>::.ctor(object, native int) call void C::T(string, class [System.Runtime]System.Func`1<string>)
    ret }
}
