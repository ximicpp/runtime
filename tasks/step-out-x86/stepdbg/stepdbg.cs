// A small debugger for stepcheck.py, for systems without a build of netcoredbg (Windows x86). It uses ICorDebug through the packages ClrDebug and
// Microsoft.Diagnostics.DbgShim and understands the few requests of the debug adapter protocol that stepcheck.py sends. It must have the same
// architecture as the program. Steps are set up like in netcoredbg, so the stops can be compared,
// except for a step out of an async method.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using ClrDebug;

record Point(int Method, int Offset, int End, int Line, int EndLine, int Column, string Document);

class Source
{
    public readonly CorDebugModule Module;
    public readonly Dictionary<int, List<Point>> Methods = new();
    readonly Dictionary<int, string> _names = new();

    public Source(CorDebugModule module, string pdb)
    {
        Module = module;
        using MetadataReaderProvider provider = MetadataReaderProvider.FromPortablePdbStream(File.OpenRead(pdb));
        MetadataReader reader = provider.GetMetadataReader();
        foreach (MethodDebugInformationHandle handle in reader.MethodDebugInformation)
        {
            int token = MetadataTokens.GetToken(handle.ToDefinitionHandle());
            var points = new List<Point>();
            SequencePoint[] all = reader.GetMethodDebugInformation(handle).GetSequencePoints().ToArray();
            for (int i = 0; i < all.Length; i++)
            {
                SequencePoint s = all[i];
                points.Add(new Point(token, s.Offset, i + 1 < all.Length ? all[i + 1].Offset : int.MaxValue, s.IsHidden ? 0 : s.StartLine, s.EndLine, s.StartColumn,
                                     reader.GetString(reader.GetDocument(s.Document).Name)));
            }
            if (points.Count > 0) Methods[token] = points;
        }
    }

    // The place for a breakpoint: the first statement that begins in the line, or the smallest one around it
    public Point Find(string file, int line)
    {
        IEnumerable<Point> all = Methods.Values.SelectMany(p => p).Where(p => p.Line != 0 && Path.GetFileName(p.Document) == file);
        return all.Where(p => p.Line == line).OrderBy(p => p.Column).ThenBy(p => p.Offset).FirstOrDefault()
            ?? all.Where(p => p.Line <= line && line <= p.EndLine).OrderBy(p => p.EndLine - p.Line).ThenBy(p => p.Offset).FirstOrDefault();
    }

    // The statement of an IL offset. Hidden ones belong to the statement before.
    public Point At(int method, int offset) => Methods.TryGetValue(method, out List<Point> p) ? p.LastOrDefault(x => x.Offset <= offset && x.Line != 0) ?? p.FirstOrDefault(x => x.Line != 0) : null;

    // The IL range of the statement, with the hidden ones that follow
    public (int, int)? Range(int method, int offset)
    {
        if (At(method, offset) is not Point s || offset < s.Offset) return null;
        Point next = Methods[method].FirstOrDefault(x => x.Offset > s.Offset && x.Line != 0);
        return (s.Offset, next?.Offset ?? -1);
    }
}

static class Program
{
    static readonly Stream s_in = Console.OpenStandardInput(), s_out = Console.OpenStandardOutput();
    static readonly object s_lock = new(), s_outLock = new();
    static readonly List<Source> s_sources = new();
    static readonly List<CorDebugFunctionBreakpoint> s_breakpoints = new();
    static string s_file; static int[] s_lines = [];
    static CorDebug s_debug; static CorDebugProcess s_process; static CorDebugThread s_stopped; static CorDebugStepper s_stepper;
    static bool s_exited;

    static void Send(object message)
    {
        byte[] body = JsonSerializer.SerializeToUtf8Bytes(message);
        lock (s_outLock) { s_out.Write(Encoding.ASCII.GetBytes($"Content-Length: {body.Length}\r\n\r\n")); s_out.Write(body); s_out.Flush(); }
    }

    static void Event(string name, object body) => Send(new { seq = 0, type = "event", @event = name, body });

