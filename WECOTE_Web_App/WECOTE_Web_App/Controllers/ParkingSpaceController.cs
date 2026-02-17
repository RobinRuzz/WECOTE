using Microsoft.AspNetCore.Mvc;

namespace WECOTE_Web_App.Controllers
{
    public class ParkingSpaceController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
