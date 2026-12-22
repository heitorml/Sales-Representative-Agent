using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Npgsql;
using SalesRepresentative.Infrastructure.Repositories;
using SalesRepresentative.Infrastructure.Repositories.Interfaces;

namespace SalesRepresentative.Infrastructure.Persistence;

/// <summary>Registers a service-specific PostgreSQL context, repository, and startup initializer.</summary>
public static class DBSetup
{
    public static IServiceCollection AddCardsDatabase(this IServiceCollection services, IConfiguration configuration) =>
        services.AddInternalServiceDatabase<CardDbContext, ICardRepository, CardRepository>(configuration, "Cards");

    public static IServiceCollection AddEligibilityDatabase(this IServiceCollection services, IConfiguration configuration) =>
        services.AddInternalServiceDatabase<EligibilityDbContext, IEligibilityRepository, EligibilityRepository>(configuration, "Eligibility");

    public static IServiceCollection AddEnrollmentDatabase(this IServiceCollection services, IConfiguration configuration) =>
        services.AddInternalServiceDatabase<EnrollmentDbContext, IEnrollmentRepository, EnrollmentRepository>(configuration, "Enrollment");

    public static IServiceCollection AddBalanceDatabase(this IServiceCollection services, IConfiguration configuration) =>
        services.AddInternalServiceDatabase<BalanceDbContext, IBalanceRepository, BalanceRepository>(configuration, "Balance");

    public static IServiceCollection AddLogisticsDatabase(this IServiceCollection services, IConfiguration configuration) =>
        services.AddInternalServiceDatabase<LogisticsDbContext, ILogisticsRepository, LogisticsRepository>(configuration, "Logistics");

    public static IServiceCollection AddReissuesDatabase(this IServiceCollection services, IConfiguration configuration) =>
        services.AddInternalServiceDatabase<ReissueDbContext, IReissueRepository, ReissueRepository>(configuration, "Reissues");

    private static IServiceCollection AddInternalServiceDatabase<TContext, TRepository, TImplementation>(
        this IServiceCollection services,
        IConfiguration configuration,
        string name)
        where TContext : DbContext
        where TRepository : class
        where TImplementation : class, TRepository
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        var connectionString = configuration.GetConnectionString($"{name}Db")
            ?? throw new InvalidOperationException($"ConnectionStrings:{name}Db is required.");

        var databaseName = new NpgsqlConnectionStringBuilder(connectionString).Database;
        if (string.IsNullOrWhiteSpace(databaseName))
            throw new InvalidOperationException($"ConnectionStrings:{name}Db must specify a PostgreSQL Database.");

        services.AddDbContext<TContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<TRepository, TImplementation>();
        services.AddHostedService<DatabaseInitializationService<TContext>>();

        return services;
    }
}

internal sealed class DatabaseInitializationService<TContext>(IServiceScopeFactory scopeFactory) : IHostedService
    where TContext : DbContext
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<TContext>();
        await context.Database.EnsureCreatedAsync(cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
