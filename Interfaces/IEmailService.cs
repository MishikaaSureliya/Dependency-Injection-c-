namespace Dependency_Injection.Interfaces
{
    public interface IEmailService
    {
        void SendEmail(string to, string message);
    }
}
