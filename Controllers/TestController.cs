using Microsoft.AspNetCore.Mvc;
using Dependency_Injection.Interfaces;

namespace Dependency_Injection.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        private readonly IEmailService _emailService;
        private readonly ISmsService _smsService;
        private readonly IUserRepository _userRepository;
        private readonly INotificationService _notificationService;

        public TestController(
            IEmailService emailService,
            ISmsService smsService,
            IUserRepository userRepository,
            INotificationService notificationService)
        {
            _emailService = emailService;
            _smsService = smsService;
            _userRepository = userRepository;
            _notificationService = notificationService;
        }

        // ✅ 1. Email Service
        [HttpGet("send-email")]
        public string SendEmail()
        {
            _emailService.SendEmail("test@gmail.com", "Hello from Swagger 🚀");
            return "Email Sent!";
        }

        // ✅ 2. SMS Service
        [HttpGet("send-sms")]
        public string SendSms()
        {
            _smsService.SendSms("9999999999", "Hello from Swagger 🚀");
            return "SMS Sent!";
        }

        // ✅ 3. User Repository
        [HttpGet("get-user-email")]
        public string GetUserEmail()
        {
            var email = _userRepository.GetUserEmail(1);
            return $"User Email: {email}";
        }

        // ✅ 4. Notification Service (ALL COMBINED 🔥)
        [HttpGet("notify")]
        public string Notify()
        {
            _notificationService.Notify(1, "Triggered from Swagger 🚀");
            return "Notification Sent!";
        }
    }
}