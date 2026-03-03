namespace SupportHub.Domain.Entities;

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    // Navigation: Customer owns many Tickets
    public List<Ticket> Tickets { get; set; } = [];

    // Navigation: Customer → Comment One-to-Many (audit trail linking back to customer who owns the ticket)
    public List<Comment> Comments { get; set; } = [];
}