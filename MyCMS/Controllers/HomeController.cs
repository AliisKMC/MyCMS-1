using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MyCMS.Models;
using MyCMS.DataAccess.Services;

namespace MyCMS.Controllers
{
    public class HomeController : Controller
    {       
        private readonly IPageService _PageService;

        public HomeController(IPageService pageService)
        {
           this._PageService = pageService;
          
        }

        public IActionResult Index()
        {          
            return View(_PageService.GetByCreateDate(4));
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
