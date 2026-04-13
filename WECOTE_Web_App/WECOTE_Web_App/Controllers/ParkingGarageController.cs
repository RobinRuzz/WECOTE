using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WECOTE_Web_App.Data;

[Authorize]
public class ParkingGarageController : Controller
{
    private readonly ApplicationDbContext dbContext;

    // DIESER TEIL FEHLT:
    public ParkingGarageController(ApplicationDbContext context)
    {
        dbContext = context;
    }

    public IActionResult Index()
    {
        // Jetzt ist dbContext nicht mehr null!
        var parkingGarages = dbContext.ParkingGarages.ToList();
        return View(parkingGarages);
    }
}