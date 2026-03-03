namespace SupportHub.Application.Dtos.Comment;

public sealed record CommentResponse
{
    public int Id { get; init; }
    public int TicketId { get; init; }
    public int CustomerId { get; init; }
    public string Body { get; init; } = string.Empty;
    public DateTime CreatedAtUtc { get; init; }
}

public sealed record CreateCommentRequest
{
    public int TicketId { get; set; }
    public int CustomerId { get; set; }
    public string Body { get; set; } = string.Empty;
}

public sealed record UpdateCommentRequest
{
    public int Id { get; set; }
    public string Body { get; set; } = string.Empty;
}
