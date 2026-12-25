"""Generates the source files of the measured programs"""
import contextlib, io, pathlib


COLD_METHODS = r'''per = 200
print("using System;\nstatic class Cold {\n public static readonly Action[] All = new Action[%d];\n public static int Sink;\n static Cold() {" % n)
for c in range(0, n, per): print(f"  C{c//per}.Init(All);")
print(" }\n}")
for c in range(0, n, per):
    print(f"static class C{c//per} {{\n public static void Init(Action[] a) {{")
    for i in range(c, min(n, c+per)): print(f"  a[{i}] = M{i};")
    print(" }")
    for i in range(c, min(n, c+per)):
        print(f" static void M{i}() {{ int x = Cold.Sink + {i}; if ((x & 3) == 1) x = x * {i%97+3} ^ (x >> 3); else x += {i%31}; string s = x > 0 ? \"a\" : \"b\"; Cold.Sink = x + s.Length; }}")
    print("}")
'''

HOT_METHODS = r'''print("using System;\nusing System.Runtime.CompilerServices;\npublic struct V3 { public float X, Y, Z; public V3(float x, float y, float z) { X = x; Y = y; Z = z; } public static V3 operator +(V3 a, V3 b) => new V3(a.X + b.X, a.Y + b.Y, a.Z + b.Z); public static V3 operator *(V3 a, float s) => new V3(a.X * s, a.Y * s, a.Z * s); public readonly float Dot(V3 o) => X * o.X + Y * o.Y + Z * o.Z; }")
print("public abstract class Component { public V3 Pos, Vel; public int State; public Component Next; public abstract int Update(float dt); public virtual int Score() => State & 7; }")
for i in range(n):
    print(f"""sealed class K{i} : Component {{
 public K{i}() {{ Pos = new V3({i}, 1, 2); Vel = new V3(1, {i%7}, 3); State = {i}; }}
 static float Drag(float v) => v > {i%13+1} ? v * 0.{90+i%9}f : v + 0.01f;
 static int Mask(int s, int k) => (s ^ (k << {i%5+1})) & 0xffff;
 void Move(float dt) {{ Pos = Pos + Vel * dt; if (Pos.Dot(Vel) > 1000f) Vel = Vel * -1f; }}
 int Think(Component o) {{ State = Mask(State + o.Score(), {i}); return State; }}
 public override int Update(float dt) {{ Move(dt); Vel.X = Drag(Vel.X); Vel.Y = Drag(Vel.Y); return Think(Next); }}
}}""")
print("static class Hot { public static Component[] Make() { var a = new Component[%d];" % n)
for i in range(n): print(f" a[{i}] = new K{i}();")
print(" for (int i = 0; i < a.Length; i++) a[i].Next = a[(i + 1) % a.Length]; return a; } }")
'''

LOOPS = r'''print("using System;\nusing System.Diagnostics;\nstruct Ent { public float X, Y, Z, Vx, Vy, Vz; public int State, Hp, Team; public int[] Inv; }\nstatic class Sys {\n static float Clamp(float v, float a, float b) => v < a ? a : v > b ? b : v;\n static float Len(in Ent e) => MathF.Sqrt(e.X * e.X + e.Y * e.Y + e.Z * e.Z);\n static int Mix(int a, int b) => (a * 31) ^ (b + (a >> 7));\n static int Pick(int[] inv, int i) => inv[i & 7];")
names=[]
for size in (10, 40, 120, 300):
    for k in range(4):
        n=f"S{size}_{k}"; names.append((size,n))
        print(f" public static int {n}(Ent[] es, float dt) {{ int r = {k}; for (int i = 0; i < es.Length; i++) {{ ref Ent e = ref es[i];")
        for s in range(size):
            c=(s*7+k)%6
            print("  "+[f"e.X = Clamp(e.X + e.Vx * dt, -{s+10}f, {s+10}f);", f"if (e.State > {s%9}) r += Pick(e.Inv, r + {s}); else e.State++;", f"e.Hp = Mix(e.Hp, r + {s}) & 1023;", f"if (Len(e) > {s+5}f) {{ e.Vx = -e.Vx; r ^= {s}; }}", f"e.Vy += e.Team == {s%4} ? {s}f * dt : -dt; e.Y += e.Vy * dt;", f"e.Inv[(i + {s}) & 7] = Mix(r, e.Hp);"][c])
        print("  } return r; }")
print("}\nstatic class Program { static void Main(string[] args) { var es = new Ent[2000]; for (int i = 0; i < es.Length; i++) { es[i].Inv = new int[8]; es[i].Vx = i % 5; es[i].Team = i & 3; }\n double ms = 1000.0 / Stopwatch.Frequency; int sink = 0; var sys = new (int, Func<Ent[], float, int>)[] {" + ", ".join(f"({s}, Sys.{n})" for s,n in names) + """ };
 if (args.Length > 0) { int calls = int.Parse(args[1]); long t0 = Stopwatch.GetTimestamp();
  var th = new System.Threading.Thread[sys.Length]; for (int k = 0; k < th.Length; k++) { var f2 = sys[k].Item2; th[k] = new System.Threading.Thread(() => { var e2 = new Ent[2000]; for (int i = 0; i < e2.Length; i++) { e2[i].Inv = new int[8]; e2[i].Vx = i % 5; e2[i].Team = i & 3; } for (int c = 0; c < calls; c++) f2(e2, 0.016f); }); th[k].Start(); }
  foreach (var x in th) x.Join(); Console.WriteLine($"{(Stopwatch.GetTimestamp() - t0) * ms:F1}"); return; }
 foreach (var (size, f) in sys) {
  var t = new double[60]; for (int i = 0; i < 60; i++) { long s = Stopwatch.GetTimestamp(); sink ^= f(es, 0.016f); t[i] = (Stopwatch.GetTimestamp() - s) * ms; while ((Stopwatch.GetTimestamp() - s) * ms < 4) ; }
  int w = 1; for (int i = 1; i < 60; i++) if (t[i] > t[w]) w = i;
  double before = t[Math.Max(1, w - 1)], after = t[59];
  Console.WriteLine($"{size} " + string.Join(" ", Array.ConvertAll(t, x => x.ToString("F3"))));
 } if (sink == 1) Console.WriteLine(); } }""")
'''

