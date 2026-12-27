using System;
using System.Collections.Generic;
using System.Text;

namespace Ledger.Domain
{
    public class TransferService
    {
        IAccountRepository _repo;
        IAuditLog _auditLog;

        public TransferService(IAccountRepository repo, IAuditLog auditLog)
        {
            _repo = repo;
            _auditLog = auditLog;
        }

        public void Transfer(AccountId fromId, AccountId toId, Money amount)
        {
            var from = _repo.GetById(fromId);
            var to = _repo.GetById(toId);

            if (from.Balance.Currency != amount.Currency || amount.Currency != to.Balance.Currency)
            {
                throw new CurrencyMismatchException("Cannot add different currencies");
            }

            if (from is IWithdrawable w) w.Withdraw(amount);
            else throw new ArgumentException("Can't withdraw from this account");
            to.Deposit(amount);
            _auditLog.Write($"{from.Id.Value} -> {to.Id.Value}: {amount.Amount} {amount.Currency}");
        }

        public Result TryTransfer(AccountId fromId, AccountId toId, Money amount)
        {
            Account from;
            Account to;

            Result<Account> fromResult = _repo.TryGetById(fromId);
            if (!fromResult.IsSuccess) return new Result(false, fromResult.Error);
            from = fromResult.Value!;

            Result<Account> toResult = _repo.TryGetById(toId);
            if(!toResult.IsSuccess) return new Result(false, toResult.Error);
            to = toResult.Value!;

            if (from.Balance.Currency != amount.Currency || amount.Currency != to.Balance.Currency)
            {
                return new Result(false, "Cannot add different currencies");
            }

            if (from is IWithdrawable w)
            {
                if (from.Balance.Amount < amount.Amount) return new Result(false, "Don't have enough money");
                try
                {
                    w.Withdraw(amount);
                }
                catch (ArgumentException ex)
                {
                    return new Result(false, ex.Message);
                }
                to.Deposit(amount);
                _auditLog.Write($"{from.Id.Value} -> {to.Id.Value}: {amount.Amount} {amount.Currency}");
                return new Result(true, "");
            }
            else
            {
                return new Result(false, "Can't withdraw from this account");
            }
         
        }
    }
}
