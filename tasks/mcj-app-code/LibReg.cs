using System.Collections.Generic; using System.Runtime.CompilerServices;
namespace LibReg;
public static class Registrar
{
    public static int Count;
    [ModuleInitializer] internal static void Init() => Register();
    static void Register() { Count = new SortedSet<int> { 1, 2, 3 }.Count; }
}
