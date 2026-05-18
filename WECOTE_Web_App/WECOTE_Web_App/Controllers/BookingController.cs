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
            if (StartTime < DateTime.Now.AddMinutes(-3))
            {
                TempData["ErrorMessage"] = "Das Startdatum darf nicht in der Vergangenheit liegen.";
                return RedirectToAction("CreateBooking", new { id = ParkingGarageId });
            }

            if (StartTime >= EndTime)
            {
                TempData["ErrorMessage"] = "Das Startdatum muss zwingend vor dem Enddatum liegen.";
                return RedirectToAction("CreateBooking", new { id = ParkingGarageId });
            }

            // TimeSpan berechnet automatisch die Differenz zwischen zwei Zeiten
            TimeSpan duration = EndTime - StartTime;
            if (duration.TotalDays > 5)
            {
                TempData["ErrorMessage"] = "Eine Buchung darf maximal 5 Tage am Stück dauern.";
                return RedirectToAction("CreateBooking", new { id = ParkingGarageId });
            }

            string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return Redirect("/Identity/Account/Login");
            }
            DateTime utcStartTime = DateTime.SpecifyKind(StartTime, DateTimeKind.Utc);
            DateTime utcEndTime = DateTime.SpecifyKind(EndTime, DateTimeKind.Utc);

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
                TempData["ErrorMessage"] = "Leider wurde kein Parkplatz gefunden, der Ihren Kriterien entspricht.";
                return RedirectToAction("CreateBooking", new { id = ParkingGarageId });
            }

            TempData["SuccessMessage"] = "Parkplatz erfolgreich gebucht!";
            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> MyBookings()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var bookings = await bookingService.GetBookingsForUser(userId!);
            return View(bookings);
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(Guid id)
        {
            string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Redirect("/Identity/Account/Login");
            }

            bool success = await bookingService.CancelBooking(id, userId);

            if (success)
            {
                TempData["SuccessMessage"] = "Die Buchung wurde erfolgreich storniert.";
            }
            else
            {
                TempData["ErrorMessage"] = "Die Buchung konnte nicht storniert werden (evtl. existiert sie nicht mehr).";
            }

            return RedirectToAction("MyBookings");
        }
    }
}
