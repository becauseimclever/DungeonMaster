using DungeonMaster.Core.Rulesets;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DungeonMaster.Api.Controllers;

/// <summary>Ruleset management endpoints.</summary>
[ApiController]
[Route("api/rulesets")]
public sealed class RulesetController : ControllerBase
{
    private readonly IRulesetService _rulesetService;

    /// <summary>Initializes a new instance of the <see cref="RulesetController"/> class.</summary>
    /// <param name="rulesetService">Ruleset service.</param>
    public RulesetController(IRulesetService rulesetService) => _rulesetService = rulesetService;

    /// <summary>Gets all rulesets.</summary>
    /// <returns>The rulesets.</returns>
    [HttpGet]
    [Authorize(Policy = "RequirePlayer")]
    public async Task<IActionResult> GetRulesets()
    {
        var rulesets = await _rulesetService.GetAllRulesetsAsync();
        return Ok(rulesets);
    }

    /// <summary>Gets a ruleset by identifier.</summary>
    /// <param name="id">Ruleset identifier.</param>
    /// <returns>The ruleset.</returns>
    [HttpGet("{id:guid}")]
    [Authorize(Policy = "RequirePlayer")]
    public async Task<IActionResult> GetRuleset(Guid id)
    {
        var ruleset = await _rulesetService.GetRulesetAsync(id);
        return ruleset is null ? NotFound() : Ok(ruleset);
    }

    /// <summary>Creates a ruleset.</summary>
    /// <param name="command">Creation command.</param>
    /// <returns>The created ruleset.</returns>
    [HttpPost]
    [Authorize(Policy = "RequireDungeonMaster")]
    public async Task<IActionResult> CreateRuleset([FromBody] CreateRulesetCommand command)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var created = await _rulesetService.CreateRulesetAsync(command);
        return CreatedAtAction(nameof(GetRuleset), new { id = created.Id }, created);
    }

    /// <summary>Adds a custom rule to a ruleset.</summary>
    /// <param name="id">Ruleset identifier.</param>
    /// <param name="command">Custom rule command.</param>
    /// <returns>The created rule.</returns>
    [HttpPost("{id:guid}/custom-rules")]
    [Authorize(Policy = "RequireDungeonMaster")]
    public async Task<IActionResult> AddCustomRule(Guid id, [FromBody] AddCustomRuleCommand command)
    {
        var created = await _rulesetService.AddCustomRuleAsync(command with { RulesetId = id });
        return CreatedAtAction(nameof(GetRuleset), new { id }, created);
    }

    /// <summary>Deletes a custom rule.</summary>
    /// <param name="id">Ruleset identifier.</param>
    /// <param name="ruleId">Rule identifier.</param>
    /// <returns>No content.</returns>
    [HttpDelete("{id:guid}/custom-rules/{ruleId:guid}")]
    [Authorize(Policy = "RequireDungeonMaster")]
    public async Task<IActionResult> DeleteCustomRule(Guid id, Guid ruleId)
    {
        await _rulesetService.DeleteCustomRuleAsync(id, ruleId);
        return NoContent();
    }
}
