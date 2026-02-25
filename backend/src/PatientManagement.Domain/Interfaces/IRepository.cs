// IRepository.cs — This is an INTERFACE, which is a CONTRACT that says
// "any class that implements me MUST provide these methods."
//
// This is the "D" in SOLID — Dependency Inversion Principle:
// High-level code (our services) depends on ABSTRACTIONS (interfaces),
// not on CONCRETE implementations (actual database code).
//
// WHY? Because tomorrow you might want to swap PostgreSQL for MongoDB,
// or use an in-memory database for testing. With interfaces, you just
// create a new implementation without changing any business logic code.
//
// The <T> is called a "generic type parameter." It means this interface
// works with ANY entity type. So IRepository<Patient> gives you patient methods,
// and IRepository<Appointment> gives you appointment methods — same contract,
// different data types. This avoids code duplication.

using System.Linq.Expressions;
using PatientManagement.Domain.Entities;

namespace PatientManagement.Domain.Interfaces
{
    public interface IRepository<T> where T : BaseEntity
    {
        // Get a single entity by its unique ID.
        // Returns null if not found — the "?" makes the return type "nullable."
        Task<T?> GetByIdAsync(Guid id);

        // Get ALL entities of this type.
        // Returns an IEnumerable (a collection you can loop through).
        Task<IEnumerable<T>> GetAllAsync();

        // Find entities that match a condition.
        // The Expression<Func<T, bool>> parameter is a LINQ predicate:
        // basically a function that takes an entity and returns true/false.
        // Example: patients.FindAsync(p => p.LastName == "Smith")
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);

        // Add a new entity to the database.
        Task<T> AddAsync(T entity);

        // Update an existing entity.
        Task UpdateAsync(T entity);

        // Delete an entity.
        Task DeleteAsync(T entity);

        // Check if any entity matches a condition.
        // Example: existsAsync(u => u.Email == "test@test.com")
        Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);

        // Count entities, optionally filtered by a condition.
        Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null);
    }
}
