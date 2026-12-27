// Shows the processor and whether hardware shadow stacks are on in this process
using System; using System.Runtime.InteropServices; using System.Runtime.Intrinsics.X86; using System.Text;
static class Cet
{
    [DllImport("kernel32")] static extern IntPtr GetCurrentProcess();
    [DllImport("kernel32")] static extern int GetProcessMitigationPolicy(IntPtr process, int policy, out uint flags, nint size);
    static int Main()
    {
        var name = new StringBuilder();
        for (int i = 0; i < 3; i++) { var r = X86Base.CpuId(unchecked((int)0x80000002) + i, 0); foreach (int x in new[] { r.Eax, r.Ebx, r.Ecx, r.Edx }) name.Append(Encoding.ASCII.GetString(BitConverter.GetBytes(x))); }
        bool processor = (X86Base.CpuId(7, 0).Ecx & 0x80) != 0;
        int ok = GetProcessMitigationPolicy(GetCurrentProcess(), 15, out uint flags, 4);
        Console.WriteLine($"MACHINE: {name.ToString().Trim('\0', ' ')}, Windows {Environment.OSVersion.Version}, processor has shadow stacks: {processor}, this process uses them: {(ok != 0 ? (flags & 1) != 0 : "unknown")} (0x{flags:X})");
        return 100;
    }
}
