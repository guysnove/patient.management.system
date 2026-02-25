// PatientRepository.cs — The specialized repository for Patients.
// Extends the generic Repository<Patient> with patient-specific queries.

using Microsoft.EntityFrameworkCore;
using PatientManagement.Domain.Entities;
using PatientManagement.Domain.Interfaces;
using PatientManagement.Infrastructure.Data;

namespace PatientManagement.Infrastructure.Repositories
{
    public class PatientRepository : Repository<Patient>, IPatientRepository
    {
        public PatientRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<Patient>> SearchByNameAsync(string searchTerm)
        {
            var lowerSearch = searchTerm.ToLower();

            // EF.Functions.Like() translates to SQL's LIKE operator.
            // This does a case-insensitive search on first name OR last name.
            return await _dbSet
                .AsNoTracking()
                .Where(p => p.FirstName.ToLower().Contains(lowerSearch) ||
                            p.LastName.ToLower().Contains(lowerSearch))
                .OrderBy(p => p.LastName)
                .ThenBy(p => p.FirstName)
                .ToListAsync();
        }

        public async Task<Patient?> GetByIdWithDetailsAsync(Guid id)
        {
            // .Include() tells EF Core to perform a SQL JOIN and load related entities.
            // Without Include, patient.Appointments would be an empty list.
            //
            // The generated SQL looks something like:
            // SELECT p.*, a.*, m.*
            // FROM "Patients" p
            // LEFT JOIN "Appointments" a ON a."PatientId" = p."Id"
            // LEFT JOIN "MedicalRecords" m ON m."PatientId" = p."Id"
            // WHERE p."Id" = @id
            return await _dbSet
                .Include(p => p.Appointments.OrderByDescending(a => a.AppointmentDate))
                .Include(p => p.MedicalRecords.OrderByDescending(m => m.RecordDate))
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<(IEnumerable<Patient> Patients, int TotalCount)> GetPaginatedAsync(
            int page, int pageSize, string? searchTerm = null)
        {
            // Start building the query. EF Core uses "deferred execution" —
            // the SQL isn't sent to the database until ToListAsync() is called.
            // This lets us build up a complex query piece by piece.
            IQueryable<Patient> query = _dbSet.AsNoTracking();

            // Apply search filter if provided.
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var lowerSearch = searchTerm.ToLower();
                query = query.Where(p =>
                    p.FirstName.ToLower().Contains(lowerSearch) ||
                    p.LastName.ToLower().Contains(lowerSearch) ||
                    p.Email.ToLower().Contains(lowerSearch) ||
                    p.Phone.Contains(searchTerm));
            }

            // Get total count BEFORE pagination (needed for "Page 3 of 15" display).
            var totalCount = await query.CountAsync();

            // Apply pagination using Skip and Take.
            // Skip = how many records to jump over (page 3, size 10 → skip 20)
            // Take = how many records to return (the page size)
            var patients = await query
                .OrderBy(p => p.LastName)
                .ThenBy(p => p.FirstName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (patients, totalCount);
        }
    }
}
