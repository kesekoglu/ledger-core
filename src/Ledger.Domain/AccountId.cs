namespace Ledger.Domain
{
    public readonly struct AccountId
    {
        public int Value { get; }
        public AccountId(int value)
        {
            Value = value;
        }
    }
}
