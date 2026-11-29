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
        [Fact]
        public void EqualityOperator_SameValue_ReturnsTrue()
        {
            var a = new AccountId(1);
            var b = new AccountId(1);

            Assert.True(a == b);
        }

        [Fact]
        public void InequalityOperator_DifferentValue_ReturnsTrue()
        {
            var a = new AccountId(1);
            var b = new AccountId(2);

            Assert.True(a != b);
        }

        [Fact]
        public void GetHashCode_SameValue_ReturnsSameHash()
        {
            var set = new HashSet<AccountId>();
            var a = new AccountId(1);
            var b = new AccountId(1);

            Assert.Equal(a.GetHashCode(), b.GetHashCode());
        }

    }
}
