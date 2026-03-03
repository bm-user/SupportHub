using Microsoft.EntityFrameworkCore;
using SupportHub.Application.Abstractions.Persistence;
using SupportHub.Domain.Entities;

namespace SupportHub.Infrastructure.Persistence.Repositories;

public sealed class CommentRepository : ICommentRepository
{
    private readonly SupportHubDbContext _dbContext;

    public CommentRepository(SupportHubDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Comment?> GetByIdAsync(int commentId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Comments
            .Include(c => c.Ticket)
            .Include(c => c.Customer)
            .FirstOrDefaultAsync(c => c.Id == commentId, cancellationToken);
    }

    public async Task<Comment?> AddAsync(Comment comment, CancellationToken cancellationToken = default)
    {
        var entry = await _dbContext.Comments.AddAsync(comment, cancellationToken);
        return entry.Entity;
    }

    public Task UpdateAsync(Comment comment, CancellationToken cancellationToken = default)
    {
        _dbContext.Entry(comment).State = EntityState.Modified;
        return Task.CompletedTask;
    }

    public Task DeleteByIdAsync(int commentId, CancellationToken cancellationToken = default)
    {
        var comment = new Comment { Id = commentId };
        _dbContext.Comments.Attach(comment);
        _dbContext.Comments.Remove(comment);
        return Task.CompletedTask;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
