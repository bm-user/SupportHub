namespace SupportHub.Domain.Entities;

public class Comment
{
    public int Id { get; set; }
    public string Body { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    // FK: Ticket - Comment must belong to a ticket
    public int TicketId { get; set; }
    public Ticket Ticket { get; set; } = null!;

    // FK: Customer - Audit trail linking back to customer who owns the ticket
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
}
