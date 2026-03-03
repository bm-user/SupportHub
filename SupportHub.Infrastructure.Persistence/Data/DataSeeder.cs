using Microsoft.EntityFrameworkCore;
using SupportHub.Domain.Entities;
using SupportHub.Domain.Enums;

namespace SupportHub.Infrastructure.Persistence.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(SupportHubDbContext context, CancellationToken cancellationToken = default)
    {
        if (await context.Customers.AnyAsync(cancellationToken))
            return;

        var customer1 = new Customer { Name = "Alice Johnson", Email = "alice.johnson@example.com" };
        var customer2 = new Customer { Name = "Bob Smith", Email = "bob.smith@example.com" };
        var customer3 = new Customer { Name = "Carol Williams", Email = "carol.williams@example.com" };
        var customer4 = new Customer { Name = "David Brown", Email = "david.brown@example.com" };
        var customer5 = new Customer { Name = "Eva Martinez", Email = "eva.martinez@example.com" };

        await context.Customers.AddRangeAsync([customer1, customer2, customer3, customer4, customer5], cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        var agent1 = new Agent { DisplayName = "Support Agent Mike", Email = "mike.support@supporthub.com" };
        var agent2 = new Agent { DisplayName = "Support Agent Sarah", Email = "sarah.support@supporthub.com" };
        var agent3 = new Agent { DisplayName = "Support Agent Tom", Email = "tom.support@supporthub.com" };
        var agent4 = new Agent { DisplayName = "Support Agent Lisa", Email = "lisa.support@supporthub.com" };
        var agent5 = new Agent { DisplayName = "Support Agent James", Email = "james.support@supporthub.com" };

        await context.Agents.AddRangeAsync([agent1, agent2, agent3, agent4, agent5], cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        var ticket1 = new Ticket
        {
            CustomerId = customer1.Id,
            AssignedAgentId = agent1.Id,
            Title = "Billing discrepancy on last invoice",
            Description = "The amount charged does not match my subscription plan. Please review.",
            TicketCategory = TicketCategory.Billing,
            Status = TicketStatus.InProgress,
            Priority = TicketPriority.Medium
        };
        var ticket2 = new Ticket
        {
            CustomerId = customer1.Id,
            AssignedAgentId = null,
            Title = "Feature request: Dark mode",
            Description = "Would love to have a dark mode option in the dashboard.",
            TicketCategory = TicketCategory.FeatureRequest,
            Status = TicketStatus.Open,
            Priority = TicketPriority.Low
        };
        var ticket3 = new Ticket
        {
            CustomerId = customer2.Id,
            AssignedAgentId = agent2.Id,
            Title = "Application is very slow",
            Description = "The app takes over 30 seconds to load. This started last week.",
            TicketCategory = TicketCategory.Performance,
            Status = TicketStatus.WaitingOnCustomer,
            Priority = TicketPriority.High
        };
        var ticket4 = new Ticket
        {
            CustomerId = customer3.Id,
            AssignedAgentId = agent3.Id,
            Title = "Cannot access login page",
            Description = "Getting 404 error when trying to access the login URL.",
            TicketCategory = TicketCategory.Access,
            Status = TicketStatus.Open,
            Priority = TicketPriority.Critical
        };
        var ticket5 = new Ticket
        {
            CustomerId = customer4.Id,
            AssignedAgentId = agent4.Id,
            Title = "Bug: Form validation fails",
            Description = "The contact form submits even when required fields are empty.",
            TicketCategory = TicketCategory.Bug,
            Status = TicketStatus.InProgress,
            Priority = TicketPriority.Medium
        };

        await context.Tickets.AddRangeAsync([ticket1, ticket2, ticket3, ticket4, ticket5], cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        var comments = new[]
        {
            new Comment { TicketId = ticket1.Id, CustomerId = customer1.Id, Body = "I've attached my invoice for reference." },
            new Comment { TicketId = ticket1.Id, CustomerId = customer1.Id, Body = "Thank you for looking into this." },
            new Comment { TicketId = ticket3.Id, CustomerId = customer2.Id, Body = "I'm using Chrome on Windows 11. Let me know if you need more details." },
            new Comment { TicketId = ticket4.Id, CustomerId = customer3.Id, Body = "I've tried clearing cache but the issue persists." },
            new Comment { TicketId = ticket5.Id, CustomerId = customer4.Id, Body = "This happens on both desktop and mobile browsers." }
        };

        await context.Comments.AddRangeAsync(comments, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }
}
