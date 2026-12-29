using System; using System.Runtime.CompilerServices;
// The compiled methods of klib throw a null reference, this file is interpreted
class P { static int s_wrong;
 static void T(string name, Func<string> f, string want){ string r; try { r = f(); } catch (Exception e) { r = "not caught: " + e.GetType().Name; } if (r != want) s_wrong++; Console.WriteLine((r == want ? "right " : "WRONG ") + name + ": " + r); Console.Out.Flush(); }
 static string Name(Action a){ try { a(); return "none"; } catch (Exception e) { return e.GetType().Name + (e.StackTrace.Contains("K.") ? "" : " without a stack trace"); } }
 static string Filter(Action a){ int n = 0; try { a(); return "none"; } catch (Exception e) when (n++ == 0 && e is NullReferenceException) { return "filter " + n; } }
 static void Inner(int[] log){ try { K.ThrowNull(null); } finally { log[4]++; } }
 static int Main(string[] args){ int[] log = new int[8]; const string N = "NullReferenceException"; int only = args.Length > 0 ? int.Parse(args[0]) : 0;
  void C(int i, string name, Func<string> f, string want){ if (only == 0 || only == i) T(i + " " + name, f, want); }
  C(1,"constant", () => Name(() => K.ThrowNullConst()), N);
  C(2,"variable", () => Name(() => K.ThrowNull(null)), N);
  C(3,"filter", () => Filter(() => K.ThrowNull(null)), "filter 1");
  C(4,"finally", () => Name(() => K.ThrowNullFinally(null, log)) + log[0], N + 1);
  C(5,"two compiled frames", () => Name(() => K.ThrowNullNested(null, log)) + log[1], N + 0);
  C(6,"caught in compiled code", () => K.ThrowNullCaughtHere(null), N);
  C(7,"rethrown", () => Name(() => K.Rethrow(null)), N);
  C(8,"in a catch", () => Name(() => K.ThrowNullInCatch(null, log)) + log[2], N + 1);
  C(9,"interpreted, compiled, interpreted, compiled", () => Name(() => K.CallsBack(() => Inner(log), log)) + log[3] + log[4], N + "11");
  C(10,"generic", () => Name(() => K.Generic<string>(null)), N);
  C(11,"not null", () => Name(() => K.ThrowNull(new FormatException())), "FormatException");
  C(12,"1000 times", () => { int n = 0; for (int i = 0; i < 1000; i++) if (Name(() => K.ThrowNull(null)) == N) n++; return n.ToString(); }, "1000");
  C(13,"another thread", () => { string r = null; var t = new System.Threading.Thread(() => r = Name(() => K.ThrowNull(null))); t.Start(); t.Join(); return r; }, N);
  Console.WriteLine(s_wrong + " wrong"); return s_wrong == 0 ? 100 : 1; } }
