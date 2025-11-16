using Microsoft.AspNetCore.Mvc;

namespace MyCMS.Controllers
{
    public class NewsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult ShowNews()
        {
            return View();
        }
    }
}
