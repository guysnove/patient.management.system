// DbInitializer.cs — Populates the database with sample data on first run.
// 
// WHY SEED DATA?
// When you spin up the app for the first time, the database is completely empty.
// Having sample data lets you immediately see the app working, test features,
// and demonstrate the system to stakeholders. In production, you'd typically
// only seed essential data like default admin accounts and lookup values.

using PatientManagement.Domain.Entities;

namespace PatientManagement.Infrastructure.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            // Only seed if the database is empty (no users exist yet).
            // This prevents duplicate data if the app restarts.
            if (context.Users.Any()) return;

            // ===== Create default users =====
            var adminUser = new User
            {
                Id = Guid.NewGuid(),
                Email = "admin@hospital.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                FirstName = "System",
                LastName = "Administrator",
                Role = "Admin",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var doctorUser = new User
            {
                Id = Guid.NewGuid(),
                Email = "dr.smith@hospital.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Doctor123!"),
                FirstName = "Sarah",
                LastName = "Smith",
                Role = "Doctor",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var nurseUser = new User
            {
                Id = Guid.NewGuid(),
                Email = "nurse.jones@hospital.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Nurse123!"),
                FirstName = "Michael",
                LastName = "Jones",
                Role = "Nurse",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            context.Users.AddRange(adminUser, doctorUser, nurseUser);

            // ===== Create sample patients =====
            var patients = new List<Patient>
            {
                new()
                {
                    Id = Guid.NewGuid(), FirstName = "John", LastName = "Doe",
                    DateOfBirth = new DateTime(1985, 3, 15, 0, 0, 0, DateTimeKind.Utc), Gender = "Male",
                    Email = "john.doe@email.com", Phone = "(555) 123-4567",
                    Address = "123 Main Street", City = "Springfield", State = "IL", ZipCode = "62701",
                    InsuranceProvider = "Blue Cross Blue Shield", InsurancePolicyNumber = "BCBS-2024-001",
                    EmergencyContactName = "Jane Doe", EmergencyContactPhone = "(555) 123-4568",
                    CreatedById = adminUser.Id, CreatedAt = DateTime.UtcNow.AddDays(-30), UpdatedAt = DateTime.UtcNow
                },
                new()
                {
                    Id = Guid.NewGuid(), FirstName = "Maria", LastName = "Garcia",
                    DateOfBirth = new DateTime(1992, 7, 22, 0, 0, 0, DateTimeKind.Utc), Gender = "Female",
                    Email = "maria.garcia@email.com", Phone = "(555) 234-5678",
                    Address = "456 Oak Avenue", City = "Portland", State = "OR", ZipCode = "97201",
                    InsuranceProvider = "Aetna", InsurancePolicyNumber = "AET-2024-042",
                    EmergencyContactName = "Carlos Garcia", EmergencyContactPhone = "(555) 234-5679",
                    CreatedById = adminUser.Id, CreatedAt = DateTime.UtcNow.AddDays(-25), UpdatedAt = DateTime.UtcNow
                },
                new()
                {
                    Id = Guid.NewGuid(), FirstName = "Robert", LastName = "Johnson",
                    DateOfBirth = new DateTime(1978, 11, 8, 0, 0, 0, DateTimeKind.Utc), Gender = "Male",
                    Email = "robert.j@email.com", Phone = "(555) 345-6789",
                    Address = "789 Pine Road", City = "Austin", State = "TX", ZipCode = "73301",
                    InsuranceProvider = "UnitedHealth", InsurancePolicyNumber = "UH-2024-103",
                    EmergencyContactName = "Lisa Johnson", EmergencyContactPhone = "(555) 345-6790",
                    CreatedById = doctorUser.Id, CreatedAt = DateTime.UtcNow.AddDays(-20), UpdatedAt = DateTime.UtcNow
                },
                new()
                {
                    Id = Guid.NewGuid(), FirstName = "Emily", LastName = "Chen",
                    DateOfBirth = new DateTime(2001, 1, 30, 0, 0, 0, DateTimeKind.Utc), Gender = "Female",
                    Email = "emily.chen@email.com", Phone = "(555) 456-7890",
                    Address = "321 Cedar Lane", City = "Seattle", State = "WA", ZipCode = "98101",
                    InsuranceProvider = "Cigna", InsurancePolicyNumber = "CIG-2024-207",
                    EmergencyContactName = "David Chen", EmergencyContactPhone = "(555) 456-7891",
                    CreatedById = nurseUser.Id, CreatedAt = DateTime.UtcNow.AddDays(-15), UpdatedAt = DateTime.UtcNow
                },
                new()
                {
                    Id = Guid.NewGuid(), FirstName = "James", LastName = "Williams",
                    DateOfBirth = new DateTime(1965, 5, 12, 0, 0, 0, DateTimeKind.Utc), Gender = "Male",
                    Email = "james.w@email.com", Phone = "(555) 567-8901",
                    Address = "654 Birch Street", City = "Denver", State = "CO", ZipCode = "80201",
                    InsuranceProvider = "Humana", InsurancePolicyNumber = "HUM-2024-055",
                    EmergencyContactName = "Patricia Williams", EmergencyContactPhone = "(555) 567-8902",
                    CreatedById = adminUser.Id, CreatedAt = DateTime.UtcNow.AddDays(-10), UpdatedAt = DateTime.UtcNow
                }
            };

            context.Patients.AddRange(patients);

            // ===== Create sample appointments =====
            var appointments = new List<Appointment>
            {
                new()
                {
                    Id = Guid.NewGuid(), PatientId = patients[0].Id, DoctorName = "Dr. Sarah Smith",
                    AppointmentDate = DateTime.UtcNow.Date.AddHours(9), DurationMinutes = 30,
                    Status = "Scheduled", Type = "General", Notes = "Annual checkup",
                    CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
                },
                new()
                {
                    Id = Guid.NewGuid(), PatientId = patients[1].Id, DoctorName = "Dr. Sarah Smith",
                    AppointmentDate = DateTime.UtcNow.Date.AddHours(10), DurationMinutes = 45,
                    Status = "Scheduled", Type = "FollowUp", Notes = "Follow up on blood work",
                    CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
                },
                new()
                {
                    Id = Guid.NewGuid(), PatientId = patients[2].Id, DoctorName = "Dr. Michael Brown",
                    AppointmentDate = DateTime.UtcNow.Date.AddHours(14), DurationMinutes = 30,
                    Status = "Scheduled", Type = "Specialist", Notes = "Cardiology consultation",
                    CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
                },
                new()
                {
                    Id = Guid.NewGuid(), PatientId = patients[0].Id, DoctorName = "Dr. Sarah Smith",
                    AppointmentDate = DateTime.UtcNow.AddDays(-7), DurationMinutes = 30,
                    Status = "Completed", Type = "General", Notes = "Flu symptoms",
                    CreatedAt = DateTime.UtcNow.AddDays(-7), UpdatedAt = DateTime.UtcNow
                },
                new()
                {
                    Id = Guid.NewGuid(), PatientId = patients[3].Id, DoctorName = "Dr. Lisa Park",
                    AppointmentDate = DateTime.UtcNow.AddDays(3).Date.AddHours(11), DurationMinutes = 60,
                    Status = "Scheduled", Type = "LabWork", Notes = "Comprehensive blood panel",
                    CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
                }
            };

            context.Appointments.AddRange(appointments);

            // ===== Create sample medical records =====
            var records = new List<MedicalRecord>
            {
                new()
                {
                    Id = Guid.NewGuid(), PatientId = patients[0].Id,
                    Diagnosis = "Influenza Type A", Treatment = "Tamiflu 75mg twice daily for 5 days, rest, fluids",
                    Notes = "Patient presented with fever (101.3°F), body aches, and cough for 3 days.",
                    RecordDate = DateTime.UtcNow.AddDays(-7), DoctorName = "Dr. Sarah Smith",
                    CreatedAt = DateTime.UtcNow.AddDays(-7), UpdatedAt = DateTime.UtcNow
                },
                new()
                {
                    Id = Guid.NewGuid(), PatientId = patients[1].Id,
                    Diagnosis = "Type 2 Diabetes Mellitus", Treatment = "Metformin 500mg twice daily, dietary changes",
                    Notes = "HbA1c: 7.2%. Discussed lifestyle modifications. Follow up in 3 months.",
                    RecordDate = DateTime.UtcNow.AddDays(-14), DoctorName = "Dr. Sarah Smith",
                    CreatedAt = DateTime.UtcNow.AddDays(-14), UpdatedAt = DateTime.UtcNow
                }
            };

            context.MedicalRecords.AddRange(records);

            await context.SaveChangesAsync();
        }
    }
}
