// Repository.cs — The GENERIC repository implementation.
// This is the concrete class that actually talks to PostgreSQL via Entity Framework Core.
//
// Remember the IRepository<T> interface from the Domain layer?
// That interface said "these methods must exist." This class says "here's HOW they work."
// The services only know about the interface, not this class. That's Dependency Inversion.

using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PatientManagement.Domain.Entities;
using PatientManagement.Domain.Interfaces;
using PatientManagement.Infrastructure.Data;

namespace PatientManagement.Infrastructure.Repositories
{
    // The "where T : BaseEntity" constraint means this repository only works
    // with classes that inherit from BaseEntity. This ensures every entity
    // has Id, CreatedAt, and UpdatedAt properties.
    public class Repository<T> : IRepository<T> where T : BaseEntity
    {
        protected readonly AppDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public Repository(AppDbContext context)
        {
            _context = context;
            // Set<T>() returns the DbSet for the entity type T.
            // If T is Patient, this gives us _context.Patients.
            _dbSet = context.Set<T>();
        }

        public async Task<T?> GetByIdAsync(Guid id)
        {
            // FindAsync is optimized: it first checks EF Core's local cache
            // before hitting the database. If the entity was already loaded
            // in this context, it returns the cached version instantly.
            return await _dbSet.FindAsync(id);
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            // AsNoTracking() tells EF Core NOT to track these entities for changes.
            // This is faster for read-only queries because EF Core doesn't need
            // to keep a copy of each entity to detect changes later.
            return await _dbSet.AsNoTracking().ToListAsync();
        }

        public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            // Where() filters the query. EF Core translates this C# expression
            // into a SQL WHERE clause. For example:
            // FindAsync(p => p.LastName == "Smith")
            // becomes: SELECT * FROM "Patients" WHERE "LastName" = 'Smith'
            return await _dbSet.AsNoTracking().Where(predicate).ToListAsync();
        }

        public async Task<T> AddAsync(T entity)
        {
            // AddAsync marks the entity as "Added" in EF Core's change tracker.
            // The actual INSERT INTO SQL isn't executed until SaveChangesAsync().
            await _dbSet.AddAsync(entity);
            return entity;
        }

        public Task UpdateAsync(T entity)
        {
            // Update marks ALL properties of the entity as "Modified."
            // EF Core will generate an UPDATE SQL statement for all columns.
            _dbSet.Update(entity);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(T entity)
        {
            // Remove marks the entity as "Deleted" in the change tracker.
            // The actual DELETE SQL runs on SaveChangesAsync().
            _dbSet.Remove(entity);
            return Task.CompletedTask;
        }

        public async Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate)
        {
            // AnyAsync is more efficient than getting the full entity
            // because it translates to: SELECT EXISTS(SELECT 1 FROM ... WHERE ...)
            return await _dbSet.AnyAsync(predicate);
        }

        public async Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null)
        {
            if (predicate == null)
                return await _dbSet.CountAsync();
            return await _dbSet.CountAsync(predicate);
        }
    }
}
