namespace Dependency_Injection.Services
{
    using Dependency_Injection.Interfaces;
    

    public class SmsService : ISmsService
    {
        public void SendSms(string number, string message)
        {
            Console.WriteLine($"SMS sent to {number}: {message}");
        }
    }
}
