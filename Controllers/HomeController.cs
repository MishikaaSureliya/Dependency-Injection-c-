using Dependency_Injection.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Dependency_Injection.Controllers
{
    public class HomeController : Controller
    {
        private readonly INotificationService _notification;

        public HomeController(INotificationService notification)
        {
            _notification = notification;
        }

        public IActionResult Index()
        {
            _notification.Notify(1, "Hello from DI Project 🚀");
            return View();
        }
    }
}