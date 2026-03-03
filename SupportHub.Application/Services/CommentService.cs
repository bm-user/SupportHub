using Microsoft.Extensions.Logging;
using SupportHub.Application.Abstractions.Persistence;
using SupportHub.Application.Dtos.Comment;
using SupportHub.Domain.Entities;
using SupportHub.Domain.Enums;

namespace SupportHub.Application.Services;

public interface ICommentService
{
    Task<CommentResponse?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<CommentResponse?> CreateAsync(CreateCommentRequest request, CancellationToken cancellationToken);
    Task<CommentResponse?> UpdateAsync(UpdateCommentRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}

public class CommentService : ICommentService
{
    private readonly ICommentRepository _commentRepository;
    private readonly ITicketRepository _ticketRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly ILogger<CommentService> _logger;

    public CommentService(
        ICommentRepository commentRepository,
        ITicketRepository ticketRepository,
        ICustomerRepository customerRepository,
        ILogger<CommentService> logger)
    {
        _commentRepository = commentRepository;
        _ticketRepository = ticketRepository;
        _customerRepository = customerRepository;
        _logger = logger;
    }

    public async Task<CommentResponse?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        if (id <= 0) return null;
        var comment = await _commentRepository.GetByIdAsync(id, cancellationToken);
        return comment is null ? null : MapToResponse(comment);
    }

    public async Task<CommentResponse?> CreateAsync(CreateCommentRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Body))
        {
            _logger.LogWarning("Comment creation failed: Body cannot be empty");
            return null;
        }

        var ticket = await _ticketRepository.GetByIdTrackedAsync(request.TicketId, cancellationToken);
        if (ticket is null)
        {
            _logger.LogWarning("Comment creation failed: Ticket with id {TicketId} not found", request.TicketId);
            return null;
        }

        if (ticket.Status == TicketStatus.Closed)
        {
            _logger.LogWarning("Cannot add comment to closed ticket {TicketId}", request.TicketId);
            return null;
        }

        if (ticket.CustomerId != request.CustomerId)
        {
            _logger.LogWarning("Customer {CustomerId} can only comment on their own tickets. Ticket {TicketId} belongs to customer {TicketCustomerId}",
                request.CustomerId, request.TicketId, ticket.CustomerId);
            return null;
        }

        var customer = await _customerRepository.GetByIdAsync(request.CustomerId, cancellationToken);
        if (customer is null)
        {
            _logger.LogWarning("Comment creation failed: Customer with id {CustomerId} not found", request.CustomerId);
            return null;
        }

        var comment = new Comment
        {
            TicketId = request.TicketId,
            CustomerId = request.CustomerId,
            Body = request.Body.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        var created = await _commentRepository.AddAsync(comment, cancellationToken);
        if (created is null) return null;

        ticket.UpdatedAtUtc = DateTime.UtcNow;
        await _ticketRepository.UpdateAsync(ticket, cancellationToken);

        var result = await _commentRepository.SaveChangesAsync(cancellationToken);
        if (result <= 0) return null;

        _logger.LogInformation("Created comment with id {CommentId} on ticket {TicketId}", created.Id, request.TicketId);
        return MapToResponse(created);
    }

    public async Task<CommentResponse?> UpdateAsync(UpdateCommentRequest request, CancellationToken cancellationToken)
    {
        var comment = await _commentRepository.GetByIdAsync(request.Id, cancellationToken);
        if (comment is null)
        {
            _logger.LogWarning("Comment with id {CommentId} not found for update", request.Id);
            return null;
        }

        if (string.IsNullOrWhiteSpace(request.Body))
        {
            _logger.LogWarning("Comment update failed: Body cannot be empty");
            return null;
        }

        var ticket = await _ticketRepository.GetByIdTrackedAsync(comment.TicketId, cancellationToken);
        if (ticket is null) return null;

        comment.Body = request.Body.Trim();
        ticket.UpdatedAtUtc = DateTime.UtcNow;

        await _commentRepository.UpdateAsync(comment, cancellationToken);
        var result = await _commentRepository.SaveChangesAsync(cancellationToken);
        if (result <= 0) return null;

        _logger.LogInformation("Updated comment with id {CommentId}", request.Id);
        return MapToResponse(comment);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var comment = await _commentRepository.GetByIdAsync(id, cancellationToken);
        if (comment is null)
        {
            _logger.LogWarning("Comment with id {CommentId} not found for delete", id);
            return false;
        }

        await _commentRepository.DeleteByIdAsync(id, cancellationToken);
        var result = await _commentRepository.SaveChangesAsync(cancellationToken);
        if (result <= 0) return false;

        _logger.LogInformation("Deleted comment with id {CommentId}", id);
        return true;
    }

    private static CommentResponse MapToResponse(Comment comment) => new()
    {
        Id = comment.Id,
        TicketId = comment.TicketId,
        CustomerId = comment.CustomerId,
        Body = comment.Body,
        CreatedAtUtc = comment.CreatedAtUtc
    };
}
