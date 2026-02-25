// IPatientRepository.cs — A SPECIALIZED repository just for Patients.
// 
// "Wait, why do we need this if we already have IRepository<Patient>?"
// Great question! The generic IRepository gives us basic CRUD operations
// (Create, Read, Update, Delete). But patients have SPECIFIC queries that
// don't apply to other entities, like "search by name" or "get patients 
// with their appointments loaded."
//
// This follows the Interface Segregation Principle (the "I" in SOLID):
// Keep interfaces focused and specific rather than one giant interface
// that tries to do everything.

using PatientManagement.Domain.Entities;

namespace PatientManagement.Domain.Interfaces
{
    public interface IPatientRepository : IRepository<Patient>
    {
        // Search patients by name (first or last name contains the search term).
        // This is a common UI requirement — the search bar on the patients page.
        Task<IEnumerable<Patient>> SearchByNameAsync(string searchTerm);

        // Get a patient with ALL their related data loaded.
        // Without this, EF Core uses "lazy loading" and only loads the Patient's
        // own columns. If you try to access patient.Appointments, it would be empty!
        // "Eager loading" (using .Include()) tells EF Core to load related data
        // in the same database query using SQL JOINs.
        Task<Patient?> GetByIdWithDetailsAsync(Guid id);

        // Get patients with pagination (for the list page in the UI).
        // "Pagination" means loading data in chunks (page 1 = records 1-10,
        // page 2 = records 11-20, etc.) instead of loading ALL records at once.
        // This is critical for performance — imagine loading 100,000 patients at once!
        Task<(IEnumerable<Patient> Patients, int TotalCount)> GetPaginatedAsync(
            int page, int pageSize, string? searchTerm = null);
    }
}
