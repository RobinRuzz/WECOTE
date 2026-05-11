using BuisnessLogic.Services;
using Microsoft.AspNetCore.Mvc;
using WECOTE_Web_App.Attributes;
using WECOTE_Web_App.BuisnessLogic.Models.ParkingGarage;

namespace WECOTE_Web_App.Api.Controllers
{
    public class AdminController : Controller
    {
        private readonly ParkingGarageService _parkingGarageService;

        public AdminController(ParkingGarageService parkingGarageService)
        {
            _parkingGarageService = parkingGarageService;
        }

        public async Task<IActionResult> ParkingGarages()
        {
            var parkinggarages = await _parkingGarageService.GetAllParkingGarages();
            return View(parkinggarages);
        }

        public async Task<IActionResult> EditParkingGarage(Guid? id)
        {
            if(id == null)
            {
                return View("ParkingGarageDetail", null);
            }

            var parkingGarage = await _parkingGarageService.GetParkingGarageById(id.Value);
            if (parkingGarage == null)
            {
                return NotFound();
            }
            return View("ParkingGarageDetail",parkingGarage);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveParkingGarage(ParkingGarageModel model)
        {
            // 1. Check if the submitted form data is valid
            if (!ModelState.IsValid)
            {
                // If validation fails, return the user to the form so they can fix errors
                return View("ParkingGarageDetail", model);
            }

            // 2. Call your single save method in the service
            await _parkingGarageService.SaveParkingGarage(model);

            // 3. Redirect back to the list of parking garages
            return RedirectToAction(nameof(ParkingGarages));
        }
    }
}
