using Microsoft.EntityFrameworkCore;
using SupportHub.Application.Abstractions.Persistence;
using SupportHub.Domain.Entities;

namespace SupportHub.Infrastructure.Persistence.Repositories;

public sealed class AgentRepository : IAgentRepository
{
    private readonly SupportHubDbContext _dbContext;

    public AgentRepository(SupportHubDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<Agent>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Agents
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<Agent?> GetByIdAsync(int agentId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Agents
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == agentId, cancellationToken);
    }

    public async Task<Agent?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Agents
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Email == email, cancellationToken);
    }

    public async Task<Agent?> AddAsync(Agent agent, CancellationToken cancellationToken = default)
    {
        var entry = await _dbContext.Agents.AddAsync(agent, cancellationToken);
        return entry.Entity;
    }

    public Task DeleteByIdAsync(int agentId, CancellationToken cancellationToken = default)
    {
        var agent = new Agent { Id = agentId };
        _dbContext.Agents.Attach(agent);
        _dbContext.Agents.Remove(agent);
        return Task.CompletedTask;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
