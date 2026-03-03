using SupportHub.Domain.Entities;

namespace SupportHub.Application.Abstractions.Persistence;

public interface ICustomerRepository
{
    //GetAll
    Task<IReadOnlyList<Customer>> GetAllAsync(CancellationToken cancellationToken = default);

    //GetById
    Task<Customer?> GetByIdAsync(int customerId, CancellationToken cancellationToken = default);

    Task<Customer?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

    //Delete
    Task DeleteCustomerById(int customerId, CancellationToken cancellationToken = default);

    //Add
    Task<Customer?> AddCustomerAsync(Customer customer, CancellationToken cancellationToken = default);

    //Update
    Task UpdateCustomerAsync(Customer customer, CancellationToken cancellationToken = default);

    //SaveChanges
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}