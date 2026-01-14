using Microsoft.AspNetCore.Mvc;

namespace MozaikMPA101.Controllers
{
    public class TeamController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
