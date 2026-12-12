using PaymentProcessingSystem;

List<PaymentProcessor> payments =
[
    new CreditCardProcessor(2500m),
    new PayPalProcessor(1500m),
    new CreditCardProcessor(3500m)
];

foreach (PaymentProcessor payment in payments)
{
    payment.ProcessPayment();
    payment.PrintReceipt();
    Console.WriteLine("--------------------");
}
