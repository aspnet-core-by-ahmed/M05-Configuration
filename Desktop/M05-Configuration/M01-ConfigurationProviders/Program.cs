var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddJsonFile("MyCustomConfig.json", optional: false, reloadOnChange: true);
builder.Configuration.AddIniFile("config.ini", false, true);

var configData = new Dictionary<string, string?>
{
    {"MaxConnections", "10"}
};

builder.Configuration.AddInMemoryCollection(configData);

var app = builder.Build();

app.MapGet("/{key}", (string key, IConfiguration config) =>
{
    return config[key] ?? "Not found";
});

app.MapGet("/ini/{key}", (string key, IConfiguration config) =>
{
    return config[key] ?? "Not found";
});

app.Run();
