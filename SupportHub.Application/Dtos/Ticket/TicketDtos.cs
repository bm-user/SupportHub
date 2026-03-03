using SupportHub.Domain.Enums;

namespace SupportHub.Application.Dtos.Ticket;

public sealed record TicketResponse
{
    public int Id { get; init; }
    public int CustomerId { get; init; }
    public int? AssignedAgentId { get; init; }
    public TicketCategory TicketCategory { get; init; }
    public TicketStatus Status { get; init; }
    public TicketPriority Priority { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public DateTime CreatedAtUtc { get; init; }
    public DateTime? UpdatedAtUtc { get; init; }
}

public sealed record CreateTicketRequest
{
    public int CustomerId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TicketCategory TicketCategory { get; set; } = TicketCategory.Other;
}

public sealed record UpdateTicketRequest
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public sealed record TicketStatusUpdateRequest
{
    public TicketStatus Status { get; set; }
}

public sealed record TicketCategoryUpdateRequest
{
    public TicketCategory TicketCategory { get; set; }
}

public sealed record TicketPriorityUpdateRequest
{
    public TicketPriority Priority { get; set; }
}
