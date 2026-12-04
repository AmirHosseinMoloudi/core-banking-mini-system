using Banking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace Banking.Infrastructure.Data;

public class BankingDbContext : DbContext
{
    public BankingDbContext(DbContextOptions<BankingDbContext> options) : base(options) { }

    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<TransactionLog> TransactionLogs => Set<TransactionLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>()
            .HasIndex(a => a.AccountNumber)
            .IsUnique();

        modelBuilder.Entity<Account>()
            .Property(a => a.Balance)
            .HasPrecision(18, 2);

        modelBuilder.Entity<TransactionLog>()
            .Property(t => t.Amount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<TransactionLog>()
            .Property(t => t.Fee)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Account>().HasData(
            new Account { Id = 1, AccountNumber = "1001001001", OwnerFullName = "علی رضایی", Balance = 50_000_000m, IsActive = true },
            new Account { Id = 2, AccountNumber = "2002002002", OwnerFullName = "سارا محمدی", Balance = 10_000_000m, IsActive = true }
        );
    }
}