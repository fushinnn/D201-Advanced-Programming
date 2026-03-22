namespace Payments
{
public class ReceiptSender
{
    public void SendReceipt(string email, decimal amount)
    {
        System.Console.WriteLine($"Receipt for {amount} sent to {email}");
    }
}
}

