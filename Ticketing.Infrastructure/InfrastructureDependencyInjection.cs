using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Ticketing.Application.Abstractions.Repositories;
using Ticketing.Application.Abstractions.Security;
using Ticketing.Infrastructure.Data;
using Ticketing.Infrastructure.Repositories;
using Ticketing.Infrastructure.Security;


namespace Ticketing.Infrastructure;

public static class InfrastructureDependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<TicketingDbContext>(options =>
           options.UseSqlServer(
               configuration.GetConnectionString("TicketingDb")));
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
        return services;
    }
}
