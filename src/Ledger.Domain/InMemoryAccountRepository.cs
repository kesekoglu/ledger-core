using System;
using System.Collections.Generic;
using System.Text;

namespace Ledger.Domain
{
    public class InMemoryAccountRepository : IAccountRepository
    {
        private List<Account> _accounts = new List<Account>();

        public void AddAccount(Account account)
        {
            _accounts.Add(account);
        }

        public Account GetById(AccountId id)
        {

            foreach (var account in _accounts)
            {
                if (account.Id.Equals(id))
                {
                    return account;
                }
            }
            throw new ArgumentException("Account does not exist");
        }

        public Result<Account> TryGetById(AccountId id)
        {
            foreach (var account in _accounts)
            {
                if (account.Id.Equals(id))
                {
                    return new Result<Account>(true,"",account);
                }
            }
            return new Result<Account>(false,"Account does not exist",null);
        }
    }
}
