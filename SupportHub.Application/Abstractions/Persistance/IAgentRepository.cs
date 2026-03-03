using SupportHub.Domain.Entities;

namespace SupportHub.Application.Abstractions.Persistence;

public interface IAgentRepository
{
    Task<IReadOnlyList<Agent>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Agent?> GetByIdAsync(int agentId, CancellationToken cancellationToken = default);
    Task<Agent?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<Agent?> AddAsync(Agent agent, CancellationToken cancellationToken = default);
    Task DeleteByIdAsync(int agentId, CancellationToken cancellationToken = default);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
