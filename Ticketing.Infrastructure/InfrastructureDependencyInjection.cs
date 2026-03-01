using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using Ticketing.Application.Abstractions;
using Ticketing.Application.Abstractions.Repositories;
using Ticketing.Application.Abstractions.Security;
using Ticketing.Infrastructure.BackgroundServices;
using Ticketing.Infrastructure.Data;
using Ticketing.Infrastructure.Interceptors;
using Ticketing.Infrastructure.Logging;
using Ticketing.Infrastructure.Messaging;
using Ticketing.Infrastructure.Repositories;
using Ticketing.Infrastructure.Security;
using Ticketing.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

public static class InfrastructureDependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // 1. Database & Interceptors (Scoped is correct here)
        services.AddScoped<AuditLogInterceptor>();
        services.AddDbContext<TicketingDbContext>((sp, options) => {
            var interceptor = sp.GetRequiredService<AuditLogInterceptor>();
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"))
                   .AddInterceptors(interceptor);
        });

        // 2. Redis Configuration 
        // Note: Keep this if you want the logs on startup, 
        // but ensure it doesn't conflict with Program.cs registration
        var rawRedisUrl = Environment.GetEnvironmentVariable("REDIS_CONNECTION");
        string redisUrl = rawRedisUrl ?? "34.70.122.249:6379,abortConnect=false";

        if (!string.IsNullOrEmpty(rawRedisUrl) && rawRedisUrl.StartsWith("redis://"))
        {
            var uri = new Uri(rawRedisUrl);
            var password = uri.UserInfo.Contains(':') ? uri.UserInfo.Split(':').Last() : uri.UserInfo;
            redisUrl = $"{uri.Host}:{uri.Port},password={password},abortConnect=false";
        }

        // 3. Discovery & Messaging (CRITICAL: Must be Singleton for Background Services)
        services.AddSingleton<ISchemaDiscoveryService, SchemaDiscoveryService>();
        services.AddSingleton<IMessageProducer, KafkaProducerService>();
        services.AddSingleton<ILogService, KafkaLogService>();

        // 4. Security
        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();

        // 5. Repositories (Scoped is correct)
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<ITicketCategoryRepository, TicketCategoryRepository>();
        services.AddScoped<ITicketSubCategoryRepository, TicketSubCategoryRepository>();
        services.AddScoped<ITicketRepository, TicketRepository>();
        services.AddScoped<ITicketMessageRepository, TicketMessageRepository>();
        services.AddScoped<ITicketAttachmentRepository, TicketAttachmentRepository>();

        // 6. Background Services
        // These will now resolve properly because their dependencies are Singletons
        services.AddHostedService<SchemaRegistryBackgroundService>();
        services.AddHostedService<IdentitySyncConsumer>();

        return services;
    }
}