using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WECOTE_Web_App.Attributes;
using WECOTE_Web_App.Data;
using WECOTE_Web_App.Models;

namespace WECOTE_Web_App.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }


        //[RequireRight(Models.Enums.Right.Administrator)]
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