FSHARP = r'''print("module Gen\nopen System\nopen System.Collections.Generic\n")
for i in range(n):
    print(f"""type Shape{i} =
    | Circle{i} of radius: float
    | Rect{i} of w: float * h: float
    | Group{i} of Shape{i} list
type Rec{i}<'a> = {{ Id: int; Name: string; Value: 'a; Items: 'a list }}
module M{i} =
    let rec area s =
        match s with
        | Circle{i} r when r > {i}.0 -> r * r * 3.14
        | Circle{i} r -> r * 2.0
        | Rect{i} (w, h) -> w * h
        | Group{i} xs -> xs |> List.map area |> List.sum
    let make f x = {{ Id = {i}; Name = sprintf "r%d_%s" {i} (string x); Value = f x; Items = [ for j in 0 .. {i%9} do if j % 2 = 0 then yield f x ] }}
    let update g r = {{ r with Value = g r.Value; Items = r.Items |> List.rev |> List.map g }}
    let inline add a b = a + b
    let table = dict [ for k in 1 .. {i%7+3} -> k, (fun x -> add x k) ]
    let run xs =
        let folded = xs |> Seq.mapi (fun ix x -> ix, make id x) |> Seq.filter (fun (ix, r) -> ix % {i%5+2} <> 0 || r.Id = {i}) |> Seq.toList
        let grouped = folded |> List.groupBy (fun (ix, _) -> ix % 3) |> Map.ofList
        async {{
            let! a = async {{ return grouped |> Map.fold (fun acc k v -> acc + k + List.length v) 0 }}
            if a > {i} then return Some (a, area (Group{i} [ Circle{i} 1.0; Rect{i} (2.0, float a) ])) else return None
        }}
""")
'''


def text(code, n=0):
    output = io.StringIO()
    with contextlib.redirect_stdout(output):
        exec(code, {"n": n})
    return output.getvalue()


def write(directory):
    """Cold.cs and Hot.cs belong to Trickle.cs. Large*.cs and the F# files are only compiled"""
    d = pathlib.Path(directory)
    hot = text(HOT_METHODS, 400)
    head, rest = hot.split("using System.Runtime.CompilerServices;\n", 1)
    files = {"Cold.cs": text(COLD_METHODS, 6000), "Hot.cs": hot, "Loops.cs": text(LOOPS), "Small.fs": text(FSHARP, 5), "Large.fs": text(FSHARP, 110)}
    files["Frames.cs"] = files["Loops.cs"].split("static class Program")[0] + (pathlib.Path(__file__).parent / "FramesMain.cs").read_text()
    for i in range(6):
        files[f"Large{i}.cs"] = f"{head}using System.Runtime.CompilerServices;\nnamespace N{i} {{ {rest}}}\n"
    for name, content in files.items():
        (d / name).write_text(content, encoding="utf-8")
