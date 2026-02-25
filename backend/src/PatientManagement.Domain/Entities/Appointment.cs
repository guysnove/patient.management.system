// Appointment.cs — Represents a scheduled visit between a patient and a doctor.
// In healthcare, appointments are the backbone of operations — they drive
// scheduling, billing, and resource allocation.

namespace PatientManagement.Domain.Entities
{
    public class Appointment : BaseEntity
    {
        // Which patient is this appointment for?
        // This is a Foreign Key that creates a one-to-many relationship:
        // ONE patient can have MANY appointments.
        public Guid PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        // In a full system, this would be a Foreign Key to a Doctors table.
        // For simplicity, we store the doctor's name as a string.
        public string DoctorName { get; set; } = string.Empty;

        // When is the appointment?
        public DateTime AppointmentDate { get; set; }

        // How long is the appointment (in minutes)?
        // Common values: 15, 30, 45, 60 minutes.
        public int DurationMinutes { get; set; } = 30;

        // What's the current status of this appointment?
        // We store this as a string that maps to our AppointmentStatus enum.
        // Values: Scheduled, Confirmed, InProgress, Completed, Cancelled, NoShow
        public string Status { get; set; } = "Scheduled";

        // What type of appointment is this?
        // Values: General, FollowUp, Emergency, Specialist, LabWork, Imaging
        public string Type { get; set; } = "General";

        // Free-text notes about the appointment.
        // For example: "Patient reports recurring headaches for 2 weeks"
        public string Notes { get; set; } = string.Empty;
    }
}
