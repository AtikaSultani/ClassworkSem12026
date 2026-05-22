using Microsoft.AspNetCore.Mvc;

namespace ApplyingTriggers.Controllers
{
    public class ChatController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
