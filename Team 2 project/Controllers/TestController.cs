using Microsoft.AspNetCore.Mvc;

namespace Team_2_project.Controllers
{
    public class TestController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
