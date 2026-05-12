using BuisnessLogic.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WECOTE_Web_App.BuisnessLogic.Services;

namespace WECOTE_Web_App.Api.Controllers
{
    [Authorize]
    public class BookingController : Controller
    {
        private readonly ParkingGarageService parkingGarageService;
        private readonly BookingService bookingService;
        private readonly UserManager<IdentityUser> userManager;

        public BookingController(ParkingGarageService parkingGarageService, BookingService bookingService, UserManager<IdentityUser> userManager)
        {
            this.parkingGarageService = parkingGarageService;
            this.bookingService = bookingService;
            this.userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var parkinggarages = await parkingGarageService.GetAllParkingGarages();
            return View(parkinggarages);
        }

        public async Task<IActionResult> CreateBooking(Guid id)
        {
            var parkinggarage = await parkingGarageService.GetParkingGarageById(id);
            return View("BookingDetail", parkinggarage);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Guid ParkingGarageId, DateTime StartTime, DateTime EndTime, bool NeedsHandicapped, bool NeedsWallbox, bool NeedsSmallSpace)
        {
            var currentUser = await userManager.GetUserAsync(User);
            string userId = await userManager.GetUserIdAsync(currentUser!);           // Service aufrufen
            bool success = await bookingService.CreateBooking(ParkingGarageId, userId, StartTime, EndTime, NeedsHandicapped, NeedsWallbox, NeedsSmallSpace);

            if (!success)
            {
                // Fehlermeldung für die View speichern
                TempData["ErrorMessage"] = "Leider wurde kein Parkplatz gefunden, der Ihren angegebenen Kriterien entspricht.";

                // Zurück zur Buchungsseite leiten, damit der Nutzer die Kriterien ändern kann
                return RedirectToAction("CreateBooking", new { id = ParkingGarageId });
            }

            // Optional: Eine Erfolgsmeldung für die Home-View setzen
            TempData["SuccessMessage"] = "Parkplatz erfolgreich gebucht!";

            // Bei Erfolg auf die Home-View umleiten (Controller "Home", Action "Index")
            return RedirectToAction("Index", "Home");
        }

        // BookingController.cs
        [Authorize]
        public async Task<IActionResult> MyBookings()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var bookings = await bookingService.GetBookingsForUser(userId!);
            return View(bookings);
        }
    }
}
