using Microsoft.AspNetCore.Mvc;
using WECOTE_Web_App.Data;

public class ParkingSpaceController : Controller
{
    private readonly ApplicationDbContext _context;

    public ParkingSpaceController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index(Guid garageId) // Der Parameter-Name muss übereinstimmen!
    {
        // Wir filtern die Parkplätze nach der GarageId
        var spaces = _context.ParkingSpaces
                             .Where(s => s.ParkingGarageId == garageId)
                             .ToList();

        return View(spaces);
    }
}