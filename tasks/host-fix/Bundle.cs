// Bundle HOST ASSEMBLY OUTPUT gui|console single|host FILE...: names the app in the host like the SDK does; "single" also adds the files
using System; using System.IO; using System.Linq; using System.Runtime.InteropServices;
using Microsoft.NET.HostModel.AppHost; using Microsoft.NET.HostModel.Bundle;
static class P
{
    static int Main(string[] a)
    {
        bool mac = OperatingSystem.IsMacOS(), windows = OperatingSystem.IsWindows(), single = a[4] == "single";
        string app = Path.GetFileNameWithoutExtension(a[1]), name = app + (windows ? ".exe" : ""), output = a[2];
        Directory.CreateDirectory(output);
        string host = Path.Combine(output, single ? "named-host" : name);
        HostWriter.CreateAppHost(a[0], host, Path.GetFileName(a[1]), windowsGraphicalUserInterface: a[3] == "gui", enableMacOSCodeSign: mac);
        if (!single) { Console.WriteLine("host " + host); return 0; }
        var bundler = new Bundler(name, output, BundleOptions.None, windows ? OSPlatform.Windows : mac ? OSPlatform.OSX : OSPlatform.Linux, RuntimeInformation.ProcessArchitecture, new Version(12, 0), appAssemblyName: app, macosCodesign: mac);
        var files = a.Skip(5).Select(f => new FileSpec(f, Path.GetFileName(f))).Append(new FileSpec(host, name)).ToList();
        Console.WriteLine("bundle " + bundler.GenerateBundle(files) + " with " + files.Count + " files");
        return 0;
    }
}
