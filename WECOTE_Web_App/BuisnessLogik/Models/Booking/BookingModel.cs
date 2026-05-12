using WECOTE_Web_App.BuisnessLogic.Models.ParkingSpace;

namespace WECOTE_Web_App.BuisnessLogic.Models.Booking
{
    public class BookingModel
    {
        public Guid Id { get; set; }

        public DateTime Start { get; set; }

        public DateTime End { get; set; }

        public Guid ParkingSpaceId { get; set; }

        public ParkingSpaceModel ParkingSpace { get; set; } = null!;

        public string UserId { get; set; } = null!;
    }
}
