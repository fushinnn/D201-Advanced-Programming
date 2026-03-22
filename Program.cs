
using Payments;
class Program
{
    static void Main()
    {
        System.Console.WriteLine();
        System.Console.WriteLine();
        // Task 1
        Console.WriteLine("=== Task 1: Interfaces and Subtyping ===");

        IPaymentMethod method = new CreditCardPayment();
        method.pay(100);

        IPaymentMethod paypal = new PaypalPayment();
        paypal.pay(49.99m);

        System.Console.WriteLine();
        System.Console.WriteLine();

        // Task 2
        Console.WriteLine("=== Task 2: Orthogonal Receipt Sender ===");

        IPaymentMethod payment = new CreditCardPayment();
        payment.pay(150);

        ReceiptSender receiptSender = new ReceiptSender();
        receiptSender.SendReceipt("customer@mail.com", 150);
        System.Console.WriteLine();
        System.Console.WriteLine();


        // Task 3
        Console.WriteLine("=== Task 3: Generics and Reusability ===");
        System.Console.WriteLine("-- String --");
        var stringSender = new GenericReceiptSender<string>();
        stringSender.SendReceipt("alice@email.com", 50);
        System.Console.WriteLine();
        System.Console.WriteLine("-- Int --");
        var IntSender = new GenericReceiptSender<int>();
        IntSender.SendReceipt(12345, 50);
        System.Console.WriteLine();
        

        // Task 4
        Console.WriteLine("=== Task 4: Sorting with Generics ===");

        // Test with int
        var intCollection = new SortedCollection<int>();
        intCollection.AddItem(5);
        intCollection.AddItem(10);
        intCollection.AddItem(15);
        intCollection.PrintAll();

        System.Console.WriteLine();

        var trxCollection = new SortedCollection<Transaction>();
        trxCollection.AddItem(new Transaction(15));
        trxCollection.AddItem(new Transaction(5));
        trxCollection.AddItem(new Transaction(10));
        trxCollection.PrintAll();

        System.Console.WriteLine();

    }
}