using Microsoft.Extensions.Logging;
using SupportHub.Application.Abstractions.Persistence;
using SupportHub.Application.Dtos.Ticket;
using SupportHub.Domain.Entities;
using SupportHub.Domain.Enums;

namespace SupportHub.Application.Services;

public interface ITicketService
{
    Task<TicketResponse?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<List<TicketResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<TicketResponse?> CreateAsync(CreateTicketRequest request, CancellationToken cancellationToken);
    Task<TicketResponse?> UpdateAsync(UpdateTicketRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
    Task<TicketResponse?> AssignAgentAsync(int ticketId, int agentId, CancellationToken cancellationToken);
    Task<TicketResponse?> UpdateStatusAsync(int ticketId, TicketStatus status, CancellationToken cancellationToken);
    Task<TicketResponse?> UpdateCategoryAsync(int ticketId, TicketCategory category, CancellationToken cancellationToken);
    Task<TicketResponse?> UpdatePriorityAsync(int ticketId, TicketPriority priority, CancellationToken cancellationToken);
}

public class TicketService : ITicketService
{
    private readonly ITicketRepository _ticketRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IAgentRepository _agentRepository;
    private readonly ILogger<TicketService> _logger;

    public TicketService(
        ITicketRepository ticketRepository,
        ICustomerRepository customerRepository,
        IAgentRepository agentRepository,
        ILogger<TicketService> logger)
    {
        _ticketRepository = ticketRepository;
        _customerRepository = customerRepository;
        _agentRepository = agentRepository;
        _logger = logger;
    }

    public async Task<TicketResponse?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        if (id <= 0) return null;
        var ticket = await _ticketRepository.GetByIdAsync(id, cancellationToken);
        return ticket is null ? null : MapToResponse(ticket);
    }

