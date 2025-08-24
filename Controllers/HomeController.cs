using System.Diagnostics;
using Flipcart_Clone.Models;
using Microsoft.AspNetCore.Mvc;

namespace Flipcart_Clone.Controllers
{
    public class HomeController : Controller
    {
       
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        
    }
}
