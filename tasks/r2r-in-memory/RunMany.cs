// RunMany.dll <dll> <stream|path>: runs the generated code, and prints its result and the number of methods compiled for each kind
using System;
using System.IO;
using System.Runtime.Loader;

public static class RunMany
{
    public static int Main(string[] args)
    {
        AssemblyLoadContext context = new("custom");
        var library = args[1] == "stream"
            ? context.LoadFromStream(new MemoryStream(File.ReadAllBytes(args[0])))
            : context.LoadFromAssemblyPath(Path.GetFullPath(args[0]));
        Console.WriteLine(library.GetType("Many").GetMethod("Run").Invoke(null, null));
        return 100;
    }
}
