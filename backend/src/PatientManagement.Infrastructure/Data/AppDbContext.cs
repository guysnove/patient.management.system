// AppDbContext.cs — The "DbContext" is Entity Framework Core's main class.
// Think of it as a BRIDGE between your C# code and the PostgreSQL database.
//
// When you write C# code like: context.Patients.Add(newPatient)
// EF Core translates that into SQL: INSERT INTO "Patients" (columns...) VALUES (values...)
//
// The DbContext has three main responsibilities:
// 1. Define which C# classes map to which database tables (via DbSet properties)
// 2. Configure how the mapping works (via OnModelCreating)
// 3. Track changes to objects and generate the right SQL when you call SaveChanges()

using Microsoft.EntityFrameworkCore;
using PatientManagement.Domain.Entities;

namespace PatientManagement.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        // The constructor takes DbContextOptions which contains the connection string
        // and other settings. These are configured in Program.cs and injected here.
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // ===== DbSet Properties =====
        // Each DbSet<T> represents a TABLE in the database.
        // "Users" property → "Users" table in PostgreSQL
        // "Patients" property → "Patients" table in PostgreSQL
        // You use these to query and save data.
        public DbSet<User> Users => Set<User>();
        public DbSet<Patient> Patients => Set<Patient>();
        public DbSet<Appointment> Appointments => Set<Appointment>();
        public DbSet<MedicalRecord> MedicalRecords => Set<MedicalRecord>();

        // ===== OnModelCreating =====
        // This method is called ONCE when EF Core first builds its internal model
        // of your database. Here you configure:
        // - Table names, column types, and constraints
        // - Relationships between tables (foreign keys)
        // - Indexes for query performance
        // - Seed data (initial data inserted into the database)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ========== USER TABLE CONFIGURATION ==========
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users");
                entity.HasKey(e => e.Id);

                // Email must be unique — no two users can have the same email.
                // HasIndex creates a database INDEX, which also speeds up queries.
                entity.HasIndex(e => e.Email).IsUnique();

                entity.Property(e => e.Email).IsRequired().HasMaxLength(256);
                entity.Property(e => e.PasswordHash).IsRequired();
                entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Role).IsRequired().HasMaxLength(50);
            });

            // ========== PATIENT TABLE CONFIGURATION ==========
            modelBuilder.Entity<Patient>(entity =>
            {
                entity.ToTable("Patients");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Email).HasMaxLength(256);
                entity.Property(e => e.Phone).HasMaxLength(20);
                entity.Property(e => e.Gender).HasMaxLength(20);
                entity.Property(e => e.Address).HasMaxLength(500);
                entity.Property(e => e.City).HasMaxLength(100);
                entity.Property(e => e.State).HasMaxLength(50);
                entity.Property(e => e.ZipCode).HasMaxLength(20);
                entity.Property(e => e.InsuranceProvider).HasMaxLength(200);
                entity.Property(e => e.InsurancePolicyNumber).HasMaxLength(100);
                entity.Property(e => e.EmergencyContactName).HasMaxLength(200);
                entity.Property(e => e.EmergencyContactPhone).HasMaxLength(20);

                // Computed properties are NOT mapped to the database.
                // They're calculated in C# code, not stored in a column.
                entity.Ignore(e => e.Age);
                entity.Ignore(e => e.FullName);

                // Define the relationship: Patient belongs to a User (CreatedBy).
                // HasOne = this Patient has ONE User (the creator)
                // WithMany = that User can have MANY Patients (they registered)
                // HasForeignKey = which column holds the foreign key
                // OnDelete Restrict = prevent deleting a User if they have Patients
                entity.HasOne(e => e.CreatedBy)
                    .WithMany(u => u.CreatedPatients)
                    .HasForeignKey(e => e.CreatedById)
                    .OnDelete(DeleteBehavior.Restrict);

                // Create indexes on commonly searched columns for performance.
                entity.HasIndex(e => e.LastName);
                entity.HasIndex(e => e.Email);
                entity.HasIndex(e => e.CreatedAt);
            });

            // ========== APPOINTMENT TABLE CONFIGURATION ==========
            modelBuilder.Entity<Appointment>(entity =>
            {
                entity.ToTable("Appointments");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.DoctorName).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Status).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Type).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Notes).HasMaxLength(2000);

                // Appointment belongs to a Patient.
                // Cascade delete: if a Patient is deleted, their appointments are too.
                entity.HasOne(e => e.Patient)
                    .WithMany(p => p.Appointments)
                    .HasForeignKey(e => e.PatientId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(e => e.AppointmentDate);
                entity.HasIndex(e => e.Status);
            });

            // ========== MEDICAL RECORD TABLE CONFIGURATION ==========
            modelBuilder.Entity<MedicalRecord>(entity =>
            {
                entity.ToTable("MedicalRecords");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Diagnosis).IsRequired().HasMaxLength(500);
                entity.Property(e => e.Treatment).HasMaxLength(1000);
                entity.Property(e => e.Notes).HasMaxLength(2000);
                entity.Property(e => e.DoctorName).IsRequired().HasMaxLength(200);

                entity.HasOne(e => e.Patient)
                    .WithMany(p => p.MedicalRecords)
                    .HasForeignKey(e => e.PatientId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(e => e.RecordDate);
            });
        }
    }
}
