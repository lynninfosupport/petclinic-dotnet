using Microsoft.EntityFrameworkCore;
using PetClinic.Models;

namespace PetClinic.Data.Repositories
{
    /// <summary>
    /// Entity Framework Core implementation of the SpecialtyRepository interface.
    /// </summary>
    public class SpecialtyRepository : ISpecialtyRepository
    {
        private readonly PetClinicContext _context;

        public SpecialtyRepository(PetClinicContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Specialty>> FindAllAsync()
        {
            return await _context.Specialties
                .OrderBy(s => s.Name)
                .ToListAsync();
        }

        public async Task<Specialty?> FindByIdAsync(int id)
        {
            return await _context.Specialties
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<Specialty> SaveAsync(Specialty specialty)
        {
            if (specialty.IsNew)
            {
                _context.Specialties.Add(specialty);
            }
            else
            {
                _context.Specialties.Update(specialty);
            }
            
            await _context.SaveChangesAsync();
            return specialty;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var specialty = await FindByIdAsync(id);
            if (specialty == null)
            {
                return false;
            }

            _context.Specialties.Remove(specialty);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}