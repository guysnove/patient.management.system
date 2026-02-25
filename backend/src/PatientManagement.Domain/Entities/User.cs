// User.cs — Represents someone who can log into our system.
// Users have different roles (Admin, Doctor, Nurse, Receptionist) which determine
// what they're allowed to do. This is called "Role-Based Access Control" (RBAC).

namespace PatientManagement.Domain.Entities
{
    public class User : BaseEntity
    {
        // Email is used as the username for login.
        // We'll enforce uniqueness in the database layer.
        public string Email { get; set; } = string.Empty;

        // NEVER store passwords as plain text! We store a "hash" instead.
        // Hashing is a one-way transformation: you can turn a password INTO a hash,
        // but you can't turn a hash BACK into a password. When a user logs in,
        // we hash what they typed and compare it to the stored hash.
        public string PasswordHash { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;

        // Role determines permissions. We store it as a string for flexibility.
        // In a real system, you might use a separate Roles table for more complex permissions.
        public string Role { get; set; } = string.Empty;

        // A user can have many patients they've registered into the system.
        // This is a "navigation property" — Entity Framework uses this to
        // understand the one-to-many relationship between Users and Patients.
        public ICollection<Patient> CreatedPatients { get; set; } = new List<Patient>();
    }
}
