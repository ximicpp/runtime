using System; using System.Runtime.CompilerServices; using System.Runtime.InteropServices;
[StructLayout(LayoutKind.Explicit, Pack = 1)] struct Item { [FieldOffset(0)] public string Name; [FieldOffset(8)] public byte Kind; }
static class P
{
    static int Main(string[] a)
    {
        var items = new Item[100];
        for (int i = 0; i < items.Length; i++) items[i] = new Item { Name = "item " + i, Kind = (byte)i };
        GC.Collect(); for (int i = 0; i < 10000; i++) _ = "other" + i;
        for (int i = 0; i < items.Length; i++) if (items[i].Name != "item " + i) { Console.WriteLine(i + ": wrong, " + items[i].Name); return 101; }
        object o = items[7]; Console.WriteLine(((Item)o).Kind); Console.WriteLine("right"); return 100;
    }
}
