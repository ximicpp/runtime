using System.Runtime.CompilerServices; using System.Runtime.InteropServices;
public unsafe struct End { public byte* P; }
public static unsafe class MFN {
  // char* strtol(const char* this, char** result, int radix) has the signature that a C++ instance method "End C::M(int)" has on Windows; the marshalled ones need a stub
  [DllImport("msvcrt", EntryPoint="strtol", SetLastError=true)] [UnmanagedCallConv(CallConvs=[typeof(CallConvCdecl),typeof(CallConvMemberFunction)])] public static extern End Stub(byte* self, int radix);
  [DllImport("msvcrt", EntryPoint="strtol")] [UnmanagedCallConv(CallConvs=[typeof(CallConvCdecl),typeof(CallConvMemberFunction)])] public static extern End Direct(byte* self, int radix);
}
