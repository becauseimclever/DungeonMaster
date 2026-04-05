using DungeonMaster.Api.Extensions;
using DungeonMaster.Core.Campaigns;
using DungeonMaster.Core.Encounters;
using DungeonMaster.Core.Enemies;
using DungeonMaster.Core.Items;
using DungeonMaster.Core.Rulesets;
using DungeonMaster.Core.WorldBuilding;
using DungeonMaster.Infrastructure.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAppAuthentication(builder.Configuration);
builder.Services.AddAppAuthorization();
builder.Services.AddControllers();
builder.Services.AddScoped<ICampaignService, CampaignService>();
builder.Services.AddScoped<IEnemyService, EnemyService>();
builder.Services.AddScoped<IEncounterService, EncounterService>();
builder.Services.AddScoped<IItemService, ItemService>();
builder.Services.AddScoped<IRulesetService, RulesetService>();
builder.Services.AddScoped<IWorldService, WorldService>();
builder.Services.AddAppCors(builder.Configuration);
builder.Services.AddWorldBuilding();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

/// <summary>
/// Entry point for WebApplicationFactory testing.
/// </summary>
public partial class Program
{
}
