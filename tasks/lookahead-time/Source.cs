#pragma warning disable
using System;using System.IO;using System.Linq;using System.Reflection;using System.Runtime;using System.Runtime.CompilerServices;using System.Runtime.Loader;using System.Diagnostics;
class P{
 static void Main(string[] a){
  // Corpus.dll <out> <dir;dir> dll...   : loads each dll from memory (no R2R code) and compiles every non generic method
  int reps=int.Parse(Environment.GetEnvironmentVariable("REPS")??"1"); for(int r=0;r<reps;r++)Run(a); }
 static void Run(string[] a){
  var w=new StreamWriter(a[0]); var dirs=a[1].Split(';');
  var alc=new AssemblyLoadContext("x",false);
  alc.Resolving+=(c,n)=>{foreach(var d in dirs){var f=Path.Combine(d,n.Name+".dll");if(File.Exists(f))return c.LoadFromStream(new MemoryStream(File.ReadAllBytes(f)));}return null;};
  long n=0;double tot=0;var sw=Stopwatch.StartNew();
  foreach(var f in a.Skip(2)){
   Assembly asm; try{asm=alc.LoadFromStream(new MemoryStream(File.ReadAllBytes(f)));}catch(Exception e){Console.WriteLine(f+" "+e.Message);continue;}
   Type[] ts;try{ts=asm.GetTypes();}catch(ReflectionTypeLoadException e){ts=e.Types.Where(t=>t!=null).ToArray();}
   foreach(var t in ts){ if(t.ContainsGenericParameters)continue; MethodBase[] ms;
    try{const BindingFlags B=BindingFlags.Static|BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.DeclaredOnly;ms=t.GetMethods(B).Cast<MethodBase>().Concat(t.GetConstructors(B)).ToArray();}catch{continue;}
    foreach(var m in ms){ if(m.IsAbstract||m.ContainsGenericParameters)continue; int il;int eh=0,lc=0;
     try{var b=m.GetMethodBody();if(b==null)continue;il=b.GetILAsByteArray().Length;eh=b.ExceptionHandlingClauses.Count;lc=b.LocalVariables.Count;}catch{continue;}
     var c0=JitInfo.GetCompiledMethodCount(true);var t0=JitInfo.GetCompilationTime(true);
     try{RuntimeHelpers.PrepareMethod(m.MethodHandle);}catch{continue;}
     if(JitInfo.GetCompiledMethodCount(true)==c0)continue;
     var d=(JitInfo.GetCompilationTime(true)-t0).TotalMicroseconds;tot+=d;n++;
     w.WriteLine($"{d:F1}\t{il}\t{eh}\t{lc}\t{t.FullName}::{m.Name}");
    }}}
  w.Dispose();Console.WriteLine($"methods {n} jit {tot/1000:F0} ms wall {sw.ElapsedMilliseconds} ms");
 }}
