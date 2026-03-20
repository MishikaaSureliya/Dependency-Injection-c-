namespace Dependency_Injection.Services
{
    using Dependency_Injection.Interfaces;

    public class NotificationService : INotificationService
    {
        private readonly IUserRepository _userRepo;
        private readonly IEmailService _emailService;
        private readonly ISmsService _smsService;

        public NotificationService(
            IUserRepository userRepo,
            IEmailService emailService,
            ISmsService smsService)
        {
            _userRepo = userRepo;
            _emailService = emailService;
            _smsService = smsService;
        }

        public void Notify(int userId, string message)
        {
            var email = _userRepo.GetUserEmail(userId);

            _emailService.SendEmail(email, message);
            _smsService.SendSms("9999999999", message);
        }
    }
}
