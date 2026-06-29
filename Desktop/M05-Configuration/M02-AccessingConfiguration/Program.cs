var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// return single value by key 
app.Map("/get-value-by-key/{key}", (string key, IConfiguration config) =>
{
    return config[key] ?? "Not Found";
});


// return value by path 
app.Map("/get-value-by-path/{key}", (string key, IConfiguration config) =>
{
    return config[key] ?? "Not Found";
});


// Extension Methods By ASP NET CORE

app.Map("/get-connection-string", (IConfiguration config) =>
{
    return config.GetConnectionString("DefaultConnection");
});


// call single value 
app.Map("/get-value/{key}", (string key, IConfiguration config) =>
{
    return config.GetValue<string>(key);
});


// get hirarchy - section 
app.Map("/get", (IConfiguration config) =>
{
    // here you make configuration go to appSettings and get section of AppSettings into it and then fill AppSettings Object with data 
    var appSettings = config.GetSection(AppSettings.Name).Get<AppSettings>();
    return appSettings;
});



app.Map("/bind", (IConfiguration config) =>
{

    AppSettings appSettings = new();

    // only bind , but get return new object 
    config.GetSection(AppSettings.Name).Bind(appSettings);
});

app.Run();


public class AppSettings
{
    public const string Name = "AppSettings";
    public TimeSpan openAt { get; set; }
    public TimeSpan CloseAt { get; set; }
    public List<string>? DaysOpen { get; set; }
    public bool EnableOnlineBookind { get; set; }
    public int MaxDailyAppoinment { get; set; }
}