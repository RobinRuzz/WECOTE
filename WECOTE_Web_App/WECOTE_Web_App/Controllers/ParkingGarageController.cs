using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BuisnessLogic.Services;

[Authorize]
public class ParkingGarageController : Controller
{
    private readonly ParkingGarageService _parkingGarageService;

    public ParkingGarageController(ParkingGarageService parkingGarageService)
    {
        _parkingGarageService = parkingGarageService;
    }

    public IActionResult Index()
    {
        var parkingGarages = _parkingGarageService.GetAllParkingGarages();
        return View(parkingGarages);
    }
}