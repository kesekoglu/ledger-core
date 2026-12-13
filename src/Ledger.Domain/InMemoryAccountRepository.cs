using System;
using System.Collections.Generic;
using System.Text;

namespace Ledger.Domain
{
    public class InMemoryAccountRepository : IAccountRepository
    {
        private Dictionary<AccountId, Account> _accounts = new Dictionary<AccountId, Account>();

        public void AddAccount(Account account)
        {
            _accounts.Add(account.Id, account);
        }

        public Account GetById(AccountId id)
        {
            if (_accounts.TryGetValue(id, out var account)) return account;
            throw new ArgumentException("Account does not exist");
        }

        public Result<Account> TryGetById(AccountId id)
        {
            if (_accounts.TryGetValue(id, out var account))
            {
                return new Result<Account>(true, "", account);
            }
            return new Result<Account>(false, "Account does not exist", null);
        }

        public IReadOnlyCollection<Account> GetAll()
        {
            return _accounts.Values;
        }
    }
}
