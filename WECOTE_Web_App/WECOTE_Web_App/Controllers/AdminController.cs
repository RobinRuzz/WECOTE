using BuisnessLogic.Services;
using Microsoft.AspNetCore.Mvc;
using WECOTE_Web_App.Attributes;
using WECOTE_Web_App.BuisnessLogic.Models.ParkingGarage;
using WECOTE_Web_App.BuisnessLogic.Models.ParkingSpace;
using WECOTE_Web_App.BuisnessLogic.Services;

namespace WECOTE_Web_App.Api.Controllers
{
    public class AdminController : Controller
    {
        private readonly ParkingGarageService _parkingGarageService;
        private readonly ParkingSpaceService _parkingSpaceService;
        private readonly BookingService _bookingService;

        public AdminController(ParkingGarageService parkingGarageService, ParkingSpaceService parkingSpaceService, BookingService bookingService)
        {
            _parkingGarageService = parkingGarageService;
            _parkingSpaceService = parkingSpaceService;
            _bookingService = bookingService;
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

        public async Task<IActionResult> EditParkingSpace(Guid? id, Guid parkingGarageId)
        {
            if (id == null)
            {
                // Neuer Parkplatz
                return View("ParkingSpaceDetail", new ParkingSpaceModel { ParkingGarageId = parkingGarageId });
            }

            var parkingSpace = await _parkingSpaceService.GetParkingSpaceById(id.Value);
            if (parkingSpace == null)
            {
                return NotFound();
            }
            return View("ParkingSpaceDetail", parkingSpace);
        }

        // NEU: Parkplatz speichern
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveParkingSpace(ParkingSpaceModel model)
        {
            // Wir ignorieren die Validierung der Navigations-Eigenschaften, da diese beim Speichern nicht aus dem Formular kommen
            ModelState.Remove("ParkingGarage");
            ModelState.Remove("Bookings");

            if (!ModelState.IsValid)
            {
                return View("ParkingSpaceDetail", model);
            }

            await _parkingSpaceService.SaveParkingSpace(model);

            // Nach dem Speichern leiten wir zurück zum Parkhaus!
            return RedirectToAction(nameof(EditParkingGarage), new { id = model.ParkingGarageId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeletePastBookings()
        {
            int count = await _bookingService.DeletePastBookings();

            if (count > 0)
            {
                TempData["SuccessMessage"] = $"{count} veraltete Buchung(en) wurden erfolgreich aus der Datenbank gelöscht.";
            }
            else
            {
                TempData["InfoMessage"] = "Es wurden keine veralteten Buchungen zum Löschen gefunden.";
            }

            return RedirectToAction(nameof(ParkingGarages));
        }
    }
}
    