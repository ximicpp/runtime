// load <port> <seconds> <connections> <rate per second, 0 = as fast as possible> <endpoints at start> <ms between further endpoints, 0 = none> -- <server command...>
// Starts the server, waits for the first response, sends requests, prints one JSON line.
using System.Diagnostics; using System.Net; using System.Net.Sockets; using System.Text;
int port = int.Parse(args[0]), secs = int.Parse(args[1]), conns = int.Parse(args[2]), rate = int.Parse(args[3]), first = int.Parse(args[4]), step = int.Parse(args[5]); const int Total = 200;
var psi = new ProcessStartInfo(args[7]) { UseShellExecute = false }; foreach (var x in args.Skip(8)) psi.ArgumentList.Add(x);
var ep = new IPEndPoint(IPAddress.Loopback, port); var buckets = new int[secs * 20 + 40]; var cpu = new double[secs * 20 + 40]; int errors = 0; long next = 0;
var lat = new List<(float at, float ms)>[conns];
Exchange(null, "warm the client", new byte[1]); var sw = Stopwatch.StartNew(); using var p = Process.Start(psi)!;
try {
    double firstMs = -1; var buf0 = new byte[65536];
    while (sw.Elapsed.TotalSeconds < 30 && !p.HasExited) { try { using var s = new Socket(ep.AddressFamily, SocketType.Stream, ProtocolType.Tcp) { NoDelay = true }; s.Connect(ep); if (Exchange(s, Get(0, 1), buf0)) { firstMs = sw.Elapsed.TotalMilliseconds; break; } } catch (SocketException) { } Thread.Sleep(2); }
    if (firstMs < 0) { Console.WriteLine("{\"error\":\"no response\"}"); return 1; }
    p.Refresh(); double cpuFirst = p.TotalProcessorTime.TotalMilliseconds; var t0 = Stopwatch.StartNew();
    var threads = Enumerable.Range(0, conns).Select(c => new Thread(() => {
        var l = lat[c] = new(); var buf = new byte[65536]; var rnd = new Random(c + 1); Socket? s = null;
        while (t0.Elapsed.TotalSeconds < secs) {
            double due = t0.Elapsed.TotalMilliseconds;
            if (rate > 0) { due = Interlocked.Increment(ref next) * 1000.0 / rate; double w = due - t0.Elapsed.TotalMilliseconds; if (w > 0) Thread.Sleep(TimeSpan.FromMilliseconds(w)); if (due >= secs * 1000) break; }
            int avail = step == 0 ? first : Math.Min(Total, first + (int)(t0.Elapsed.TotalMilliseconds / step));
            int e = step > 0 && avail < Total && rnd.Next(4) == 0 ? avail - 1 : rnd.Next(first); e = e * 101 % Total;   // spreads over minimal API and controllers
            try { if (s == null) { s = new Socket(ep.AddressFamily, SocketType.Stream, ProtocolType.Tcp) { NoDelay = true, ReceiveTimeout = 10000 }; s.Connect(ep); }
                if (!Exchange(s, rnd.Next(3) == 0 ? Post(e, rnd.Next(64)) : Get(e, rnd.Next(64)), buf)) Interlocked.Increment(ref errors); }
            catch (SocketException) { Interlocked.Increment(ref errors); s?.Dispose(); s = null; if (p.HasExited) break; }
            double now = t0.Elapsed.TotalMilliseconds; int b = (int)(now / 50); if (b < buckets.Length) Interlocked.Increment(ref buckets[b]); l.Add(((float)now, (float)(now - due)));
        } s?.Dispose(); }) { IsBackground = true }).ToArray();
    foreach (var t in threads) t.Start();
    for (int i = 0; i < secs * 20; i++) { double w = (i + 1) * 50 - t0.Elapsed.TotalMilliseconds; if (w > 0) Thread.Sleep((int)w); p.Refresh(); if (p.HasExited) break; cpu[i] = p.TotalProcessorTime.TotalMilliseconds; }
    foreach (var t in threads) t.Join(12000);
    var all = lat.Where(l => l != null).SelectMany(l => l).ToList();
    double Pct(float a, float b, double q) { var v = all.Where(x => x.at >= a && x.at < b).Select(x => x.ms).Order().ToList(); return v.Count == 0 ? -1 : v[(int)Math.Min(v.Count - 1, q * v.Count)]; }
    long rss = p.HasExited ? -1 : p.WorkingSet64;
    Console.WriteLine($"{{\"first\":{firstMs:F1},\"cpuFirst\":{cpuFirst:F0},\"errors\":{errors},\"rss\":{rss >> 20},\"p50_2\":{Pct(0, 2000, .5):F3},\"p99_2\":{Pct(0, 2000, .99):F3},\"p99_5\":{Pct(0, 5000, .99):F3},\"max_5\":{Pct(0, 5000, 1):F2},\"p50_end\":{Pct((secs - 5) * 1000, secs * 1000, .5):F3},\"p99_end\":{Pct((secs - 5) * 1000, secs * 1000, .99):F3},\"req\":[{string.Join(',', buckets.Take(secs * 20))}],\"cpu\":[{string.Join(',', cpu.Take(secs * 20).Select(x => x.ToString("F0")))}]}}");
    return 0;
} finally { if (!p.HasExited) p.Kill(); p.WaitForExit(); }
static string Get(int e, int id) => $"GET /api/v{e}/items/{id}?q=c1 HTTP/1.1\r\nHost: localhost\r\nAccept: application/json\r\n\r\n";
static string Post(int e, int id) { var body = $"{{\"id\":{id},\"name\":\"abc{id}\",\"quantity\":3,\"created\":\"2026-01-02T03:04:05Z\",\"lines\":[{{\"id\":1,\"code\":\"x\",\"price\":2.5}},{{\"id\":2,\"code\":\"y\",\"price\":3.5}}]}}"; return $"POST /api/v{e}/items HTTP/1.1\r\nHost: localhost\r\nContent-Type: application/json\r\nContent-Length: {body.Length}\r\n\r\n{body}"; }
static bool Exchange(Socket? s, string req, byte[] buf) {
    var bytes = Encoding.ASCII.GetBytes(req); if (s == null) return false; s.Send(bytes); int n = 0, head = -1, need = -1;
    while (true) {
        int r = s.Receive(buf, n, buf.Length - n, SocketFlags.None); if (r == 0) throw new SocketException((int)SocketError.ConnectionReset); n += r; var d = buf.AsSpan(0, n);
        if (head < 0 && (head = d.IndexOf("\r\n\r\n"u8)) >= 0) { var h = Encoding.ASCII.GetString(d[..head]); int c = h.IndexOf("Content-Length: ", StringComparison.OrdinalIgnoreCase); if (c >= 0) { int z = h.IndexOf('\r', c); need = head + 4 + int.Parse(z < 0 ? h[(c + 16)..] : h[(c + 16)..z]); } }
        if (head >= 0 && (need >= 0 ? n >= need : d.EndsWith("0\r\n\r\n"u8))) return d.StartsWith("HTTP/1.1 200"u8);
    }
}
