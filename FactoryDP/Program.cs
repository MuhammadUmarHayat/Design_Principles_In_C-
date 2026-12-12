using FactoryDP;

internal class Program
{
    private static void Main(string[] args)
    {
        // Client asks the factory for an object without using 'new' directly
        INotification notifier = NotificationFactory.Create("email");
        notifier.Send("Your order has shipped!");
        // Output: Email sent: Your order has shipped!
    }
}