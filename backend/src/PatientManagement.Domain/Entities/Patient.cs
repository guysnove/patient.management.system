// Patient.cs — The central entity of our entire system.
// A Patient represents a person receiving healthcare services.
// Notice how this entity contains ONLY data and business rules — 
// it knows nothing about databases, HTTP, or UI. This is the 
// "Domain Layer" principle: your core business objects are pure C# classes
// with no dependencies on external frameworks.

namespace PatientManagement.Domain.Entities
{
    public class Patient : BaseEntity
    {
        // ===== Personal Information =====
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; } = string.Empty;

        // ===== Contact Information =====
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string ZipCode { get; set; } = string.Empty;

        // ===== Insurance Information =====
        // In real healthcare systems, insurance data is critical for billing.
        public string InsuranceProvider { get; set; } = string.Empty;
        public string InsurancePolicyNumber { get; set; } = string.Empty;

        // ===== Emergency Contact =====
        public string EmergencyContactName { get; set; } = string.Empty;
        public string EmergencyContactPhone { get; set; } = string.Empty;

        // ===== Relationships =====
        
        // Which user registered this patient into the system.
        // This is a "Foreign Key" — it points to a record in the Users table.
        public Guid CreatedById { get; set; }
        public User CreatedBy { get; set; } = null!;

        // A patient can have many appointments (one-to-many relationship).
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

        // A patient can have many medical records (one-to-many relationship).
        public ICollection<MedicalRecord> MedicalRecords { get; set; } = new List<MedicalRecord>();

        // ===== Computed Property (Business Logic in the Domain) =====
        // This is an example of keeping business logic in the Domain layer.
        // "How old is this patient?" is a business question, so the answer belongs here.
        public int Age => DateTime.Today.Year - DateOfBirth.Year -
            (DateTime.Today.DayOfYear < DateOfBirth.DayOfYear ? 1 : 0);

        // Full name is used frequently, so we compute it here.
        public string FullName => $"{FirstName} {LastName}";
    }
}
