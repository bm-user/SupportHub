using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using SupportHub.Application.Dtos.Customer;
using SupportHub.Application.Dtos.Ticket;
using SupportHub.Application.Exceptions;
using SupportHub.Application.Services;

namespace SupportHub.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces("application/json")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _customerService;
    private readonly ILogger<CustomersController> _logger;

    public CustomersController(ICustomerService customerService, ILogger<CustomersController> logger)
    {
        _customerService = customerService;
        _logger = logger;
    }

    [HttpGet("{id:int}", Name = "GetCustomerById")]
    public async Task<ActionResult<CustomerResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        if (id <= 0)
            return BadRequest("Id should be greater than zero");

        try
        {
            var customer = await _customerService.GetByIdAsync(id, cancellationToken);
            return customer is null ? NotFound() : Ok(customer);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch customer with id {CustomerId}", id);
            return NotFound();
        }
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CustomerResponse>>> GetAll(CancellationToken cancellationToken)
    {
        try
        {
            var customers = await _customerService.GetAllCustomersAsync(cancellationToken);

            if (customers.Count > 0)
            {
                _logger.LogInformation("Fetched {CustomerCount} customers", customers.Count);
                return Ok(customers);
            }

            return NotFound();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch customers");
            return NotFound();
        }
    }

    [HttpGet("{id:int}/tickets", Name = "GetTicketsByCustomerId")]
    public async Task<ActionResult<IEnumerable<TicketResponse>>> GetTickets(int id, CancellationToken cancellationToken)
    {
        if (id <= 0)
            return BadRequest("Id should be greater than zero");

        try
        {
            var tickets = await _customerService.GetTicketsByCustomerIdAsync(id, cancellationToken);
            return Ok(tickets);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch tickets for customer {CustomerId}", id);
            return NotFound();
        }
    }

    [HttpPost]
    public async Task<ActionResult> Create([FromBody] CreateCustomerRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var createdCustomer = await _customerService.AddCustomerAsync(request, cancellationToken);

            if (createdCustomer is { Id: > 0 })
            {
                _logger.LogInformation("Created new customer with id {CustomerId}", createdCustomer.Id);
                return CreatedAtRoute("GetCustomerById", new { id = createdCustomer.Id, version = "1.0" }, createdCustomer);
            }

            return BadRequest("Failed to create customer");
        }
        catch (DuplicateResourceException ex)
        {
            _logger.LogWarning(ex, "Duplicate email on customer creation");
            return Conflict(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create customer");
            return BadRequest("Failed to create customer");
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult> Update(int id, [FromBody] UpdateCustomerRequest request, CancellationToken cancellationToken)
    {
        if (id <= 0 || id != request.Id)
            return BadRequest("Id should be greater than zero and match the route");
        try
        {
            var updated = await _customerService.UpdateCustomer(request, cancellationToken);

            if (updated.Id > 0)
            {
                _logger.LogInformation("Updated customer with id {CustomerId}", request.Id);
                return NoContent();
            }
            return NotFound();
        }
        catch (DuplicateResourceException ex)
        {
            _logger.LogWarning(ex, "Duplicate email on customer update");
            return Conflict(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update customer with id {CustomerId}", request.Id);
            return BadRequest("Failed to update customer");
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (id <= 0)
            return BadRequest("Id should be greater than zero");
        try
        {
            await _customerService.DeleteCustomerById(id, cancellationToken);

            _logger.LogInformation("Deleted customer with id {CustomerId}", id);
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete customer with id {CustomerId}", id);
            return BadRequest("Failed to delete customer");
        }
    }
}
