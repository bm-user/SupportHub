namespace SupportHub.Domain.Entities;

public class Agent
{
    public int Id { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    // Navigation: Agent can be assigned to many Tickets
    public List<Ticket> AssignedTickets { get; set; } = [];
}
