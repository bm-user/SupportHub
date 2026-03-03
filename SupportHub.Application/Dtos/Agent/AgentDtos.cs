namespace SupportHub.Application.Dtos.Agent;

public sealed record AgentResponse
{
    public int Id { get; init; }
    public string DisplayName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
}

public sealed record CreateAgentRequest
{
    public string DisplayName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
