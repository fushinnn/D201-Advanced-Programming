namespace Payments
{
    public class GenericReceiptSender<T>
    {
    public void SendReceipt(T recipient, decimal amount)
       {
        System.Console.WriteLine($"Receipt sent to {recipient} for {amount:C}.");
        }
    }
}