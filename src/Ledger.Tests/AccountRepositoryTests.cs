using Ledger.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ledger.Tests
{
    public class AccountRepositoryTests
    {
        [Fact]
        public void GetByID_ExistingId_ReturnsAccount()
        {
            var m1 = new Money(100m, "TRY");
            var a1 = new FakeAccount(m1, new AccountId(1));
            var repo = new InMemoryAccountRepository();
            repo.AddAccount(a1);

            var returnedAccount = repo.GetById(new AccountId(1));

            Assert.Equal(a1, returnedAccount);
        }

        [Fact]
        public void GetById_UnknownId_ThrowsArgumentException()
        {
            var repo = new InMemoryAccountRepository();

            var ex = Assert.Throws<ArgumentException>(() => repo.GetById(new AccountId(99)));

            Assert.Equal("Account does not exist", ex.Message);
        }

        [Fact]
        public void TryGetById_ExistingId_ReturnsSuccessWithAccount()
        {
            var account = new FakeAccount(new Money(100m, "TRY"), new AccountId(1));
            var repo = new InMemoryAccountRepository();
            repo.AddAccount(account);

            var result = repo.TryGetById(new AccountId(1));

            Assert.True (result.IsSuccess);
            Assert.Equal(account, result.Value);
        }

        [Fact]
        public void TryGetById_UnknownId_ReturnsFailure()
        {
            var repo = new InMemoryAccountRepository();

            var result = repo.TryGetById (new AccountId(99));

            Assert.False(result.IsSuccess);
            Assert.Equal("Account does not exist", result.Error);
            Assert.Null (result.Value);
        }
        [Fact]
        public void AddAccount_DuplicateId_ThrowsArgumentException()
        {
            var repo = new InMemoryAccountRepository();
            var a1 = new FakeAccount(new Money(100m, "TRY"), new AccountId(1));
            var a2 = new FakeAccount(new Money(500m, "TRY"), new AccountId(1));
            repo.AddAccount(a1);

            Assert.Throws<ArgumentException>(() => repo.AddAccount(a2));
        }
        [Fact]
        public void GetAll_TwoAccounts_ReturnsBoth()
        {
            var repo = new InMemoryAccountRepository();
            var a1 = new FakeAccount(new Money(100m, "TRY"), new AccountId(1));
            var a2 = new FakeAccount(new Money(500m, "TRY"), new AccountId(2));
            repo.AddAccount(a1);
            repo.AddAccount(a2);

            var all = repo.GetAll();

            Assert.Equal(2, all.Count);
            Assert.Contains(a1, all);
            Assert.Contains(a2, all);
        }
        [Fact]
        public void GetAll_EmptyRepository_ReturnsEmpty()
        {
            var repo = new InMemoryAccountRepository();

            var all = repo.GetAll();

            Assert.Empty(all);
        }
    }
}
