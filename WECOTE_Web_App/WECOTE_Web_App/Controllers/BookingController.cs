using BuisnessLogic.Services;
using Microsoft.AspNetCore.Mvc;

namespace WECOTE_Web_App.Api.Controllers
{
    public class BookingController : Controller
    {
        private readonly ParkingGarageService parkingGarageService;

        public BookingController(ParkingGarageService parkingGarageService)
        {
            this.parkingGarageService = parkingGarageService;
        }

        public async Task<IActionResult> Index()
        {
            var parkinggarages = await parkingGarageService.GetAllParkingGarages();
            return View(parkinggarages);
        }


        public IActionResult CreateBooking()
        {
            return View();
        }
    }
}
