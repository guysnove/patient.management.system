// IUnitOfWork.cs — The "Unit of Work" pattern coordinates multiple repository
// operations into a single database transaction.
//
// WHAT'S A TRANSACTION? Imagine you're transferring money between bank accounts:
// Step 1: Subtract $100 from Account A
// Step 2: Add $100 to Account B
// If Step 1 succeeds but Step 2 fails, the money just VANISHED! A transaction
// ensures that EITHER both steps succeed, OR neither happens (it "rolls back").
//
// Similarly, when creating a patient AND scheduling their first appointment,
// we want both to succeed or neither to happen. The Unit of Work gives us
// a single SaveChangesAsync() call that commits everything at once.

namespace PatientManagement.Domain.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        // Access to each specialized repository.
        // The Unit of Work "owns" all repositories, ensuring they all
        // share the same database context (and therefore the same transaction).
        IPatientRepository Patients { get; }
        IAppointmentRepository Appointments { get; }
        IRepository<Entities.MedicalRecord> MedicalRecords { get; }
        IRepository<Entities.User> Users { get; }

        // Save ALL changes made through ANY repository in a single transaction.
        // Returns the number of records affected in the database.
        Task<int> SaveChangesAsync();
    }
}
