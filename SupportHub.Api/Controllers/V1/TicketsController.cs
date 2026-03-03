using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using SupportHub.Application.Dtos.Ticket;
using SupportHub.Application.Services;
using SupportHub.Domain.Enums;

namespace SupportHub.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces("application/json")]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;
    private readonly ILogger<TicketsController> _logger;

    public TicketsController(ITicketService ticketService, ILogger<TicketsController> logger)
    {
        _ticketService = ticketService;
        _logger = logger;
    }

    [HttpPost]
    public async Task<ActionResult<TicketResponse>> Create([FromBody] CreateTicketRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var ticket = await _ticketService.CreateAsync(request, cancellationToken);
            if (ticket is null)
                return BadRequest("Failed to create ticket. Verify CustomerId exists and Title/Description are provided.");

            _logger.LogInformation("Created ticket with id {TicketId}", ticket.Id);
            return CreatedAtAction(nameof(GetById), new { id = ticket.Id, version = "1.0" }, ticket);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create ticket");
            return BadRequest("Failed to create ticket");
        }
    }

    [HttpGet("{id:int}", Name = "GetTicketById")]
    public async Task<ActionResult<TicketResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        if (id <= 0)
            return BadRequest("Id should be greater than zero");

        try
        {
            var ticket = await _ticketService.GetByIdAsync(id, cancellationToken);
            return ticket is null ? NotFound() : Ok(ticket);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch ticket with id {TicketId}", id);
            return NotFound();
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult> Update(int id, [FromBody] UpdateTicketRequest request, CancellationToken cancellationToken)
    {
        if (id <= 0 || id != request.Id)
            return BadRequest("Id should be greater than zero and match the route");

        try
        {
            var ticket = await _ticketService.UpdateAsync(request, cancellationToken);
            return ticket is null ? NotFound() : NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update ticket with id {TicketId}", id);
            return BadRequest("Failed to update ticket");
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (id <= 0)
            return BadRequest("Id should be greater than zero");

        try
        {
            var deleted = await _ticketService.DeleteAsync(id, cancellationToken);
            return deleted ? NoContent() : NotFound();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete ticket with id {TicketId}", id);
            return BadRequest("Failed to delete ticket");
        }
    }

    [HttpPost("{ticketId:int}/assign/{agentId:int}")]
    public async Task<ActionResult<TicketResponse>> AssignAgent(int ticketId, int agentId, CancellationToken cancellationToken)
    {
        if (ticketId <= 0 || agentId <= 0)
            return BadRequest("TicketId and AgentId should be greater than zero");

        try
        {
            var ticket = await _ticketService.AssignAgentAsync(ticketId, agentId, cancellationToken);
            return ticket is null ? BadRequest("Failed to assign agent. Ticket may be closed or agent/ticket not found.") : Ok(ticket);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to assign agent {AgentId} to ticket {TicketId}", agentId, ticketId);
            return BadRequest("Failed to assign agent");
        }
    }

    [HttpPatch("{id:int}/status")]
    public async Task<ActionResult<TicketResponse>> UpdateStatus(int id, [FromBody] TicketStatusUpdateRequest request, CancellationToken cancellationToken)
    {
        if (id <= 0)
            return BadRequest("Id should be greater than zero");

        try
        {
            var ticket = await _ticketService.UpdateStatusAsync(id, request.Status, cancellationToken);
            return ticket is null ? NotFound() : Ok(ticket);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update status for ticket {TicketId}", id);
            return BadRequest("Failed to update status");
        }
    }

    [HttpPatch("{id:int}/category")]
    public async Task<ActionResult<TicketResponse>> UpdateCategory(int id, [FromBody] TicketCategoryUpdateRequest request, CancellationToken cancellationToken)
    {
        if (id <= 0)
            return BadRequest("Id should be greater than zero");

        try
        {
            var ticket = await _ticketService.UpdateCategoryAsync(id, request.TicketCategory, cancellationToken);
            return ticket is null ? BadRequest("Cannot change category for resolved or closed ticket, or ticket not found.") : Ok(ticket);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update category for ticket {TicketId}", id);
            return BadRequest("Failed to update category");
        }
    }

    [HttpPatch("{id:int}/priority")]
    public async Task<ActionResult<TicketResponse>> UpdatePriority(int id, [FromBody] TicketPriorityUpdateRequest request, CancellationToken cancellationToken)
    {
        if (id <= 0)
            return BadRequest("Id should be greater than zero");

        try
        {
            var ticket = await _ticketService.UpdatePriorityAsync(id, request.Priority, cancellationToken);
            return ticket is null ? BadRequest("Cannot change priority for resolved or closed ticket, or ticket not found.") : Ok(ticket);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update priority for ticket {TicketId}", id);
            return BadRequest("Failed to update priority");
        }
    }
}