    static JsonNode Receive()
    {
        int length = 0; var line = new StringBuilder();
        while (true)
        {
            int c = s_in.ReadByte();
            if (c < 0) return null;
            if (c == '\r') continue;
            if (c != '\n') { line.Append((char)c); continue; }
            if (line.Length == 0) break;
            if (line.ToString().StartsWith("Content-Length:", StringComparison.OrdinalIgnoreCase)) length = int.Parse(line.ToString().Substring(15));
            line.Clear();
        }
        byte[] body = new byte[length]; s_in.ReadExactly(body);
        return JsonNode.Parse(body);
    }

    static Source SourceOf(CorDebugFunction f) => f.Module is var m && s_sources.FirstOrDefault(s => s.Module.BaseAddress == m.BaseAddress) is Source s ? s : null;

    static void SetBreakpoints(Source source)
    {
        foreach (int line in s_lines)
        {
            if (source.Find(s_file, line) is not Point p) continue;
            CorDebugFunctionBreakpoint b = source.Module.GetFunctionFromToken(p.Method).ILCode.CreateBreakpoint(p.Offset);
            b.Activate(true); s_breakpoints.Add(b);
        }
    }

    static void Stop(string reason, CorDebugThread thread)
    {
        if (s_stepper != null) { s_stepper.TryDeactivate(); s_stepper = null; }
        s_stopped = thread; Event("stopped", new { reason, threadId = thread.Id, allThreadsStopped = true });
    }

    static void Attach(int pid, string dbgshim)
    {
        var shim = new DbgShim(NativeLibrary.Load(dbgshim)); EnumerateCLRsResult clrs = shim.EnumerateCLRs(pid);
        if (clrs.Items.Length == 0) throw new Exception("no runtime in the process");
        string version = shim.CreateVersionStringFromModule(pid, clrs.Items[0].Path);
        s_debug = shim.CreateDebuggingInterfaceFromVersionEx(CorDebugInterfaceVersion.CorDebugVersion_4_0, version); s_debug.Initialize();
        var callback = new CorDebugManagedCallback();
        callback.OnAnyEvent += (_, e) =>
        {
            lock (s_lock)
            {
                try
                {
                    switch (e)
                    {
                        case LoadModuleCorDebugManagedCallbackEventArgs m:
                            string pdb = Path.ChangeExtension(m.Module.Name, ".pdb");
                            if (!m.Module.IsDynamic && !m.Module.IsInMemory && File.Exists(pdb)) { var s = new Source(m.Module, pdb); s_sources.Add(s); SetBreakpoints(s); }
                            break;
                        case BreakpointCorDebugManagedCallbackEventArgs b: Stop("breakpoint", b.Thread); return;
                        case StepCompleteCorDebugManagedCallbackEventArgs s: Stop("step", s.Thread); return;
                        case Exception2CorDebugManagedCallbackEventArgs x:
                            // The debugger can only name the frame if the runtime reports an address inside of it
                            if (x.EventType == CorDebugExceptionCallbackType.DEBUG_EXCEPTION_CATCH_HANDLER_FOUND) Event("handler", new { frame = x.Frame is CorDebugFrame f ? Describe(f).ToString() : null });
                            break;
                        case ExitProcessCorDebugManagedCallbackEventArgs: s_exited = true; Event("exited", new { exitCode = 0 }); Event("terminated", new { }); return;
                    }
                }
                catch (Exception x) { Event("output", new { category = "stderr", output = $"{e.Kind}: {x}\n" }); }
                e.Controller.Continue(false);
            }
        };
        s_debug.SetManagedHandler(callback); s_process = s_debug.DebugActiveProcess(pid, false);
    }

