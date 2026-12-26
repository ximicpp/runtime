# writes Endpoints.cs: N minimal API endpoints and N controllers, each with its own types and service
N=100; o=["using Microsoft.AspNetCore.Mvc;","using System.Linq;","public static class Endpoints { public const int Count = %d;" % N,
" public static void AddServices(IServiceCollection s) {"]+[f"  s.AddScoped<IRepo{i}, Repo{i}>();" for i in range(2*N)]+[" }"," public static void Map(WebApplication a) {"]
for i in range(N):
    o.append(f'  a.MapGet("/api/v{i}/items/{{id:int}}", (int id, string? q, IRepo{i} r) => Results.Ok(r.Find(id, q)));')
    o.append(f'  a.MapPost("/api/v{i}/items", (Item{i} x, IRepo{i} r) => x.Quantity < 0 ? Results.BadRequest() : Results.Ok(r.Add(x)));')
o+=[" }","}"]
for i in range(2*N):
    o.append(f"public record Line{i}(int Id, string Code, decimal Price); public record Item{i}(int Id, string Name, int Quantity, DateTime Created, List<Line{i}> Lines);")
    o.append(f"public interface IRepo{i} {{ Item{i} Find(int id, string? q); Item{i} Add(Item{i} x); }}")
    o.append(f'''public class Repo{i}(ILogger<Repo{i}> log) : IRepo{i} {{
 static readonly Dictionary<int, Item{i}> data = Enumerable.Range(0, 64).ToDictionary(k => k, k => new Item{i}(k, "item" + k, k * {i%7+1}, DateTime.UnixEpoch.AddHours(k), Enumerable.Range(0, {i%5+2}).Select(j => new Line{i}(j, "c" + (j * k), 1.25m * j)).ToList()));
 public Item{i} Find(int id, string? q) {{ log.LogDebug("find {{Id}}", id); var x = data[id & 63]; return x with {{ Lines = x.Lines.Where(l => q == null || !l.Code.StartsWith(q)).OrderByDescending(l => l.Price).ToList() }}; }}
 public Item{i} Add(Item{i} x) {{ log.LogDebug("add {{Id}}", x.Id); return x with {{ Quantity = x.Lines.Sum(l => l.Id) + {i}, Name = x.Name.ToUpperInvariant() }}; }} }}''')
for i in range(N,2*N):
    o.append(f'''[ApiController, Route("api/v{i}/items")] public class C{i}Controller(IRepo{i} r) : ControllerBase {{
 [HttpGet("{{id:int}}")] public ActionResult<Item{i}> Get(int id, [FromQuery] string? q) => Ok(r.Find(id, q));
 [HttpPost] public ActionResult<Item{i}> Post([FromBody] Item{i} x) => x.Quantity < 0 ? BadRequest() : Ok(r.Add(x)); }}''')
open('Endpoints.cs','w').write('\n'.join(o))
