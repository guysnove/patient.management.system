// Enums.cs — Enums (short for "enumerations") define a fixed set of named values.
// Instead of using magic strings like "Scheduled" or "Cancelled" scattered throughout
// your code (which are easy to misspell), enums give you a type-safe, IDE-friendly
// way to represent a fixed set of options.

namespace PatientManagement.Domain.Enums
{
    // Every appointment goes through a lifecycle:
    // Scheduled → Confirmed → InProgress → Completed
    //                                    → Cancelled (can happen at any stage)
    //                                    → NoShow (patient didn't show up)
    public enum AppointmentStatus
    {
        Scheduled,
        Confirmed,
        InProgress,
        Completed,
        Cancelled,
        NoShow
    }

    // Different types of medical appointments require different
    // durations, preparation, and resources.
    public enum AppointmentType
    {
        General,
        FollowUp,
        Emergency,
        Specialist,
        LabWork,
        Imaging
    }

    // User roles determine what actions a user can perform.
    // This is "Role-Based Access Control" (RBAC) — one of the most
    // common authorization patterns in enterprise software.
    public enum UserRole
    {
        Admin,          // Can do everything, including delete records
        Doctor,         // Can create medical records, manage appointments
        Nurse,          // Can view patients, manage appointments
        Receptionist    // Can register patients, schedule appointments
    }
}
