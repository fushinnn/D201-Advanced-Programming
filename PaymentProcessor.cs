namespace Payments
{
public class PaymentProcessor
{
    public void ProcessPayment(IPaymentMethod method, decimal amount)
    {
        method.pay(amount);
    }
}
}

