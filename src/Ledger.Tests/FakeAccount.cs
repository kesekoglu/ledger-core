using Ledger.Domain;

namespace Ledger.Tests
{
    public class FakeAccount : Account
    {
        public FakeAccount(Money initialBalance, AccountId id) : base(initialBalance, id) { }
    }
}
