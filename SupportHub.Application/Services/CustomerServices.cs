using Microsoft.Extensions.Logging;
using SupportHub.Application.Abstractions.Persistence;
using SupportHub.Application.Dtos.Customer;
using SupportHub.Application.Dtos.Ticket;
using SupportHub.Application.Exceptions;
using SupportHub.Domain.Entities;

namespace SupportHub.Application.Services;

public interface ICustomerService
{
    Task<CustomerResponse?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<List<CustomerResponse>> GetAllCustomersAsync(CancellationToken cancellationToken);

    Task<List<TicketResponse>> GetTicketsByCustomerIdAsync(int customerId, CancellationToken cancellationToken);

    Task DeleteCustomerById(int customerId, CancellationToken cancellationToken);

    Task<CreateCustomerResponse?> AddCustomerAsync(CreateCustomerRequest createRequest, CancellationToken cancellationToken);

    Task<UpdateCustomerResponse> UpdateCustomer(UpdateCustomerRequest updateRequest, CancellationToken cancellationToken);
}

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _customerRepository;
    private readonly ITicketRepository _ticketRepository;
    private readonly ILogger<CustomerService> _logger;

    public CustomerService(
        ICustomerRepository customerRepository,
        ITicketRepository ticketRepository,
        ILogger<CustomerService> logger)
    {
        _customerRepository = customerRepository;
        _ticketRepository = ticketRepository;
        _logger = logger;
    }

    public async Task<CustomerResponse?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        if (id <= 0)
            return null;

        var customer = await _customerRepository.GetByIdAsync(id, cancellationToken);

        if (customer is null)
        {
            _logger.LogWarning("Customer with id {CustomerId} not found.", id);
            return null;
        }

        return new CustomerResponse
        {
            Id = customer.Id,
            Name = customer.Name,
            Email = customer.Email
        };
    }

    public async Task<List<CustomerResponse>> GetAllCustomersAsync(CancellationToken cancellationToken)
    {
        var customers = await _customerRepository.GetAllAsync(cancellationToken);

        if (customers.Count == 0)
        {
            _logger.LogInformation("No customers found in the repository.");
            return Enumerable.Empty<CustomerResponse>().ToList();
        }

        var customerResponses = customers.Select(customer => new CustomerResponse
        {
            Id = customer.Id,
            Name = customer.Name,
            Email = customer.Email
        }).ToList();

        return customerResponses;
    }

    public async Task<List<TicketResponse>> GetTicketsByCustomerIdAsync(int customerId, CancellationToken cancellationToken)
    {
        if (customerId <= 0) return [];

        var customer = await _customerRepository.GetByIdAsync(customerId, cancellationToken);
        if (customer is null)
        {
            _logger.LogWarning("Customer with id {CustomerId} not found", customerId);
            return [];
        }

        var tickets = await _ticketRepository.GetByCustomerIdAsync(customerId, cancellationToken);
        return tickets.Select(t => new TicketResponse
        {
            Id = t.Id,
            CustomerId = t.CustomerId,
            AssignedAgentId = t.AssignedAgentId,
            TicketCategory = t.TicketCategory,
            Status = t.Status,
            Priority = t.Priority,
            Title = t.Title,
            Description = t.Description,
            CreatedAtUtc = t.CreatedAtUtc,
            UpdatedAtUtc = t.UpdatedAtUtc
        }).ToList();
    }

    public Task DeleteCustomerById(int customerId, CancellationToken cancellationToken)
    {
        if (customerId <= 0)
        {
            _logger.LogWarning("Invalid customer ID: {CustomerId}", customerId);
            return Task.CompletedTask;
        }

        _logger.LogInformation("Deleting customer with ID {CustomerId}", customerId);

        _customerRepository.DeleteCustomerById(customerId, cancellationToken);

        return _customerRepository.SaveChangesAsync(cancellationToken);
    }

    public async Task<CreateCustomerResponse?> AddCustomerAsync(CreateCustomerRequest createRequest, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(createRequest.Name) || string.IsNullOrWhiteSpace(createRequest.Email))
        {
            _logger.LogWarning("Customer creation failed: Name and Email are required");
            return null;
        }

        var existing = await _customerRepository.GetByEmailAsync(createRequest.Email.Trim(), cancellationToken);
        if (existing is not null)
        {
            _logger.LogWarning("Customer creation failed: Email {Email} already exists", createRequest.Email);
            throw new DuplicateResourceException($"Email '{createRequest.Email}' already exists.");
        }

        var newCustomer = new Customer()
        {
            Name = createRequest.Name,
            Email = createRequest.Email,
            CreatedAtUtc = createRequest.CreatedAtUtc
        };

        var createdCustomer = await _customerRepository.AddCustomerAsync(newCustomer, cancellationToken);

        if (createdCustomer != null)
        {
            var result = await _customerRepository.SaveChangesAsync(cancellationToken);

            if (result > 0)
            {
                _logger.LogInformation("Added new customer with ID {CustomerId}", newCustomer.Id);

                return new CreateCustomerResponse
                {
                    Id = createdCustomer.Id,
                    Name = createdCustomer.Name
                };
            }

            _logger.LogError("Failed to save new customer to the repository.");
        }

        return new CreateCustomerResponse()
        {
            Name = string.Empty,
            Id = 0
        };
    }

    public async Task<UpdateCustomerResponse> UpdateCustomer(UpdateCustomerRequest updateRequest, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(updateRequest.Name) || string.IsNullOrWhiteSpace(updateRequest.Email))
        {
            _logger.LogWarning("Customer update failed: Name and Email are required");
            return new UpdateCustomerResponse { Id = 0, Name = string.Empty };
        }

        var existingByEmail = await _customerRepository.GetByEmailAsync(updateRequest.Email.Trim(), cancellationToken);
        if (existingByEmail is not null && existingByEmail.Id != updateRequest.Id)
        {
            _logger.LogWarning("Customer update failed: Email {Email} already exists for another customer", updateRequest.Email);
            throw new DuplicateResourceException($"Email '{updateRequest.Email}' already exists.");
        }

        var existingCustomer = await _customerRepository.GetByIdAsync(updateRequest.Id, cancellationToken);

        if (existingCustomer == null)
        {
            _logger.LogWarning("Customer with ID {CustomerId} not found for update.", updateRequest.Id);
            return new UpdateCustomerResponse()
            {
                Id = 0,
                Name = string.Empty
            };
        }

        // Update the customer details
        existingCustomer.Name = updateRequest.Name;
        existingCustomer.Email = updateRequest.Email;

        await _customerRepository.UpdateCustomerAsync(existingCustomer, cancellationToken);

        var result = await _customerRepository.SaveChangesAsync(cancellationToken);

        if (result > 0)
        {
            _logger.LogInformation("Updated customer with ID {CustomerId}", existingCustomer.Id);
            return new UpdateCustomerResponse
            {
                Id = existingCustomer.Id,
                Name = existingCustomer.Name
            };
        }

        _logger.LogWarning("Customer with ID {CustomerId} not found for update.", updateRequest.Id);

        return new UpdateCustomerResponse()
        {
            Id = 0,
            Name = string.Empty
        };
    }
}