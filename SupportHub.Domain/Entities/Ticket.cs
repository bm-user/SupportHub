using SupportHub.Domain.Enums;

namespace SupportHub.Domain.Entities;

public class Ticket
{
    public int Id { get; set; }
    public int? AssignedAgentId { get; set; }
    public TicketCategory TicketCategory { get; set; } = TicketCategory.Other;
    public TicketStatus Status { get; set; } = TicketStatus.Open;
    public TicketPriority Priority { get; set; } = TicketPriority.Medium;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAtUtc { get; set; }

    // FK: Customer
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    // FK: Agent (optional - null on initial creation)
    public Agent? AssignedAgent { get; set; }

    // Navigation
    public List<Comment> Comments { get; set; } = [];
}