using Microsoft.EntityFrameworkCore;
using SupportHub.Application.Abstractions.Persistence;
using SupportHub.Domain.Entities;

namespace SupportHub.Infrastructure.Persistence.Repositories;

public sealed class TicketRepository : ITicketRepository
{
    private readonly SupportHubDbContext _dbContext;

    public TicketRepository(SupportHubDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<Ticket>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Tickets
            .Include(t => t.Customer)
            .Include(t => t.AssignedAgent)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<Ticket?> GetByIdAsync(int ticketId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Tickets
            .Include(t => t.Customer)
            .Include(t => t.AssignedAgent)
            .Include(t => t.Comments)
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == ticketId, cancellationToken);
    }

    public async Task<Ticket?> GetByIdTrackedAsync(int ticketId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Tickets
            .Include(t => t.Customer)
            .Include(t => t.AssignedAgent)
            .FirstOrDefaultAsync(t => t.Id == ticketId, cancellationToken);
    }

    public async Task<IReadOnlyList<Ticket>> GetByCustomerIdAsync(int customerId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Tickets
            .Include(t => t.AssignedAgent)
            .AsNoTracking()
            .Where(t => t.CustomerId == customerId)
            .ToListAsync(cancellationToken);
    }

    public async Task<Ticket?> AddAsync(Ticket ticket, CancellationToken cancellationToken = default)
    {
        var entry = await _dbContext.Tickets.AddAsync(ticket, cancellationToken);
        return entry.Entity;
    }

    public Task UpdateAsync(Ticket ticket, CancellationToken cancellationToken = default)
    {
        _dbContext.Entry(ticket).State = EntityState.Modified;
        return Task.CompletedTask;
    }

    public Task DeleteByIdAsync(int ticketId, CancellationToken cancellationToken = default)
    {
        var ticket = new Ticket { Id = ticketId };
        _dbContext.Tickets.Attach(ticket);
        _dbContext.Tickets.Remove(ticket);
        return Task.CompletedTask;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
