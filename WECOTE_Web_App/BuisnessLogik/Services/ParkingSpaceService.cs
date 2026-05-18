using BuisnessLogic.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using WECOTE_Web_App.BuisnessLogic.Models.ParkingSpace;

namespace BuisnessLogic.Services
{
    public class ParkingSpaceService
    {
        private readonly ApplicationDbContext _context;

        public ParkingSpaceService(ApplicationDbContext _context)
        {
            this._context = _context;
        }

        public async Task<List<ParkingSpaceModel>> GetParkingSpaces(Guid parkingGarageId)
        {
            return await _context.ParkingSpaces.Where(parkingSpace => parkingSpace.ParkingGarageId == parkingGarageId).ToListAsync();
        }

        public async Task<ParkingSpaceModel?> GetParkingSpace(Guid parkingGarageId, DateTime startTime, DateTime endTime, bool needsHandicapped, bool needsWallbox, bool needsSmallSpace)
        {
            return await _context.ParkingSpaces.Where(parkingSpace => parkingSpace.ParkingGarageId == parkingGarageId &&
                                                                      parkingSpace.IsHandicapped == needsHandicapped &&
                                                                      parkingSpace.HasWallBox == needsWallbox &&
                                                                      parkingSpace.IsSmallSpace == needsSmallSpace &&
                                                                      !parkingSpace.Bookings.Any(b => b.Start <= endTime && b.End >= startTime))
                                                .Include(ps => ps.Bookings)
                                               .FirstOrDefaultAsync();
        }

        public async Task<ParkingSpaceModel?> GetParkingSpaceById(Guid id)
        {
            return await _context.ParkingSpaces.FindAsync(id);
        }

        public async Task SaveParkingSpace(ParkingSpaceModel model)
        {
            if (model.Id == Guid.Empty)
            {
                model.Id = Guid.NewGuid();
                _context.ParkingSpaces.Add(model);
            }
            else
            {
                _context.ParkingSpaces.Update(model);
            }

            await _context.SaveChangesAsync();
        }
    }
}
