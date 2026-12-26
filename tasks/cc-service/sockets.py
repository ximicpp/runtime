# sockets.py repo framework-dir product-dir out-dir: makes a project for System.Net.Sockets from the source of the tested commit.
# The framework that comes with the SDK is older than CoreLib, and on Unix its System.Net.Sockets doesn't work with the newer CoreLib.
import xml.etree.ElementTree as E, glob, os, sys
repo, framework, product, out = [os.path.abspath(x) for x in sys.argv[1:5]]
OS = 'osx' if sys.platform == 'darwin' else 'unix'
S=repo+'/src/libraries/System.Net.Sockets/src/'; C=repo+'/src/libraries/Common/src/'
items=[]
for g in E.parse(S+'System.Net.Sockets.csproj').getroot().findall('ItemGroup'):
    c=g.get('Condition','')
    if c and not (f"'{OS}'" in c or "!= 'browser'" in c or "!= 'windows'" in c): print('skip group', c[:90]); continue
    for i in g.findall('Compile'):
        ic=i.get('Condition','')
        if ic: print('item condition', i.get('Include'), ic)
        p=i.get('Include').replace('\\','/'); p=p.replace('$(CommonPath)',C) if '$(CommonPath)' in p else S+p
        if not glob.glob(p): print('missing',p)
        items.append(p)
sr=E.parse(S+'Resources/Strings.resx').getroot(); q=lambda s: '@"'+s.replace('"','""')+'"'
with open(out+'/SR.cs','w') as f:
    f.write('namespace System { internal static partial class SR {\n'+''.join(f'internal static string {d.get("name")} => {q(d.find("value").text or "")};\n' for d in sr.findall('data'))+
    'internal static string Format(string f, params object?[] a) => string.Format(f, a); internal static string Format(IFormatProvider? p, string f, params object?[] a) => string.Format(p, f, a); internal static bool UsingResourceKeys() => false; internal static string GetResourceString(string k) => k; }}\n')
snk=[p for d in ('~/.nuget/packages',repo+'/.packages') for p in glob.glob(os.path.expanduser(d)+'/microsoft.dotnet.arcade.sdk/*/tools/snk/MSFT.snk')][0]
A=glob.glob(repo+'/.dotnet/packs/Microsoft.NETCore.App.Ref/12*/analyzers/dotnet/cs')[0]
R=framework
APPLE=';SYSTEM_NET_SOCKETS_APPLE_PLATFORM;TARGET_OSX;TARGET_APPLE' if OS=='osx' else ';TARGET_LINUX'
open(out+'/System.Net.Sockets.csproj','w').write(f'''<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><TargetFramework>net12.0</TargetFramework><EnableDefaultItems>false</EnableDefaultItems><AllowUnsafeBlocks>true</AllowUnsafeBlocks><Nullable>enable</Nullable><LangVersion>preview</LangVersion>
<DefineConstants>$(DefineConstants);SYSTEM_NET_SOCKETS_DLL{APPLE};TARGET_UNIX;NET</DefineConstants><SignAssembly>true</SignAssembly><PublicSign>true</PublicSign><AssemblyOriginatorKeyFile>{snk}</AssemblyOriginatorKeyFile><AssemblyVersion>12.0.0.0</AssemblyVersion>
<DisableImplicitFrameworkReferences>true</DisableImplicitFrameworkReferences><NoStdLib>true</NoStdLib><ProduceReferenceAssembly>false</ProduceReferenceAssembly><RunAnalyzers>true</RunAnalyzers><NoWarn>$(NoWarn);CS1591;CS8632;CA2252;SYSLIB5007;CS0436;CS1685;CS3021;CA1416;SYSLIB0050;SYSLIB0051</NoWarn><Features>$(Features);runtime-async=on</Features><ImplicitUsings>disable</ImplicitUsings><AutoGenerateBindingRedirects>false</AutoGenerateBindingRedirects></PropertyGroup>
<ItemGroup><Compile Include="SR.cs" />{''.join(f'<Compile Include="{p}" />' for p in items)}
<Analyzer Include="{A}/Microsoft.Interop.LibraryImportGenerator.dll" /><Analyzer Include="{A}/Microsoft.Interop.SourceGeneration.dll" />
<Reference Include="{R}/*.dll" Exclude="{R}/System.Net.Sockets.dll;{R}/mscorlib.dll;{R}/netstandard.dll;{R}/System.Private.CoreLib.dll;{R}/*Native*.dll" Private="false" /><Reference Include="{product}/System.Private.CoreLib.dll" Private="false" /></ItemGroup></Project>''')
