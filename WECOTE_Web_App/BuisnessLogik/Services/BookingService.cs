using BuisnessLogic.Data;
using BuisnessLogic.Services;
using Microsoft.EntityFrameworkCore;
using WECOTE_Web_App.BuisnessLogic.Models.Booking;
using WECOTE_Web_App.BuisnessLogic.Models.ParkingSpace;
// ... (deine anderen Usings)

namespace WECOTE_Web_App.BuisnessLogic.Services
{
    public class BookingService
    {
        private readonly ApplicationDbContext _context;
        private readonly ParkingSpaceService _parkingSpaceService;

        public BookingService(ApplicationDbContext context, ParkingSpaceService parkingSpaceService)
        {
            _context = context;
            _parkingSpaceService = parkingSpaceService;
        }

        // Rückgabetyp von Task auf Task<bool> geändert
        public async Task<bool> CreateBooking(Guid parkingGarageId, string userId, DateTime startTime, DateTime endTime, bool needsHandicapped, bool needsWallbox, bool needsSmallSpace)
        {
            ParkingSpaceModel? parkingSpace = await _parkingSpaceService.GetParkingSpace(parkingGarageId, startTime, endTime, needsHandicapped, needsWallbox, needsSmallSpace);

            if (parkingSpace == null)
            {
                // Keinen passenden Platz gefunden -> false zurückgeben
                return false;
            }

            var booking = new BookingModel
            {
                Id = Guid.NewGuid(),
                ParkingSpaceId = parkingSpace.Id,
                Start = startTime,
                End = endTime,
                UserId = userId
            };

            parkingSpace.Bookings.Add(booking);

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            // Erfolgreich gebucht -> true zurückgeben
            return true;
        }

        public async Task<List<BookingModel>> GetBookingsForUser(string userId)
        {
            var now = DateTime.Now;
            var bookings = _context.Bookings
                .Include(b => b.ParkingSpace)
                .ThenInclude(ps => ps.ParkingGarage)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.Start)
                .ToListAsync();


            return bookings.Result.Where(b => b.End <= now).ToList();
        }

        public async Task<bool> CancelBooking(Guid bookingId, string userId)
        {
            // Suche die Buchung. Die Bedingung b.UserId == userId ist ein wichtiger
            // Sicherheitscheck, damit niemand fremde Buchungen löschen kann!
            var booking = await _context.Bookings
                .FirstOrDefaultAsync(b => b.Id == bookingId && b.UserId == userId);

            if (booking == null)
            {
                return false; // Buchung nicht gefunden oder gehört wem anders
            }

            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<int> DeletePastBookings()
        {
            // Alle Buchungen holen, die bereits beendet sind
            var pastBookings = await _context.Bookings
                .Where(b => b.End < DateTime.UtcNow.AddHours(2))
                .ToListAsync();

            int deletedCount = pastBookings.Count;

            if (deletedCount > 0)
            {
                _context.Bookings.RemoveRange(pastBookings);
                await _context.SaveChangesAsync();
            }

            return deletedCount;
        }
    }
}