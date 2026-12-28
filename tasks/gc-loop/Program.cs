using System; using System.Diagnostics;
static class P { static void Main() {
object[][] arrays = new object[300][];
for (int i = 0; i < arrays.Length; i++)
{
    arrays[i] = new object[1000];
    for (int j = 0; j < arrays[i].Length; j++)
        arrays[i][j] = new object();
}

for (int i = 0; i < 3; i++)
{
    GC.Collect(2, GCCollectionMode.Forced, blocking: false); // background GC

    int before = GC.CollectionCount(0);
    Stopwatch sw = Stopwatch.StartNew();
    GC.Collect(2, GCCollectionMode.Forced, blocking: false, compacting: true);
    Console.WriteLine($"{GC.CollectionCount(0) - before} GCs, {sw.ElapsedMilliseconds} ms");
}

GC.KeepAlive(arrays);
} }
