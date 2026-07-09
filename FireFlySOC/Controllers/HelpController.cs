using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FireFlySOC.Controllers
{
    [Authorize]
    public class HelpController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "Metodología y Conceptos";
            return View();
        }
    }
}
