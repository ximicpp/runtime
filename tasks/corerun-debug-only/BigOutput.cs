// BigOutput <code>: writes 5 MB to the standard output, 51,200 lines of 102 bytes, and returns the code
using System; using System.IO;
static class BigOutput
{
    static int Main(string[] a)
    {
        using (var w = new StreamWriter(Console.OpenStandardOutput(), bufferSize: 1 << 16) { NewLine = "\n" })
            for (int i = 0; i < 51200; i++) w.WriteLine(i.ToString("d5") + new string('x', 96));
        return int.Parse(a[0]);
    }
}
