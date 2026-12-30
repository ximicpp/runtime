// How deep can native code and managed methods call each other on the main thread?
using System; using System.Runtime.InteropServices;
unsafe class P {
 [UnmanagedCallersOnly] static int So(int a) { return a <= 0 ? 0 : 1 + ((delegate* unmanaged<int, int>)&So)(a - 1); }
 static int Main(string[] args) { int n = int.Parse(args[0]); return ((delegate* unmanaged<int, int>)&So)(n) == n ? 100 : 1; } }
