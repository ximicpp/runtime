using System; using System.Diagnostics; using System.Linq; using System.Net.Http; using System.Threading.Tasks; using Microsoft.AspNetCore.Builder; using Microsoft.AspNetCore.Hosting; using Microsoft.AspNetCore.Hosting.Server; using Microsoft.AspNetCore.Hosting.Server.Features; using Microsoft.Extensions.DependencyInjection; using Microsoft.Extensions.Logging;
// The weather forecast sample of the web API template, called once by a client in the same process
var w = Stopwatch.StartNew(); double at = (DateTime.Now - Process.GetCurrentProcess().StartTime).TotalMilliseconds;
var builder = WebApplication.CreateBuilder(new WebApplicationOptions { Args = args, ContentRootPath = AppContext.BaseDirectory });
builder.Logging.ClearProviders(); builder.WebHost.UseUrls("http://127.0.0.1:0");
var app = builder.Build();
var summaries = new[] { "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching" };
app.MapGet("/weatherforecast", () => Enumerable.Range(1, 5).Select(i => new WeatherForecast(DateOnly.FromDateTime(DateTime.Now.AddDays(i)), Random.Shared.Next(-20, 55), summaries[Random.Shared.Next(summaries.Length)])).ToArray());
await app.StartAsync(); double started = w.Elapsed.TotalMilliseconds;
string url = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>().Addresses.First();
using var client = new HttpClient(); string s = await client.GetStringAsync(url + "/weatherforecast"); double first = w.Elapsed.TotalMilliseconds;
Console.WriteLine($"main at {at:F0} started {started:F1} first response {first:F1} length {(s.Length > 100 ? "ok" : "bad")} jit {System.Runtime.JitInfo.GetCompiledMethodCount()} main thread {System.Runtime.JitInfo.GetCompiledMethodCount(true)}");
await app.StopAsync();
record WeatherForecast(DateOnly Date, int TemperatureC, string Summary) { public int TemperatureF => 32 + (int)(TemperatureC / 0.5556); }
