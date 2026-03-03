using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using SupportHub.Application.Dtos.Comment;
using SupportHub.Application.Services;

namespace SupportHub.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces("application/json")]
public class CommentsController : ControllerBase
{
    private readonly ICommentService _commentService;
    private readonly ILogger<CommentsController> _logger;

    public CommentsController(ICommentService commentService, ILogger<CommentsController> logger)
    {
        _commentService = commentService;
        _logger = logger;
    }

    [HttpPost]
    public async Task<ActionResult<CommentResponse>> Create([FromBody] CreateCommentRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var comment = await _commentService.CreateAsync(request, cancellationToken);
            if (comment is null)
                return BadRequest("Failed to create comment. Body required, ticket must not be closed, customer must own the ticket.");

            _logger.LogInformation("Created comment with id {CommentId}", comment.Id);
            return CreatedAtAction(nameof(GetById), new { id = comment.Id, version = "1.0" }, comment);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create comment");
            return BadRequest("Failed to create comment");
        }
    }

    [HttpGet("{id:int}", Name = "GetCommentById")]
    public async Task<ActionResult<CommentResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        if (id <= 0)
            return BadRequest("Id should be greater than zero");

        try
        {
            var comment = await _commentService.GetByIdAsync(id, cancellationToken);
            return comment is null ? NotFound() : Ok(comment);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch comment with id {CommentId}", id);
            return NotFound();
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult> Update(int id, [FromBody] UpdateCommentRequest request, CancellationToken cancellationToken)
    {
        if (id <= 0 || id != request.Id)
            return BadRequest("Id should be greater than zero and match the route");

        try
        {
            var comment = await _commentService.UpdateAsync(request, cancellationToken);
            return comment is null ? NotFound() : NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update comment with id {CommentId}", id);
            return BadRequest("Failed to update comment");
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (id <= 0)
            return BadRequest("Id should be greater than zero");

        try
        {
            var deleted = await _commentService.DeleteAsync(id, cancellationToken);
            return deleted ? NoContent() : NotFound();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete comment with id {CommentId}", id);
            return BadRequest("Failed to delete comment");
        }
    }
}
