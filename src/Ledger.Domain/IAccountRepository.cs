using System;
using System.Collections.Generic;
using System.Text;

namespace Ledger.Domain
{
    public interface IAccountRepository
    {
        void AddAccount(Account account);

        Account GetById(AccountId id);

        Result<Account> TryGetById(AccountId id);

        IReadOnlyCollection<Account> GetAll();
    }
}
