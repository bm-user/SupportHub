namespace SupportHub.Application.Dtos.Customer;

public sealed record CustomerResponse
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
}

public sealed record CreateCustomerRequest
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public sealed record CreateCustomerResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public sealed record UpdateCustomerRequest
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

public sealed record UpdateCustomerResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public record AddCustomerRequest
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

public record AddCustomerResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}