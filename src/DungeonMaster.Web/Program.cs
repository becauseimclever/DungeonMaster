using DungeonMaster.Shared;
using DungeonMaster.Web;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

builder.Services.AddOidcAuthentication(options =>
{
    builder.Configuration.Bind("Oidc", options.ProviderOptions);
    options.ProviderOptions.ResponseType = "code";
});

builder.Services.AddAuthorizationCore(options =>
{
    options.AddPolicy("RequireDungeonMaster", p => p.RequireRole(AppRoles.DungeonMaster));
    options.AddPolicy("RequirePlayer", p => p.RequireRole(AppRoles.Player, AppRoles.DungeonMaster));
    options.AddPolicy("RequireAdmin", p => p.RequireRole(AppRoles.Admin));
});

await builder.Build().RunAsync();
