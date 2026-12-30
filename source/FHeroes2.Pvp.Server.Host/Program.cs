using FHeroes2.Pvp.Server.Host;

var builder = WebApplication.CreateSlimBuilder(args);
builder.WebHost.UseStaticWebAssets();
builder.Services.AddHostedService<Worker>();

var app = builder.Build();

app.UseWebSockets();
app.MapStaticAssets();
app.MapFallbackToFile("index.html");

app.Run();
