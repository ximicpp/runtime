var b = WebApplication.CreateBuilder(args);
b.Logging.ClearProviders(); b.Logging.AddSimpleConsole().SetMinimumLevel(LogLevel.Warning);
b.Services.AddControllers().AddApplicationPart(typeof(Endpoints).Assembly); b.Services.AddProblemDetails(); b.Services.AddMemoryCache(); b.Services.AddCors(); b.Services.AddHealthChecks();
Endpoints.AddServices(b.Services);
var a = b.Build();
a.UseExceptionHandler(); a.UseCors(); a.UseRouting();
a.Use(async (c, next) => { c.Response.Headers["X-Request"] = c.TraceIdentifier; await next(c); });
a.MapHealthChecks("/ready"); a.MapControllers(); Endpoints.Map(a);
a.Run();
