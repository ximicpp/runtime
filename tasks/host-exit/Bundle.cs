// Bundle HOST ASSEMBLY OUTPUT FILE...: makes a single-file app like the SDK does: names the app in the host, then adds the files
using System; using System.IO; using System.Linq; using System.Runtime.InteropServices;
using Microsoft.NET.HostModel.AppHost; using Microsoft.NET.HostModel.Bundle;
static class P
{
    static int Main(string[] a)
    {
        string name = Path.GetFileNameWithoutExtension(a[1]) + ".exe", output = a[2], host = Path.Combine(output, "named-host.exe");
        Directory.CreateDirectory(output);
        HostWriter.CreateAppHost(a[0], host, Path.GetFileName(a[1]));
        var bundler = new Bundler(name, output, BundleOptions.None, OSPlatform.Windows, RuntimeInformation.ProcessArchitecture, new Version(12, 0), appAssemblyName: Path.GetFileNameWithoutExtension(a[1]));
        var files = a.Skip(3).Select(f => new FileSpec(f, Path.GetFileName(f))).Append(new FileSpec(host, name)).ToList();
        Console.WriteLine("bundle " + bundler.GenerateBundle(files) + " with " + files.Count + " files");
        return 0;
    }
}
