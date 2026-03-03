using SupportHub.Domain.Entities;

namespace SupportHub.Application.Abstractions.Persistence;

public interface ITicketRepository
{
    Task<IReadOnlyList<Ticket>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Ticket?> GetByIdAsync(int ticketId, CancellationToken cancellationToken = default);
    Task<Ticket?> GetByIdTrackedAsync(int ticketId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Ticket>> GetByCustomerIdAsync(int customerId, CancellationToken cancellationToken = default);
    Task<Ticket?> AddAsync(Ticket ticket, CancellationToken cancellationToken = default);
    Task UpdateAsync(Ticket ticket, CancellationToken cancellationToken = default);
    Task DeleteByIdAsync(int ticketId, CancellationToken cancellationToken = default);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
