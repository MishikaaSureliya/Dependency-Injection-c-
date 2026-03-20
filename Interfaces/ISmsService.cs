namespace Dependency_Injection.Interfaces
{
    public interface ISmsService
    {
        void SendSms(string number, string message);
    }
}
