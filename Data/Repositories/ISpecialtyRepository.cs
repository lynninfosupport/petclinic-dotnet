using PetClinic.Models;

namespace PetClinic.Data.Repositories
{
    /// <summary>
    /// Repository interface for Specialty entities.
    /// </summary>
    public interface ISpecialtyRepository
    {
        /// <summary>
        /// Retrieve all Specialties from the data store.
        /// </summary>
        /// <returns>All specialties</returns>
        Task<IEnumerable<Specialty>> FindAllAsync();

        /// <summary>
        /// Retrieve a Specialty from the data store by id.
        /// </summary>
        /// <param name="id">The id to search for</param>
        /// <returns>The specialty if found, null otherwise</returns>
        Task<Specialty?> FindByIdAsync(int id);

        /// <summary>
        /// Save a Specialty to the data store, either inserting or updating.
        /// </summary>
        /// <param name="specialty">The specialty to save</param>
        /// <returns>The saved specialty</returns>
        Task<Specialty> SaveAsync(Specialty specialty);

        /// <summary>
        /// Delete a Specialty from the data store.
        /// </summary>
        /// <param name="id">The id of the specialty to delete</param>
        /// <returns>True if deleted, false otherwise</returns>
        Task<bool> DeleteAsync(int id);
    }
}