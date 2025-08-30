var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
var message = "Hello ASP.Net World!";
app.MapGet("/", () => message);

app.Run();
