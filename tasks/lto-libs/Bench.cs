// Compresses and decompresses one file in memory. Args: file. Prints: name, level, milliseconds to compress and to decompress (best of 3), compressed size
using System; using System.Diagnostics; using System.IO; using System.IO.Compression; using System.Linq;
static class Bench {
  static byte[] s_data; static byte[] s_out;
  static void Run(string name, int level, Func<Stream, Stream> compress, Func<Stream, Stream> decompress) {
    double c = double.MaxValue, d = double.MaxValue; int size = 0;
    for (int k = 0; k < 3; k++) {
      var target = new MemoryStream(s_data.Length + 1000000); long t = Stopwatch.GetTimestamp();
      using (var s = compress(target)) s.Write(s_data);
      c = Math.Min(c, Stopwatch.GetElapsedTime(t).TotalMilliseconds); size = (int)target.Length; target.Position = 0; t = Stopwatch.GetTimestamp();
      using (var s = decompress(target)) s.ReadExactly(s_out);
      d = Math.Min(d, Stopwatch.GetElapsedTime(t).TotalMilliseconds);
      if (!s_out.AsSpan().SequenceEqual(s_data)) throw new Exception("wrong data");
      if (c > 8000) break; }
    Console.WriteLine($"{name} {level} {c:F1} {d:F1} {size}"); }
  static int Main(string[] a) {
    s_data = File.ReadAllBytes(a[0]); s_out = new byte[s_data.Length];
    foreach (int q in new[] { 1, 5, 9 }) Run("Brotli", q, s => new BrotliStream(s, new BrotliCompressionOptions { Quality = q }, true), s => new BrotliStream(s, CompressionMode.Decompress, true));
    foreach (int q in new[] { 1, 3, 9, 15 }) Run("Zstandard", q, s => new ZstandardStream(s, new ZstandardCompressionOptions { Quality = q }, true), s => new ZstandardStream(s, CompressionMode.Decompress, true));
    foreach (int q in new[] { 1, 6 }) Run("ZLib", q, s => new ZLibStream(s, new ZLibCompressionOptions { CompressionLevel = q }, true), s => new ZLibStream(s, CompressionMode.Decompress, true));
    string dll = Process.GetCurrentProcess().Modules.Cast<ProcessModule>().First(m => m.ModuleName == "System.IO.Compression.Native.dll").FileName;
    Console.WriteLine($"loaded {dll} {new FileInfo(dll).Length}"); return 100; } }
