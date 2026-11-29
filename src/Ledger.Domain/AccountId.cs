namespace Ledger.Domain
{
    public readonly struct AccountId
    {
        public int Value { get; }
        public AccountId(int value)
        {
            if (value <= 0) throw new ArgumentException("Value must be greater than 0");
            Value = value;
        }
    }
}
