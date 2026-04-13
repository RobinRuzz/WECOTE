namespace WECOTE_Web_App.Models
{
    public class ParkingGarageModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public ICollection<ParkingSpaceModel> ParkingSpaces { get; set; } = new List<ParkingSpaceModel>();
    }
}
