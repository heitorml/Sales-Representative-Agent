using Microsoft.EntityFrameworkCore;
using SalesRepresentative.Domain.Entities;

namespace SalesRepresentative.Infrastructure.Persistence;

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
