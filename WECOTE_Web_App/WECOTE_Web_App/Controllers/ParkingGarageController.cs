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

    public async Task<IActionResult> Index()
    {
        var parkingGarages = await _parkingGarageService.GetAllParkingGarages();
        return View(parkingGarages);
    }


}