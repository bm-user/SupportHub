using Microsoft.Extensions.Logging;
using SupportHub.Application.Abstractions.Persistence;
using SupportHub.Application.Dtos.Agent;
using SupportHub.Application.Exceptions;
using SupportHub.Domain.Entities;

namespace SupportHub.Application.Services;

public interface IAgentService
{
    Task<AgentResponse?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<List<AgentResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<AgentResponse?> CreateAsync(CreateAgentRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}

public class AgentService : IAgentService
{
    private readonly IAgentRepository _agentRepository;
    private readonly ILogger<AgentService> _logger;

    public AgentService(IAgentRepository agentRepository, ILogger<AgentService> logger)
    {
        _agentRepository = agentRepository;
        _logger = logger;
    }

    public async Task<AgentResponse?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        if (id <= 0) return null;
        var agent = await _agentRepository.GetByIdAsync(id, cancellationToken);
        return agent is null ? null : MapToResponse(agent);
    }

    public async Task<List<AgentResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var agents = await _agentRepository.GetAllAsync(cancellationToken);
        return agents.Select(MapToResponse).ToList();
    }

    public async Task<AgentResponse?> CreateAsync(CreateAgentRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.DisplayName) || string.IsNullOrWhiteSpace(request.Email))
        {
            _logger.LogWarning("Agent creation failed: DisplayName and Email are required");
            return null;
        }

        var existing = await _agentRepository.GetByEmailAsync(request.Email.Trim(), cancellationToken);
        if (existing is not null)
        {
            _logger.LogWarning("Agent creation failed: Email {Email} already exists", request.Email);
            throw new DuplicateResourceException($"Email '{request.Email}' already exists.");
        }

        var agent = new Agent
        {
            DisplayName = request.DisplayName.Trim(),
            Email = request.Email.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        var created = await _agentRepository.AddAsync(agent, cancellationToken);
        if (created is null) return null;

        var result = await _agentRepository.SaveChangesAsync(cancellationToken);
        if (result <= 0) return null;

        _logger.LogInformation("Created agent with id {AgentId}", created.Id);
        return MapToResponse(created);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var agent = await _agentRepository.GetByIdAsync(id, cancellationToken);
        if (agent is null)
        {
            _logger.LogWarning("Agent with id {AgentId} not found for delete", id);
            return false;
        }

        await _agentRepository.DeleteByIdAsync(id, cancellationToken);
        var result = await _agentRepository.SaveChangesAsync(cancellationToken);
        if (result <= 0) return false;

        _logger.LogInformation("Deleted agent with id {AgentId}", id);
        return true;
    }

    private static AgentResponse MapToResponse(Agent agent) => new()
    {
        Id = agent.Id,
        DisplayName = agent.DisplayName,
        Email = agent.Email
    };
}
