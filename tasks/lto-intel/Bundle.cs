using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Runtime.InteropServices; using Microsoft.NET.HostModel.Bundle;
// Bundle <singlefilehost> <framework directory> <app.dll> <output directory> <arch>
string host = args[0], fw = args[1], app = args[2], outDir = args[3]; string name = Path.GetFileNameWithoutExtension(app); Directory.CreateDirectory(outDir);
string rc = Path.Combine(outDir, name + ".runtimeconfig.json"); File.WriteAllText(rc, "{\"runtimeOptions\":{\"tfm\":\"net12.0\",\"includedFrameworks\":[{\"name\":\"Microsoft.NETCore.App\",\"version\":\"12.0.0\"}]}}");
string h2 = Path.Combine(outDir, "host"); Microsoft.NET.HostModel.AppHost.HostWriter.CreateAppHost(host, h2, name + ".dll", enableMacOSCodeSign: false); host = h2;
var f = new List<FileSpec> { new(host, name), new(app, name + ".dll"), new(rc, name + ".runtimeconfig.json") };
foreach (var d in Directory.GetFiles(fw, "*.dll").Where(d => Path.GetFileName(d).StartsWith("System") || Path.GetFileName(d).StartsWith("Microsoft") || Path.GetFileName(d) == "netstandard.dll")) f.Add(new(d, Path.GetFileName(d)));
var b = new Bundler(name, outDir, BundleOptions.None, OSPlatform.OSX, Enum.Parse<Architecture>(args[4], true), new Version(12, 0), macosCodesign: true); Console.WriteLine(b.GenerateBundle(f));
