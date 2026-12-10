using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using AtleticPoblenou;
using AtleticPoblenou.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddScoped<SupabaseAuthService>();
builder.Services.AddScoped<SupabaseClientService>();
builder.Services.AddScoped<ITeamDataService, TeamDataService>();
builder.Services.AddScoped<WeatherService>();
builder.Services.AddScoped<ThemeService>();
builder.Services.AddScoped<ZoomService>();
builder.Services.AddScoped<PushService>();

await builder.Build().RunAsync();
