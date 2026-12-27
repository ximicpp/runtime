// ExitCodes CODE LINES: writes many lines of 100 characters without a flush, then returns the code
using System; using System.IO;
static class P
{
    static int Main(string[] a)
    {
        int lines = int.Parse(a[1]);
        for (int i = 0; i < lines; i++) Console.Out.Write(i.ToString("D8") + new string('x', 91) + "\n");
        return int.Parse(a[0]);
    }
}
