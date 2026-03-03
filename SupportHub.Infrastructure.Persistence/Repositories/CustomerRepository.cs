using Microsoft.EntityFrameworkCore;
using SupportHub.Application.Abstractions.Persistence;
using SupportHub.Domain.Entities;

namespace SupportHub.Infrastructure.Persistence.Repositories;

public sealed class CustomerRepository: ICustomerRepository
{
    private readonly SupportHubDbContext _dbContext;

    public CustomerRepository(SupportHubDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<Customer>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Customers
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<Customer?> GetByIdAsync(int customerId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == customerId, cancellationToken);
    }

    public async Task<Customer?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Email == email, cancellationToken);
    }

    public Task DeleteCustomerById(int customerId, CancellationToken cancellationToken = default)
    {
        var customer = new Customer { Id = customerId };
        _dbContext.Customers.Attach(customer);
        _dbContext.Customers.Remove(customer);

        return Task.CompletedTask;
    }

    public async Task<Customer?> AddCustomerAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        var response = await _dbContext.Customers.AddAsync(customer, cancellationToken);

        return response.Entity;
    }

    public async Task UpdateCustomerAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        _dbContext.Entry(customer).State = EntityState.Modified;

        await Task.CompletedTask;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.SaveChangesAsync(cancellationToken);
    }
}