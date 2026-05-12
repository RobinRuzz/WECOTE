using Microsoft.EntityFrameworkCore;
using BuisnessLogic.Data;
using WECOTE_Web_App.BuisnessLogic.Models.ParkingGarage;
using WECOTE_Web_App.BuisnessLogic.Models.ParkingSpace;

namespace BuisnessLogic.Services
{
    public class ParkingGarageService
    {
        private readonly ApplicationDbContext _context;

        public ParkingGarageService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<ParkingGarageModel>> GetAllParkingGarages()
        {
            return await _context.ParkingGarages
                           .Include(pg => pg.ParkingSpaces)
                           .ThenInclude(ps => ps.Bookings)
                           .ToListAsync();
        }

        public async Task<ParkingGarageModel> GetParkingGarageById(Guid id)
        {
            return await _context.ParkingGarages
                           .Include(ps => ps.ParkingSpaces)
                           .SingleAsync(ps => ps.Id == id);
        }

        public async Task SaveParkingGarage(ParkingGarageModel model)
        {
            // If the Id is empty, it's a new parking garage
            if (model.Id == Guid.Empty)
            {
                // Generate a new Guid for the new record
                model.Id = Guid.NewGuid();
                _context.ParkingGarages.Add(model);
            }
            else
            {
                // It already exists, so we update it
                _context.ParkingGarages.Update(model);
            }

            // Save changes to the database
            await _context.SaveChangesAsync();
        }
    }
}
