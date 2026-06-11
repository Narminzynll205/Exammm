using Microsoft.AspNetCore.Mvc;

namespace ExamExample.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
