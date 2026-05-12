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
            // 1. SICHERER WEG: Die UserId direkt aus dem Cookie lesen (schützt vor Crashes nach DB-Resets)
            string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Falls der User nicht richtig eingeloggt ist, zum Login schicken
            if (string.IsNullOrEmpty(userId))
            {
                return Redirect("/Identity/Account/Login");
            }

            // 2. DER POSTGRES-FIX: Dem Datum zwingend den UTC-Stempel aufdrücken!
            // Npgsql (Postgres) stürzt sofort mit einem 500er Fehler ab, wenn das Datum "Unspecified" ist.
            DateTime utcStartTime = DateTime.SpecifyKind(StartTime, DateTimeKind.Utc);
            DateTime utcEndTime = DateTime.SpecifyKind(EndTime, DateTimeKind.Utc);

            // 3. Service aufrufen -> WICHTIG: Wir übergeben jetzt die neuen UTC-Zeiten!
            bool success = await bookingService.CreateBooking(
                ParkingGarageId,
                userId,
                utcStartTime,
                utcEndTime,
                NeedsHandicapped,
                NeedsWallbox,
                NeedsSmallSpace
            );

            if (!success)
            {
                // Fehlermeldung
                TempData["ErrorMessage"] = "Leider wurde kein Parkplatz gefunden, der Ihren Kriterien entspricht.";
                return RedirectToAction("CreateBooking", new { id = ParkingGarageId });
            }

            // Erfolgsmeldung
            TempData["SuccessMessage"] = "Parkplatz erfolgreich gebucht!";
            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> MyBookings()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var bookings = await bookingService.GetBookingsForUser(userId!);
            return View(bookings);
        }
    }
}
