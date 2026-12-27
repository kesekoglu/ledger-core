using Ledger.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ledger.Tests
{
    public class TransferServiceTests
    {
        [Fact]
        public void Transfer_SufficientBalance_MovesMoney()
        {
            var money = new Money(100m, "TRY");
            var transferAmount = new Money(30m, "TRY");
            var from = new CurrentAccount(money, new AccountId(1));
            var to = new CurrentAccount(money, new AccountId(2));

            var repo = new InMemoryAccountRepository();
            repo.AddAccount(from);
            repo.AddAccount(to);

            var service = new TransferService(repo, new FakeAuditLog());

            service.Transfer(from.Id, to.Id, transferAmount);

            Assert.Equal(130m, to.Balance.Amount);
            Assert.Equal(70m, from.Balance.Amount);
        }

        [Fact]
        public void Transfer_Success_WritesOneAuditLine()
        {
            var money = new Money(100m, "TRY");
            var transferAmount = new Money(30m, "TRY");
            var from = new CurrentAccount(money, new AccountId(1));
            var to = new CurrentAccount(money, new AccountId(2));

            var repo = new InMemoryAccountRepository();
            repo.AddAccount(from);
            repo.AddAccount(to);

            var auditLog = new FakeAuditLog();
            var service = new TransferService(repo, auditLog);

            service.Transfer(from.Id, to.Id, transferAmount);

            Assert.Single(auditLog.Lines);
            Assert.Equal("1 -> 2: 30 TRY", auditLog.Lines[0]);
        }

        [Fact]
        public void TryTransfer_Success_WritesOneAuditLine()
        {
            var money = new Money(100m, "TRY");
            var transferAmount = new Money(30m, "TRY");
            var from = new CurrentAccount(money, new AccountId(1));
            var to = new CurrentAccount(money, new AccountId(2));
            var repo = new InMemoryAccountRepository();
            repo.AddAccount(from);
            repo.AddAccount(to);
            var auditLog = new FakeAuditLog();
            var service = new TransferService(repo, auditLog);

            service.TryTransfer(from.Id, to.Id, transferAmount);

            Assert.Single(auditLog.Lines);
            Assert.Equal("1 -> 2: 30 TRY", auditLog.Lines[0]);
        }

        [Fact]
        public void TryTransfer_InsufficientBalance_WritesNoAuditLine()
        {
            var money = new Money(100m, "TRY");
            var transferAmount = new Money(200m, "TRY");
            var from = new CurrentAccount(money, new AccountId(1));
            var to = new CurrentAccount(money, new AccountId(2));
            var repo = new InMemoryAccountRepository();
            repo.AddAccount(from);
            repo.AddAccount(to);
            var auditLog = new FakeAuditLog();
            var service = new TransferService(repo, auditLog);

            service.TryTransfer(from.Id, to.Id, transferAmount);

            Assert.Empty(auditLog.Lines);
        }

        [Fact]
        public void Transfer_FromNonWithdrawableAccount_Throws()
        {
            var money = new Money(100m, "TRY");
            var transferAmount = new Money(30m, "TRY");
            var from = new FakeAccount(money, new AccountId(1));
            var to = new CurrentAccount(money, new AccountId(2));

            var repo = new InMemoryAccountRepository();
            repo.AddAccount(from);
            repo.AddAccount(to);

            var service = new TransferService(repo, new FakeAuditLog());

            var ex = Assert.Throws<ArgumentException>(() => service.Transfer(from.Id, to.Id, transferAmount));

            Assert.Equal(100m, to.Balance.Amount);
            Assert.Equal("Can't withdraw from this account", ex.Message);
        }

        [Fact]
        public void Transfer_InsufficientBalance_Throws()
        {
            var money = new Money(100m, "TRY");
            var transferAmount = new Money(200m, "TRY");
            var from = new CurrentAccount(money, new AccountId(1));
            var to = new CurrentAccount(money, new AccountId(2));

            var repo = new InMemoryAccountRepository();
            repo.AddAccount(from);
            repo.AddAccount(to);
            var service = new TransferService(repo, new FakeAuditLog());

            var ex = Assert.Throws<ArgumentException>(() => service.Transfer(from.Id, to.Id, transferAmount));

            Assert.Equal("Don't have enough money", ex.Message);
            Assert.Equal(100m, from.Balance.Amount);
            Assert.Equal(100m, to.Balance.Amount);
        }

        [Fact]
        public void Transfer_UnknownToAccount_Throws()
        {
            var money = new Money(100m, "TRY");
            var transferAmount = new Money(30m, "TRY");
            var from = new CurrentAccount(money, new AccountId(1));

            var repo = new InMemoryAccountRepository();
            repo.AddAccount(from);
            var service = new TransferService(repo, new FakeAuditLog());

            var ex = Assert.Throws<ArgumentException>(() => service.Transfer(from.Id, new AccountId(99), transferAmount));

            Assert.Equal("Account does not exist", ex.Message);
            Assert.Equal(100m, from.Balance.Amount);
        }

        [Fact]
        public void Transfer_UnknownFromAccount_Throws()
        {
            var money = new Money(100m, "TRY");
            var transferAmount = new Money(30m, "TRY");
            var to = new CurrentAccount(money, new AccountId(1));

            var repo = new InMemoryAccountRepository();
            repo.AddAccount(to);
            var service = new TransferService(repo, new FakeAuditLog());

            var ex = Assert.Throws<ArgumentException>(() => service.Transfer(new AccountId(99), to.Id, transferAmount));

            Assert.Equal("Account does not exist", ex.Message);
            Assert.Equal(100m, to.Balance.Amount);
        }

        [Fact]
        public void Transfer_DifferentCurrency_Throws()
        {
            var from = new CurrentAccount(new Money(100m, "TRY"), new AccountId(1));
            var to = new CurrentAccount(new Money(100m, "USD"), new AccountId(2));
            var transferAmount = new Money(30m, "TRY");

            var repo = new InMemoryAccountRepository();
            repo.AddAccount(from);
            repo.AddAccount(to);
            var service = new TransferService(repo, new FakeAuditLog());

            Assert.Throws<CurrencyMismatchException>(() => service.Transfer(from.Id, to.Id, transferAmount));

            Assert.Equal(100m, from.Balance.Amount);
        }

        [Fact]
        public void TryTransfer_SufficientBalance_ReturnsSuccess()
        {
            var money = new Money(100m, "TRY");
            var transferAmount = new Money(30m, "TRY");
            var from = new CurrentAccount(money, new AccountId(1));
            var to = new CurrentAccount(money, new AccountId(2));
            var repo = new InMemoryAccountRepository();
            repo.AddAccount(from);
            repo.AddAccount(to);
            var service = new TransferService(repo, new FakeAuditLog());

            var result = service.TryTransfer(from.Id, to.Id, transferAmount);

            Assert.True(result.IsSuccess);
            Assert.Equal(70m, from.Balance.Amount);
            Assert.Equal(130m, to.Balance.Amount);
        }

        [Fact]
        public void TryTransfer_DifferentCurrency_ReturnsFailure()
        {
            var from = new CurrentAccount(new Money(100m, "TRY"), new AccountId(1));
            var to = new CurrentAccount(new Money(100m, "USD"), new AccountId(2));
            var transferAmount = new Money(30m, "TRY");
            var repo = new InMemoryAccountRepository();
            repo.AddAccount(from);
            repo.AddAccount(to);
            var service = new TransferService(repo, new FakeAuditLog());

            var result = service.TryTransfer(from.Id, to.Id, transferAmount);

            Assert.False(result.IsSuccess);
            Assert.Equal("Cannot add different currencies", result.Error);
            Assert.Equal(100m, from.Balance.Amount);
        }

        [Fact]
        public void TryTransfer_FromNonWithdrawableAccount_ReturnsFailure()
        {
            var money = new Money(100m, "TRY");
            var transferAmount = new Money(30m, "TRY");
            var from = new FakeAccount(money, new AccountId(1));
            var to = new CurrentAccount(money, new AccountId(2));
            var repo = new InMemoryAccountRepository();
            repo.AddAccount(from);
            repo.AddAccount(to);
            var service = new TransferService(repo, new FakeAuditLog());

            var result = service.TryTransfer(from.Id, to.Id, transferAmount);

            Assert.False(result.IsSuccess);
            Assert.Equal("Can't withdraw from this account", result.Error);
            Assert.Equal(100m, to.Balance.Amount);
        }

        [Fact]
        public void TryTransfer_InsufficientBalance_ReturnsFailure()
        {
            var money = new Money(100m, "TRY");
            var transferAmount = new Money(200m, "TRY");
            var from = new CurrentAccount(money, new AccountId(1));
            var to = new CurrentAccount(money, new AccountId(2));
            var repo = new InMemoryAccountRepository();
            repo.AddAccount(from);
            repo.AddAccount(to);
            var service = new TransferService(repo, new FakeAuditLog());

            var result = service.TryTransfer(from.Id, to.Id, transferAmount);

            Assert.False(result.IsSuccess);
            Assert.Equal("Don't have enough money", result.Error);
            Assert.Equal(100m, from.Balance.Amount);
        }

        [Fact]
        public void TryTransfer_BeforeMaturity_ReturnsFailure()
        {
            var money = new Money(100m, "TRY");
            var transferAmount = new Money(30m, "TRY");
            var clock = new FakeClock(new DateTime(2025, 1, 1));
            var from = new FixedDepositAccount(money, new DateTime(2026, 1, 1), clock, new AccountId(1));
            var to = new CurrentAccount(money, new AccountId(2));
            var repo = new InMemoryAccountRepository();
            repo.AddAccount(from);
            repo.AddAccount(to);
            var service = new TransferService(repo, new FakeAuditLog());

            var result = service.TryTransfer(from.Id, to.Id, transferAmount);

            Assert.False(result.IsSuccess);
            Assert.Equal("Can't draw money before Maturity Date", result.Error);
            Assert.Equal(100m, from.Balance.Amount);
        }

        [Fact]
        public void TryTransfer_UnknownToAccount_ReturnsFailure()
        {
            var money = new Money(100m, "TRY");
            var transferAmount = new Money(30m, "TRY");
            var from = new CurrentAccount(money, new AccountId(1));
            var repo = new InMemoryAccountRepository();
            repo.AddAccount(from);
            var service = new TransferService(repo, new FakeAuditLog());

            var result = service.TryTransfer(from.Id, new AccountId(99), transferAmount);

            Assert.False(result.IsSuccess);
            Assert.Equal("Account does not exist", result.Error);
            Assert.Equal(100m, from.Balance.Amount);
        }

        [Fact]
        public void TryTransfer_UnknownFromAccount_ReturnsFailure()
        {
            var money = new Money(100m, "TRY");
            var transferAmount = new Money(30m, "TRY");
            var to = new CurrentAccount(money, new AccountId(1));
            var repo = new InMemoryAccountRepository();
            repo.AddAccount(to);
            var service = new TransferService(repo, new FakeAuditLog());

            var result = service.TryTransfer(new AccountId(99), to.Id, transferAmount);

            Assert.False(result.IsSuccess);
            Assert.Equal("Account does not exist", result.Error);
            Assert.Equal(100m, to.Balance.Amount);
        }
    }
}