    public async Task<List<TicketResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var tickets = await _ticketRepository.GetAllAsync(cancellationToken);
        return tickets.Select(MapToResponse).ToList();
    }

    public async Task<TicketResponse?> CreateAsync(CreateTicketRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Description))
        {
            _logger.LogWarning("Ticket creation failed: Title and Description are required");
            return null;
        }

        var customer = await _customerRepository.GetByIdAsync(request.CustomerId, cancellationToken);
        if (customer is null)
        {
            _logger.LogWarning("Ticket creation failed: Customer with id {CustomerId} not found", request.CustomerId);
            return null;
        }

        var ticket = new Ticket
        {
            CustomerId = request.CustomerId,
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            TicketCategory = request.TicketCategory,
            Status = TicketStatus.Open,
            Priority = TicketPriority.Medium,
            CreatedAtUtc = DateTime.UtcNow
        };

        var created = await _ticketRepository.AddAsync(ticket, cancellationToken);
        if (created is null) return null;

        var result = await _ticketRepository.SaveChangesAsync(cancellationToken);
        if (result <= 0) return null;

        _logger.LogInformation("Created ticket with id {TicketId}", created.Id);
        return MapToResponse(created);
    }

    public async Task<TicketResponse?> UpdateAsync(UpdateTicketRequest request, CancellationToken cancellationToken)
    {
        var ticket = await _ticketRepository.GetByIdTrackedAsync(request.Id, cancellationToken);
        if (ticket is null)
        {
            _logger.LogWarning("Ticket with id {TicketId} not found for update", request.Id);
            return null;
        }

        if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Description))
        {
            _logger.LogWarning("Ticket update failed: Title and Description are required");
            return null;
        }

        ticket.Title = request.Title.Trim();
        ticket.Description = request.Description.Trim();
        ticket.UpdatedAtUtc = DateTime.UtcNow;

        await _ticketRepository.UpdateAsync(ticket, cancellationToken);
        var result = await _ticketRepository.SaveChangesAsync(cancellationToken);
        if (result <= 0) return null;

        _logger.LogInformation("Updated ticket with id {TicketId}", request.Id);
        return MapToResponse(ticket);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var ticket = await _ticketRepository.GetByIdAsync(id, cancellationToken);
        if (ticket is null)
        {
            _logger.LogWarning("Ticket with id {TicketId} not found for delete", id);
            return false;
        }

        await _ticketRepository.DeleteByIdAsync(id, cancellationToken);
        var result = await _ticketRepository.SaveChangesAsync(cancellationToken);
        if (result <= 0) return false;

        _logger.LogInformation("Deleted ticket with id {TicketId}", id);
        return true;
    }

    public async Task<TicketResponse?> AssignAgentAsync(int ticketId, int agentId, CancellationToken cancellationToken)
    {
        var ticket = await _ticketRepository.GetByIdTrackedAsync(ticketId, cancellationToken);
        if (ticket is null)
        {
            _logger.LogWarning("Ticket with id {TicketId} not found", ticketId);
            return null;
        }

        if (ticket.Status == TicketStatus.Closed)
        {
            _logger.LogWarning("Cannot assign agent to closed ticket {TicketId}", ticketId);
            return null;
        }

        var agent = await _agentRepository.GetByIdAsync(agentId, cancellationToken);
        if (agent is null)
        {
            _logger.LogWarning("Agent with id {AgentId} not found", agentId);
            return null;
        }

        ticket.AssignedAgentId = agentId;
        ticket.UpdatedAtUtc = DateTime.UtcNow;

        await _ticketRepository.UpdateAsync(ticket, cancellationToken);
        var result = await _ticketRepository.SaveChangesAsync(cancellationToken);
        if (result <= 0) return null;

        _logger.LogInformation("Assigned agent {AgentId} to ticket {TicketId}", agentId, ticketId);
        return MapToResponse(ticket);
    }

    public async Task<TicketResponse?> UpdateStatusAsync(int ticketId, TicketStatus status, CancellationToken cancellationToken)
    {
        var ticket = await _ticketRepository.GetByIdTrackedAsync(ticketId, cancellationToken);
        if (ticket is null)
        {
            _logger.LogWarning("Ticket with id {TicketId} not found", ticketId);
            return null;
        }

        ticket.Status = status;
        ticket.UpdatedAtUtc = DateTime.UtcNow;

        await _ticketRepository.UpdateAsync(ticket, cancellationToken);
        var result = await _ticketRepository.SaveChangesAsync(cancellationToken);
        if (result <= 0) return null;

        _logger.LogInformation("Updated ticket {TicketId} status to {Status}", ticketId, status);
        return MapToResponse(ticket);
    }

    public async Task<TicketResponse?> UpdateCategoryAsync(int ticketId, TicketCategory category, CancellationToken cancellationToken)
    {
        var ticket = await _ticketRepository.GetByIdTrackedAsync(ticketId, cancellationToken);
        if (ticket is null)
        {
            _logger.LogWarning("Ticket with id {TicketId} not found", ticketId);
            return null;
        }

        if (ticket.Status is TicketStatus.Resolved or TicketStatus.Closed)
        {
            _logger.LogWarning("Cannot change category for resolved or closed ticket {TicketId}", ticketId);
            return null;
        }

        ticket.TicketCategory = category;
        ticket.UpdatedAtUtc = DateTime.UtcNow;

        await _ticketRepository.UpdateAsync(ticket, cancellationToken);
        var result = await _ticketRepository.SaveChangesAsync(cancellationToken);
        if (result <= 0) return null;

        _logger.LogInformation("Updated ticket {TicketId} category to {Category}", ticketId, category);
        return MapToResponse(ticket);
    }

    public async Task<TicketResponse?> UpdatePriorityAsync(int ticketId, TicketPriority priority, CancellationToken cancellationToken)
    {
        var ticket = await _ticketRepository.GetByIdTrackedAsync(ticketId, cancellationToken);
        if (ticket is null)
        {
            _logger.LogWarning("Ticket with id {TicketId} not found", ticketId);
            return null;
        }

        if (ticket.Status is TicketStatus.Resolved or TicketStatus.Closed)
        {
            _logger.LogWarning("Cannot change priority for resolved or closed ticket {TicketId}", ticketId);
            return null;
        }

        ticket.Priority = priority;
        ticket.UpdatedAtUtc = DateTime.UtcNow;

        await _ticketRepository.UpdateAsync(ticket, cancellationToken);
        var result = await _ticketRepository.SaveChangesAsync(cancellationToken);
        if (result <= 0) return null;

        _logger.LogInformation("Updated ticket {TicketId} priority to {Priority}", ticketId, priority);
        return MapToResponse(ticket);
    }

    private static TicketResponse MapToResponse(Ticket ticket) => new()
    {
        Id = ticket.Id,
        CustomerId = ticket.CustomerId,
        AssignedAgentId = ticket.AssignedAgentId,
        TicketCategory = ticket.TicketCategory,
        Status = ticket.Status,
        Priority = ticket.Priority,
        Title = ticket.Title,
        Description = ticket.Description,
        CreatedAtUtc = ticket.CreatedAtUtc,
        UpdatedAtUtc = ticket.UpdatedAtUtc
    };
}
