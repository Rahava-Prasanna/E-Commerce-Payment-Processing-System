
namespace PaymentProcessingSystem;

public abstract class PaymentProcessor
{
    protected decimal Amount { get; set; }

    protected PaymentProcessor(decimal amount)
    {
        Amount = amount;
    }

    public abstract void ProcessPayment();

    public void PrintReceipt()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("Payment receipt generated.");
        Console.WriteLine($"Payment Amount: ₹{Amount:N2}");
    }
}