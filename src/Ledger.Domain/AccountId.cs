namespace Ledger.Domain
{
    public readonly struct AccountId : IEquatable<AccountId>
    {
        public int Value { get; }
        public AccountId(int value)
        {
            if (value <= 0) throw new ArgumentException("Value must be greater than 0");
            Value = value;
        }

        public override bool Equals(object? obj)
        {
            if (obj is AccountId a)
            {
                return Equals(a);
            }
            return false;
        }
        public bool Equals(AccountId other)
        {
            return other.Value == Value;
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(Value);
        }
        public static bool operator ==(AccountId left, AccountId right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(AccountId left, AccountId right)
        {
            return !(left.Equals(right));
        }

    }
}
