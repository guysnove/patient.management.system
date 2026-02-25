// BaseEntity.cs — Every entity in our system inherits from this class.
// This follows the DRY principle (Don't Repeat Yourself): instead of putting
// Id, CreatedAt, UpdatedAt in every single entity, we put them here ONCE,
// and all entities automatically get these properties through inheritance.

namespace PatientManagement.Domain.Entities
{
    public abstract class BaseEntity
    {
        // Every record in our database needs a unique identifier.
        // We use Guid (Globally Unique Identifier) instead of auto-incrementing integers
        // because Guids are unique across ALL tables and ALL databases everywhere.
        // This is important for microservices where different services have different databases.
        public Guid Id { get; set; }

        // Track when this record was first created.
        // Useful for auditing ("When was this patient registered?")
        public DateTime CreatedAt { get; set; }

        // Track when this record was last modified.
        // Useful for conflict detection ("Has someone else edited this while I was working on it?")
        public DateTime UpdatedAt { get; set; }
    }
}
