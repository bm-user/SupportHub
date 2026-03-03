namespace SupportHub.Infrastructure.Persistence.Options;

public sealed class DatabaseOptions
{
    public const string Key = "DatabaseOptions";
    public string ConnectionString { get; set; } = string.Empty;

    //Any other properties would go here, e.g., for retry logic, command timeout, etc.
    public int MaxRetryCount { get; set; }
}