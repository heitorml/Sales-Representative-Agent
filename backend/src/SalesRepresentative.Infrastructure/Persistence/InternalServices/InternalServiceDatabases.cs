using Microsoft.EntityFrameworkCore;
using SalesRepresentative.Infrastructure.InternalServices.ConsultaCartaoService.Consulta;
using SalesRepresentative.Infrastructure.InternalServices.LogisticaService.Models;

namespace SalesRepresentative.Infrastructure.Persistence.InternalServices;

public interface IEntity
{
    Guid Id { get; set; }
}

/// <summary>Persistence record for a card-query response.</summary>
public sealed class CardRecord : RequestConsultaCartao, IEntity
{
    public Guid Id { get; set; }
    public string numeroCnpj { get; set; } = string.Empty;
    public string numeroContrato { get; set; } = string.Empty;
    public string numeroCartao { get; set; } = string.Empty;
    public string listagemCartoes { get; set; } = string.Empty;
    public string statusConta { get; set; } = string.Empty;
    public string codigoProduto { get; set; } = string.Empty;
    public string nomePortador { get; set; } = string.Empty;
    public string dataNascimentoPortador { get; set; } = string.Empty;
    public string embossingContrato { get; set; } = string.Empty;
    public string identificacaoPortador { get; set; } = string.Empty;
    public string razaoSocialContrato { get; set; } = string.Empty;
}

/// <summary>Persistence record for an eligibility response.</summary>
public sealed class EligibilityRecord : IEntity
{
    public Guid Id { get; set; }
    public string DocumentNumber { get; set; } = string.Empty;
    public string ResponseJson { get; set; } = "{}";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

/// <summary>Persistence record for an enrollment request.</summary>
public sealed class EnrollmentRecord : IEntity
{
    public Guid Id { get; set; }
    public string documentNumber { get; set; } = string.Empty;
    public string uuid { get; set; } = string.Empty;
    public bool serparPromotional { get; set; }
    public string ContactJson { get; set; } = "{}";
    public string BankDataJson { get; set; } = "{}";
    public string AffiliationsJson { get; set; } = "[]";
    public string ResponseJson { get; set; } = "{}";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

/// <summary>Persistence record for a card balance.</summary>
public sealed class BalanceRecord : IEntity
{
    public Guid Id { get; set; }
    public string CardNumber { get; set; } = string.Empty;
    public string? CardBalance { get; set; }
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}

/// <summary>Persistence record for a delivery response and its matching filters.</summary>
public sealed class LogisticsRecord : IEntity
{
    public Guid Id { get; set; }
    public string? Hawb { get; set; }
    public string? NomeColaborador { get; set; }
    public long Pedido { get; set; }
    public string? RazaoSocialCliente { get; set; }
    public string? CnpjCliente { get; set; }
    public string DeliveriesJson { get; set; } = "[]";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

/// <summary>Persistence record for a card reissue request.</summary>
public sealed class ReissueRecord : IEntity
{
    public Guid Id { get; set; }
    public string? Cpf { get; set; }
    public string? Matricula { get; set; }
    public string? Nome { get; set; }
    public string? DataNascimento { get; set; }
    public string? Motivo { get; set; }
    public string? NumeroCartao { get; set; }
    public string Produto { get; set; } = string.Empty;
    public string Status { get; set; } = "Solicitada";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public sealed class CardDbContext(DbContextOptions<CardDbContext> options) : DbContext(options)
{
    public DbSet<CardRecord> Records => Set<CardRecord>();
    protected override void OnModelCreating(ModelBuilder modelBuilder) => modelBuilder.Entity<CardRecord>().ToTable("card_records");
}

public sealed class EligibilityDbContext(DbContextOptions<EligibilityDbContext> options) : DbContext(options)
{
    public DbSet<EligibilityRecord> Records => Set<EligibilityRecord>();
    protected override void OnModelCreating(ModelBuilder modelBuilder) => modelBuilder.Entity<EligibilityRecord>().ToTable("eligibility_records");
}

public sealed class EnrollmentDbContext(DbContextOptions<EnrollmentDbContext> options) : DbContext(options)
{
    public DbSet<EnrollmentRecord> Records => Set<EnrollmentRecord>();
    protected override void OnModelCreating(ModelBuilder modelBuilder) => modelBuilder.Entity<EnrollmentRecord>().ToTable("enrollment_records");
}

public sealed class BalanceDbContext(DbContextOptions<BalanceDbContext> options) : DbContext(options)
{
    public DbSet<BalanceRecord> Records => Set<BalanceRecord>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BalanceRecord>().ToTable("balance_records");
        modelBuilder.Entity<BalanceRecord>().HasIndex(record => record.CardNumber).IsUnique();
    }
}

public sealed class LogisticsDbContext(DbContextOptions<LogisticsDbContext> options) : DbContext(options)
{
    public DbSet<LogisticsRecord> Records => Set<LogisticsRecord>();
    protected override void OnModelCreating(ModelBuilder modelBuilder) => modelBuilder.Entity<LogisticsRecord>().ToTable("logistics_records");
}

public sealed class ReissueDbContext(DbContextOptions<ReissueDbContext> options) : DbContext(options)
{
    public DbSet<ReissueRecord> Records => Set<ReissueRecord>();
    protected override void OnModelCreating(ModelBuilder modelBuilder) => modelBuilder.Entity<ReissueRecord>().ToTable("reissue_records");
}
