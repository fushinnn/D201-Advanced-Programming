
namespace Payments
{
    public class Transaction : IComparable<Transaction>
    {

        public decimal Amount { get; set; }

        public Transaction (decimal amount)
        {
            Amount = amount;
        }

        public int CompareTo(Transaction other)
        {
            return Amount.CompareTo(other.Amount);
        }

        public override string ToString()
        {
            return $"Transaction Amount: {Amount:C}.";
        }


    }
}