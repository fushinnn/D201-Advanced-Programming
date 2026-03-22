namespace Payments 
{
    public class CreditCardPayment : IPaymentMethod
    {
        public void pay(decimal amount)
        {
            System.Console.WriteLine($"Paid {amount:C} with Credit Card.");
        }
    }

}