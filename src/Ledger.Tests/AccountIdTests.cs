using Ledger.Domain;

namespace Ledger.Tests
{
    public class AccountIdTests
    {
        [Fact]
        public void Constructor_NegativeValue_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => new AccountId(-1));
        }

        [Fact]
        public void Constructor_ValueEqualsZero_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => new AccountId(0));
        }
    }
}
