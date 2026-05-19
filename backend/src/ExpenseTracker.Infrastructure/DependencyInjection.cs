using ExpenseTracker.Domain.Entities;
using ExpenseTracker.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ExpenseTracker.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection") 
            ?? Environment.GetEnvironmentVariable("DATABASE_URL");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Startup failed: Database connection string is missing. Please set DATABASE_URL in the environment or DefaultConnection in appsettings.");
        }

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(connectionString));

        // Configure Identity
        services.AddIdentity<User, IdentityRole<Guid>>(options =>
        {
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = true;
            options.Password.RequiredLength = 8;
            options.User.RequireUniqueEmail = true;
        })
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddDefaultTokenProviders();

        // Register repositories and infrastructure services
        services.AddScoped<ExpenseTracker.Application.Interfaces.ITokenService, ExpenseTracker.Infrastructure.Services.TokenService>();
        services.AddScoped<ExpenseTracker.Application.Interfaces.ICategoryRepository, ExpenseTracker.Infrastructure.Repositories.CategoryRepository>();
        services.AddScoped<ExpenseTracker.Application.Interfaces.ITransactionRepository, ExpenseTracker.Infrastructure.Repositories.TransactionRepository>();
        services.AddScoped<ExpenseTracker.Application.Interfaces.IAnalyticsService, ExpenseTracker.Infrastructure.Services.AnalyticsService>();

        return services;
    }
}
