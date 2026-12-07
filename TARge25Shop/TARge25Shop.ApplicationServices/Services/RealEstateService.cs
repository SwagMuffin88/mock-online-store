using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using TARge25Shop.Core;
using TARge25Shop.Core.Domain;
using TARge25Shop.Core.Dto;
using TARge25Shop.Data;

namespace TARge25Shop.ApplicationServices.Services
{
    public class RealEstateServices : IRealEstateServices
    {
        private readonly TARge25ShopContext _dbContext;

        public RealEstateServices
            (
                TARge25ShopContext dbContext
            )
        {
            _dbContext = dbContext;
        }

        public async Task<RealEstate> Create(RealEstateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Location) || string.IsNullOrWhiteSpace(dto.BuildingType))
                return null;
            
            var realEstate = new RealEstate();

            realEstate.Id = Guid.NewGuid();
            realEstate.AreaCode = dto.AreaCode;
            realEstate.Location = dto.Location;
            realEstate.NrOfRooms = dto.NrOfRooms;
            realEstate.BuildingType = dto.BuildingType;
            realEstate.CreatedAt = DateTime.Now;
            realEstate.ModifiedAt = DateTime.Now;

            try
            {
                _dbContext.RealEstates.Add(realEstate);
                await _dbContext.SaveChangesAsync();
                
                return realEstate;
            }
            catch (ArgumentException e)
            {
                Console.WriteLine($"Error saving new real estate: {e.Message}");
                return null;
            }
        }

        public async Task<RealEstate> Update(RealEstateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Location) || string.IsNullOrWhiteSpace(dto.BuildingType))
                return null;

            var realEstate = new RealEstate();

            realEstate.Id = dto.Id;
            realEstate.AreaCode = dto.AreaCode;
            realEstate.Location = dto.Location;
            realEstate.NrOfRooms = dto.NrOfRooms;
            realEstate.BuildingType = dto.BuildingType;
            realEstate.CreatedAt = dto.CreatedAt;
            realEstate.ModifiedAt = DateTime.Now;

            try
            {
                _dbContext.RealEstates.Update(realEstate);
                await _dbContext.SaveChangesAsync();

                return realEstate;
            }
            catch (ArgumentException e)
            {
                Console.WriteLine($"Error updating new real estate: {e.Message}");
                return null;
            }
        }

        public async Task<RealEstate?> DetailAsync(Guid id)
        {
            return await _dbContext.RealEstates
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<RealEstate?> Delete(Guid id)
        {
            var result = await DetailAsync(id);
            
            if (result == null)
                return null;

            try
            {
                _dbContext.RealEstates.Remove(result);
                await _dbContext.SaveChangesAsync();
                
                return result;
            }
            catch (Exception e)
            {
                Debug.WriteLine("Exception:  " + e.Message);
                return null;
            }
            
        }
    }
}