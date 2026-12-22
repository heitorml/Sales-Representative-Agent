using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SalesRepresentative.Domain.Entities;
using SalesRepresentative.Infrastructure.Persistence;

namespace SalesRepresentative.UnitTests.Presentation;

public class InternalServiceDatabaseModelTests
{
    [Fact]
    public void InternalServiceContexts_ModelosEfCore_DeveMapearCadaServicoParaSuaTabela()
    {
        var connectionString = "Host=localhost;Database=model_check;Username=test;Password=test";

        using var cards = new CardDbContext(new DbContextOptionsBuilder<CardDbContext>().UseNpgsql(connectionString).Options);
        using var eligibility = new EligibilityDbContext(new DbContextOptionsBuilder<EligibilityDbContext>().UseNpgsql(connectionString).Options);
        using var enrollment = new EnrollmentDbContext(new DbContextOptionsBuilder<EnrollmentDbContext>().UseNpgsql(connectionString).Options);
        using var balance = new BalanceDbContext(new DbContextOptionsBuilder<BalanceDbContext>().UseNpgsql(connectionString).Options);
        using var logistics = new LogisticsDbContext(new DbContextOptionsBuilder<LogisticsDbContext>().UseNpgsql(connectionString).Options);
        using var reissues = new ReissueDbContext(new DbContextOptionsBuilder<ReissueDbContext>().UseNpgsql(connectionString).Options);

        Assert.Equal("card_records", cards.Model.FindEntityType(typeof(CardRecord))!.GetTableName());
        Assert.Equal("eligibility_records", eligibility.Model.FindEntityType(typeof(EligibilityRecord))!.GetTableName());
        Assert.Equal("enrollment_records", enrollment.Model.FindEntityType(typeof(EnrollmentRecord))!.GetTableName());
        Assert.Equal("balance_records", balance.Model.FindEntityType(typeof(BalanceRecord))!.GetTableName());
        Assert.Equal("logistics_records", logistics.Model.FindEntityType(typeof(LogisticsRecord))!.GetTableName());
        Assert.Equal("reissue_records", reissues.Model.FindEntityType(typeof(ReissueRecord))!.GetTableName());
    }

    [Fact]
    public void AddCardsDatabase_ConnectionStringAusente_DeveInformarConfiguracaoObrigatoria()
    {
        var configuration = new ConfigurationBuilder().Build();
        var services = new ServiceCollection();

        var exception = Assert.Throws<InvalidOperationException>(
            () => services.AddCardsDatabase(configuration));

        Assert.Contains("ConnectionStrings:CardsDb is required", exception.Message);
    }
}
