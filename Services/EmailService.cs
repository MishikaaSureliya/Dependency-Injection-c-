namespace Dependency_Injection.Services
{
    using Dependency_Injection.Interfaces;

    public class EmailService : IEmailService
    {
        public void SendEmail(string to, string message)
        {
            Console.WriteLine($"Email sent to {to}: {message}");
        }
    }
}