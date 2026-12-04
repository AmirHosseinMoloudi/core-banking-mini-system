using Banking.Domain.Entities;
using Banking.Domain.Interfaces;
using Banking.Domain.Strategies;
using Banking.Infrastructure.Data;
using Banking.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Banking.Tests;

public class TransferTests
{
    private BankingDbContext CreateInMemoryDb()
    {
        var options = new DbContextOptionsBuilder<BankingDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;

        var context = new BankingDbContext(options);
        context.Accounts.AddRange(
            new Account { Id = 1, AccountNumber = "1111111111", OwnerFullName = "تست ۱", Balance = 100_000m },
            new Account { Id = 2, AccountNumber = "2222222222", OwnerFullName = "تست ۲", Balance = 50_000m }
        );
        context.SaveChanges();
        return context;
    }

    [Fact]
    public async Task ExecuteTransfer_ShouldThrow_WhenBalanceIsInsufficient()
    {
        using var db = CreateInMemoryDb();
        var strategies = new IFeeCalculationStrategy[] { new InternalTransferFeeStrategy() };
        var service = new TransferService(db, strategies);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.ExecuteTransferAsync("1111111111", "2222222222", 200_000m, "Internal"));
    }

    [Fact]
    public async Task ExecuteTransfer_ShouldUpdateBalances_WhenValid()
    {
        using var db = CreateInMemoryDb();
        var strategies = new IFeeCalculationStrategy[] { new InternalTransferFeeStrategy() };
        var service = new TransferService(db, strategies);

        var log = await service.ExecuteTransferAsync("1111111111", "2222222222", 20_000m, "Internal");

        var sender = await db.Accounts.FirstAsync(a => a.AccountNumber == "1111111111");
        var receiver = await db.Accounts.FirstAsync(a => a.AccountNumber == "2222222222");

        Assert.Equal("Success", log.Status);
        Assert.Equal(79_400m, sender.Balance); // 100000 - 20000 - 600 کارمزد
        Assert.Equal(70_000m, receiver.Balance);
    }
}