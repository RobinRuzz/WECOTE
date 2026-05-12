using WECOTE_Web_App.BuisnessLogic.Models.Booking;
using WECOTE_Web_App.BuisnessLogic.Models.Enums;
using WECOTE_Web_App.BuisnessLogic.Models.ParkingGarage;

namespace WECOTE_Web_App.BuisnessLogic.Models.ParkingSpace
{
    public class ParkingSpaceModel
    {
        public Guid Id { get; set; }

        public ParkingSpaceState ParkingSpaceState { get; set; }

        public int ParkingSpaceNumber { get; set; }

        public bool HasWallBox { get; set; }

        public bool IsHandicapped { get; set; }

        public bool IsSmallSpace { get; set; }

        public Guid ParkingGarageId { get; set; }

        public ParkingGarageModel ParkingGarage { get; set; } = null!;

        public List<BookingModel> Bookings { get; set; } = new List<BookingModel>();

    }
}
