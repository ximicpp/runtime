using System.Runtime.CompilerServices; using System.Runtime.InteropServices;
[assembly: DisableRuntimeMarshalling] // crossgen2 makes machine code for the stubs then
public static unsafe class Lib
{
    [DllImport("libunm.so", EntryPoint = "Wait")] public static extern int P0(int* started, int* done, int limitMs);
    [DllImport("libunm.so", EntryPoint = "Wait")] public static extern int P1(int* started, int* done, int limitMs);
    [DllImport("libunm.so", EntryPoint = "Wait")] public static extern int P2(int* started, int* done, int limitMs);
    [DllImport("libunm.so", EntryPoint = "Wait")] public static extern int P3(int* started, int* done, int limitMs);
    [DllImport("libunm.so", EntryPoint = "Wait")] public static extern int P4(int* started, int* done, int limitMs);
    [DllImport("libunm.so", EntryPoint = "Wait")] public static extern int P5(int* started, int* done, int limitMs);
    [DllImport("libunm.so", EntryPoint = "Wait")] public static extern int P6(int* started, int* done, int limitMs);
    [DllImport("libunm.so", EntryPoint = "Wait")] public static extern int P7(int* started, int* done, int limitMs);
    [DllImport("libunm.so", EntryPoint = "Wait")] public static extern int P8(int* started, int* done, int limitMs);
    [DllImport("libunm.so", EntryPoint = "Wait")] public static extern int P9(int* started, int* done, int limitMs);
    [DllImport("libunm.so", EntryPoint = "Wait")] public static extern int P10(int* started, int* done, int limitMs);
    [DllImport("libunm.so", EntryPoint = "Wait")] public static extern int P11(int* started, int* done, int limitMs);
    [DllImport("libunm.so", EntryPoint = "Wait")] public static extern int P12(int* started, int* done, int limitMs);
    [DllImport("libunm.so", EntryPoint = "Wait")] public static extern int P13(int* started, int* done, int limitMs);
    [DllImport("libunm.so", EntryPoint = "Wait")] public static extern int P14(int* started, int* done, int limitMs);
    [DllImport("libunm.so", EntryPoint = "Wait")] public static extern int P15(int* started, int* done, int limitMs);
    [DllImport("libunm.so", EntryPoint = "Wait")] public static extern int P16(int* started, int* done, int limitMs);
    [DllImport("libunm.so", EntryPoint = "Wait")] public static extern int P17(int* started, int* done, int limitMs);
    [DllImport("libunm.so", EntryPoint = "Wait")] public static extern int P18(int* started, int* done, int limitMs);
    [DllImport("libunm.so", EntryPoint = "Wait")] public static extern int P19(int* started, int* done, int limitMs);
    [DllImport("libunm.so", EntryPoint = "Add"), SuppressGCTransition] public static extern int Quick(int a, int b);
    [DllImport("libunm.so", EntryPoint = "Add")] public static extern int Slow(int a, int b);
}
