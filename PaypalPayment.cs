namespace Payments
{
    public class PaypalPayment : IPaymentMethod
    {
            public void pay(decimal amount)
        {
            System.Console.WriteLine($"Paid {amount:C} with Paypal.");
        }
    }  
}

