using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using SupportHub.Application.Dtos.Agent;
using SupportHub.Application.Exceptions;
using SupportHub.Application.Services;

namespace SupportHub.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces("application/json")]
public class AgentsController : ControllerBase
{
    private readonly IAgentService _agentService;
    private readonly ILogger<AgentsController> _logger;

    public AgentsController(IAgentService agentService, ILogger<AgentsController> logger)
    {
        _agentService = agentService;
        _logger = logger;
    }

    [HttpPost]
    public async Task<ActionResult<AgentResponse>> Create([FromBody] CreateAgentRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var agent = await _agentService.CreateAsync(request, cancellationToken);
            if (agent is null)
                return BadRequest("Failed to create agent. DisplayName and Email are required.");

            _logger.LogInformation("Created agent with id {AgentId}", agent.Id);
            return CreatedAtAction(nameof(GetById), new { id = agent.Id, version = "1.0" }, agent);
        }
        catch (DuplicateResourceException ex)
        {
            _logger.LogWarning(ex, "Duplicate email on agent creation");
            return Conflict(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create agent");
            return BadRequest("Failed to create agent");
        }
    }

    [HttpGet("{id:int}", Name = "GetAgentById")]
    public async Task<ActionResult<AgentResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        if (id <= 0)
            return BadRequest("Id should be greater than zero");

        try
        {
            var agent = await _agentService.GetByIdAsync(id, cancellationToken);
            return agent is null ? NotFound() : Ok(agent);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch agent with id {AgentId}", id);
            return NotFound();
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (id <= 0)
            return BadRequest("Id should be greater than zero");

        try
        {
            var deleted = await _agentService.DeleteAsync(id, cancellationToken);
            return deleted ? NoContent() : NotFound();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete agent with id {AgentId}", id);
            return BadRequest("Failed to delete agent");
        }
    }
}
