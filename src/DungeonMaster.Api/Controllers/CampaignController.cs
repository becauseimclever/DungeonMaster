using DungeonMaster.Core.Campaigns;
using DungeonMaster.Core.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DungeonMaster.Api.Controllers;

/// <summary>Campaign management endpoints.</summary>
[ApiController]
[Route("api/campaigns")]
public sealed class CampaignController : ControllerBase
{
    private readonly ICampaignService _campaignService;

    /// <summary>Initializes a new instance of the <see cref="CampaignController"/> class.</summary>
    /// <param name="campaignService">Campaign service.</param>
    public CampaignController(ICampaignService campaignService) => _campaignService = campaignService;

    /// <summary>Initializes a campaign.</summary>
    /// <param name="command">Initialization command.</param>
    /// <returns>The created campaign.</returns>
    [HttpPost]
    [Authorize(Policy = "RequireDungeonMaster")]
    public async Task<IActionResult> InitializeCampaign([FromBody] InitializeCampaignCommand command)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var created = await _campaignService.InitializeCampaignAsync(command);
            return CreatedAtAction(nameof(GetCampaign), new { id = created.Id }, created);
        }
        catch (DomainException ex)
        {
            if (ex.Message.Contains("active campaign already exists", StringComparison.OrdinalIgnoreCase))
            {
                return Conflict(ex.Message);
            }

            return BadRequest(ex.Message);
        }
    }

    /// <summary>Gets a campaign by identifier.</summary>
    /// <param name="id">Campaign identifier.</param>
    /// <returns>The campaign.</returns>
    [HttpGet("{id:guid}")]
    [Authorize(Policy = "RequirePlayer")]
    public async Task<IActionResult> GetCampaign(Guid id)
    {
        var campaign = await _campaignService.GetCampaignAsync(id);
        return campaign is null ? NotFound() : Ok(campaign);
    }

    /// <summary>Gets all active campaigns.</summary>
    /// <returns>The campaigns.</returns>
    [HttpGet]
    [Authorize(Policy = "RequirePlayer")]
    public async Task<IActionResult> GetCampaigns()
    {
        var campaigns = await _campaignService.GetActiveCampaignsAsync();
        return Ok(campaigns);
    }

    /// <summary>Sets the autopilot flag for a campaign.</summary>
    /// <param name="id">Campaign identifier.</param>
    /// <param name="enabled">Whether autopilot should be enabled.</param>
    /// <returns>No content.</returns>
    [HttpPatch("{id:guid}/autopilot")]
    [Authorize(Policy = "RequireDungeonMaster")]
    public async Task<IActionResult> SetAutopilot(Guid id, bool enabled)
    {
        await _campaignService.SetAutopilotAsync(id, enabled);
        return NoContent();
    }

    /// <summary>Pauses an active campaign.</summary>
    /// <param name="id">Campaign identifier.</param>
    /// <returns>No content.</returns>
    [HttpPatch("{id:guid}/pause")]
    [Authorize(Policy = "RequireDungeonMaster")]
    public async Task<IActionResult> PauseCampaign(Guid id)
    {
        await _campaignService.PauseCampaignAsync(id);
        return NoContent();
    }
}
