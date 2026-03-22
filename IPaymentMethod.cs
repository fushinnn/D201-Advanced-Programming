namespace Payments 
{
    public interface IPaymentMethod
    {
        void pay(decimal amount);
    }  
}