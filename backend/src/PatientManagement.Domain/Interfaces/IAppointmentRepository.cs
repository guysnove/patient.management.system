// IAppointmentRepository.cs — Specialized repository for Appointments.
// Contains query methods specific to appointment workflows.

using PatientManagement.Domain.Entities;

namespace PatientManagement.Domain.Interfaces
{
    public interface IAppointmentRepository : IRepository<Appointment>
    {
        // Get all appointments for a specific patient.
        // Used on the Patient Detail page to show their appointment history.
        Task<IEnumerable<Appointment>> GetByPatientIdAsync(Guid patientId);

        // Get today's appointments for the dashboard.
        // Doctors and nurses need to see "What's on my schedule today?"
        Task<IEnumerable<Appointment>> GetTodaysAppointmentsAsync();

        // Get appointments within a date range.
        // Used for calendar views and reporting.
        Task<IEnumerable<Appointment>> GetByDateRangeAsync(DateTime start, DateTime end);

        // Get appointments with patient details included (eager loading).
        // When showing an appointment list, you usually want to see the patient's name too.
        Task<IEnumerable<Appointment>> GetAllWithPatientAsync();
    }
}