    static JsonObject Describe(CorDebugFrame frame)
    {
        var o = new JsonObject { ["id"] = 0 };
        try
        {
            CorDebugFunction f = frame.Function; int token = f.Token; o["name"] = $"{Path.GetFileName(f.Module.Name)}!{token:x8}";
            if (frame is CorDebugILFrame il && il.IP is { pMappingResult: not (CorDebugMappingResult.MAPPING_UNMAPPED_ADDRESS or CorDebugMappingResult.MAPPING_NO_INFO) } ip
                && SourceOf(f) is Source s && s.At(token, ip.pnOffset) is Point p) { o["source"] = new JsonObject { ["path"] = p.Document }; o["line"] = p.Line; o["column"] = p.Column; }
        }
        catch (Exception x) { o["name"] = "[" + frame.GetType().Name + "] " + x.Message; }
        return o;
    }

    static void Resume(string command)
    {
        CorDebugThread thread = s_stopped ?? throw new Exception("not stopped");
        if (command != "continue")
        {
            CorDebugStepper stepper = thread.CreateStepper();
            stepper.SetInterceptMask(CorDebugIntercept.INTERCEPT_ALL & ~(CorDebugIntercept.INTERCEPT_SECURITY | CorDebugIntercept.INTERCEPT_CLASS_INIT));
            stepper.SetUnmappedStopMask(CorDebugUnmappedStop.STOP_NONE); stepper.SetJMC(false);
            if (command == "stepOut") stepper.StepOut();
            else if (thread.ActiveFrame is CorDebugILFrame il && SourceOf(il.Function) is Source s && s.Range(il.Function.Token, il.IP.pnOffset) is (int, int) r)
                stepper.StepRange(command == "stepIn", [new COR_DEBUG_STEP_RANGE { startOffset = r.Item1, endOffset = r.Item2 < 0 ? il.Function.ILCode.Size : r.Item2 }], 1);
            else stepper.Step(command == "stepIn");
            s_stepper = stepper;
        }
        s_stopped = null; s_process.Continue(false);
    }

    static object Handle(string command, JsonNode a, string dbgshim)
    {
        switch (command)
        {
            case "attach": Attach((int)a["processId"], dbgshim); break;
            case "setBreakpoints":
                lock (s_lock)
                {
                    s_file = Path.GetFileName((string)a["source"]["path"]); s_lines = a["breakpoints"].AsArray().Select(b => (int)b["line"]).ToArray();
                    if (s_process == null) break;
                    bool stop = s_stopped == null; if (stop) s_process.Stop(0);
                    foreach (CorDebugFunctionBreakpoint b in s_breakpoints) b.TryActivate(false);
                    s_breakpoints.Clear(); foreach (Source s in s_sources) SetBreakpoints(s);
                    if (stop) s_process.Continue(false);
                }
                break;
            case "stackTrace":
                lock (s_lock)
                {
                    CorDebugThread t = s_stopped ?? throw new Exception("not stopped"); var frames = new JsonArray();
                    CorDebugStackWalk walk = t.CreateStackWalk();
                    do { if (walk.TryGetFrame(out CorDebugFrame f) == HRESULT.S_OK && f != null) frames.Add(Describe(f)); } while (walk.TryNext() == HRESULT.S_OK);
                    return new { stackFrames = frames };
                }
            case "next": case "stepIn": case "stepOut": case "continue": lock (s_lock) Resume(command); break;
        }
        return new { };
    }

    static int Main(string[] args)
    {
        string dbgshim = args.FirstOrDefault(a => a.Contains("dbgshim")) ?? Path.Combine(AppContext.BaseDirectory, OperatingSystem.IsWindows() ? "dbgshim.dll" : "libdbgshim.so");
        while (Receive() is JsonNode r)
        {
            string command = (string)r["command"]; int seq = (int)r["seq"];
            try { object body = Handle(command, r["arguments"], dbgshim); Send(new { seq = 0, type = "response", request_seq = seq, success = true, command, body }); }
            catch (Exception x) { Send(new { seq = 0, type = "response", request_seq = seq, success = false, command, message = x.Message }); }
        }
        if (s_process != null && !s_exited) try { s_process.Stop(0); s_process.Detach(); } catch { }
        return 0;
    }
}
