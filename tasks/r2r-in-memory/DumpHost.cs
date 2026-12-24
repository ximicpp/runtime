// DumpHost.dll <dll> <stream|path>: fails in a method of the library
using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;

public static class DumpHost
{
    public static int Main(string[] args)
    {
        AssemblyLoadContext context = new("custom");
        var library = args[1] == "stream"
            ? context.LoadFromStream(new MemoryStream(File.ReadAllBytes(args[0])))
            : context.LoadFromAssemblyPath(Path.GetFullPath(args[0]));
        return library.GetType("DumpLibrary").GetMethod("Outer").CreateDelegate<Func<int, int>>()(3);
    }
}
