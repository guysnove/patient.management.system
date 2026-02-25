// UnitOfWork.cs — The concrete implementation of the Unit of Work pattern.
// This class "owns" all repositories and shares a single AppDbContext among them.
// When you call SaveChangesAsync(), ALL changes from ALL repositories are committed
// in a single database transaction — either everything succeeds or nothing does.

using PatientManagement.Domain.Entities;
using PatientManagement.Domain.Interfaces;
using PatientManagement.Infrastructure.Data;

namespace PatientManagement.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        // Lazy initialization: repositories are only created when first accessed.
        // The "??" operator means: if _patients is null, create a new one.
        private IPatientRepository? _patients;
        private IAppointmentRepository? _appointments;
        private IRepository<MedicalRecord>? _medicalRecords;
        private IRepository<User>? _users;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        // Each repository gets the SAME context instance.
        // This is crucial: if Patient repo and Appointment repo used different contexts,
        // they'd be in different transactions and you couldn't roll back both together.
        public IPatientRepository Patients =>
            _patients ??= new PatientRepository(_context);

        public IAppointmentRepository Appointments =>
            _appointments ??= new AppointmentRepository(_context);

        public IRepository<MedicalRecord> MedicalRecords =>
            _medicalRecords ??= new Repository<MedicalRecord>(_context);

        public IRepository<User> Users =>
            _users ??= new Repository<User>(_context);

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        // IDisposable implementation: clean up the database context when done.
        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
