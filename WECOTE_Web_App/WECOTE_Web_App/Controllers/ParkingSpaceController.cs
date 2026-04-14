using BuisnessLogic.Services;
using Microsoft.AspNetCore.Mvc;

public class ParkingSpaceController : Controller
{
    private readonly ParkingSpaceService parkingSpaceService;


    public ParkingSpaceController(ParkingSpaceService parkingSpaceService)
    {
        this.parkingSpaceService = parkingSpaceService;
    }

    public IActionResult Index(Guid garageId) // Der Parameter-Name muss übereinstimmen!
    {
        // Wir filtern die Parkplätze nach der GarageId
        var spaces = parkingSpaceService.GetParkingSpaces(garageId);

        return View(spaces);
    }
}