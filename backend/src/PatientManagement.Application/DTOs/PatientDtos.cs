// PatientDtos.cs — DTOs (Data Transfer Objects) are simple classes that carry
// data between layers. 
//
// "WHY NOT JUST USE THE Patient ENTITY DIRECTLY?"
// Three critical reasons:
//
// 1. SECURITY: Your Patient entity might have fields you don't want to expose
//    to the API consumer (like CreatedById or internal IDs). DTOs let you
//    control exactly what data goes in and out.
//
// 2. DECOUPLING: If you return your entity directly, your API contract is tied
//    to your database schema. Change a column name → your API breaks.
//    DTOs act as a buffer between your internal models and your public API.
//
// 3. VALIDATION: Input DTOs can have validation rules that don't belong on
//    the entity. For example, "FirstName is required" is an API concern,
//    not a domain rule.

namespace PatientManagement.Application.DTOs
{
    // ===== Used when CREATING a new patient (data coming IN from the user) =====
    public class CreatePatientDto
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string ZipCode { get; set; } = string.Empty;
        public string InsuranceProvider { get; set; } = string.Empty;
        public string InsurancePolicyNumber { get; set; } = string.Empty;
        public string EmergencyContactName { get; set; } = string.Empty;
        public string EmergencyContactPhone { get; set; } = string.Empty;
    }

    // ===== Used when UPDATING an existing patient =====
    // Same fields as Create, but we already have the ID from the URL.
    public class UpdatePatientDto
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string ZipCode { get; set; } = string.Empty;
        public string InsuranceProvider { get; set; } = string.Empty;
        public string InsurancePolicyNumber { get; set; } = string.Empty;
        public string EmergencyContactName { get; set; } = string.Empty;
        public string EmergencyContactPhone { get; set; } = string.Empty;
    }

    // ===== Used when RETURNING patient data to the API consumer (data going OUT) =====
    // Notice: No PasswordHash, no CreatedById — only what the consumer needs to see.
    public class PatientDto
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string ZipCode { get; set; } = string.Empty;
        public string InsuranceProvider { get; set; } = string.Empty;
        public string InsurancePolicyNumber { get; set; } = string.Empty;
        public string EmergencyContactName { get; set; } = string.Empty;
        public string EmergencyContactPhone { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    // ===== Used for the patients LIST page (less data than the full PatientDto) =====
    // When showing a list of 50 patients, you don't need every single field.
    // Sending less data = faster API responses = better user experience.
    public class PatientListDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string InsuranceProvider { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    // ===== Wrapper for paginated results =====
    public class PaginatedResult<T>
    {
        public IEnumerable<T> Items { get; set; } = Enumerable.Empty<T>();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasPreviousPage => Page > 1;
        public bool HasNextPage => Page < TotalPages;
    }
}
