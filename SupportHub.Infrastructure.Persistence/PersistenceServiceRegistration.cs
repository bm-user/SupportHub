using System.ComponentModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SupportHub.Application.Abstractions.Persistence;
using SupportHub.Infrastructure.Persistence.Options;
using SupportHub.Infrastructure.Persistence.Repositories;

namespace SupportHub.Infrastructure.Persistence;

public static class PersistenceServiceRegistration
{
    public static IServiceCollection AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
    {
        //Bind and Validate
        services
            .AddOptions<DatabaseOptions>()
            .Bind(configuration.GetSection(DatabaseOptions.Key))
            .Validate(config => !string.IsNullOrWhiteSpace(config.ConnectionString),
                "Database: Connection string cannot be blank")
            .ValidateOnStart();


        // Register DbContext and other persistence-related services here
        services.AddDbContext<SupportHubDbContext>((sp, options) =>
        {
            var dbOptions = sp.GetRequiredService<IOptions<DatabaseOptions>>().Value;

            options.UseSqlServer(dbOptions.ConnectionString, sqlOptions =>
            {
                sqlOptions.EnableRetryOnFailure(dbOptions.MaxRetryCount);
            });
        });

        //Repository registrations
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<ITicketRepository, TicketRepository>();
        services.AddScoped<IAgentRepository, AgentRepository>();
        services.AddScoped<ICommentRepository, CommentRepository>();

        return services;
    }
}