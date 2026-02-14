using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Ticketing.Application.Abstractions;
using Ticketing.Application.Abstractions.Repositories;
using Ticketing.Application.Abstractions.Security;
using Ticketing.Infrastructure.Data;
using Ticketing.Infrastructure.Interceptors;
using Ticketing.Infrastructure.Logging;
using Ticketing.Infrastructure.Messaging;
using Ticketing.Infrastructure.Repositories;
using Ticketing.Infrastructure.Security;


namespace Ticketing.Infrastructure;

public static class InfrastructureDependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // 1. Register the interceptor class
        services.AddScoped<AuditLogInterceptor>();

        // 2. Attach it to the DbContext
        services.AddDbContext<TicketingDbContext>((sp, options) => {
            var interceptor = sp.GetRequiredService<AuditLogInterceptor>();
            options.UseNpgsql(configuration.GetConnectionString("TicketingDb"))
                   .AddInterceptors(interceptor); // This is the key line!
        });
        services.AddHostedService<IdentitySyncConsumer>();
        // DbContext & repositories will go here later
        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();

        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<ITicketCategoryRepository, TicketCategoryRepository>();
        services.AddScoped<ITicketSubCategoryRepository, TicketSubCategoryRepository>();
        services.AddScoped<ITicketRepository, TicketRepository>();
        services.AddScoped<ITicketMessageRepository, TicketMessageRepository>();
        services.AddScoped<ITicketAttachmentRepository, TicketAttachmentRepository>();
        services.AddSingleton<IMessageProducer, KafkaProducerService>();
        services.AddSingleton<ILogService, KafkaLogService>();
        return services;
    }
}
