using DungeonMaster.Api.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAppAuthentication(builder.Configuration);
builder.Services.AddAppAuthorization();
builder.Services.AddAppCors(builder.Configuration);

var app = builder.Build();

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.Run();

/// <summary>
/// Entry point for WebApplicationFactory testing.
/// </summary>
public partial class Program
{
}
