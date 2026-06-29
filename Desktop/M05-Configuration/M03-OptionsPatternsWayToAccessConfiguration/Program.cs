using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// to use options pattern you must add it in DI Container 
// way 1
builder.Services.Configure<AppSettings>(builder.Configuration.GetSection(AppSettings.Name));

// way 2
// builder.Services.AddOptions<AppSettings>().Bind(builder.Configuration.GetSection(AppSettings.Name));

var app = builder.Build();

// singlton / per connection => Singlton Snapshot taken at startup
app.Map("/ioptions", (IOptions<AppSettings> options) =>
{
    return options.Value;
});

// per scope (per request)
app.Map("/ioptions-snapshot", (IOptionsSnapshot<AppSettings> options) =>
{
    return options.Value;
});

// Fresh on change 
app.Map("/ioptions-monitor", (IOptionsMonitor<AppSettings> options) =>
{
    return options.CurrentValue;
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