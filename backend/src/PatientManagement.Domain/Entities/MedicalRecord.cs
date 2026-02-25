// MedicalRecord.cs — Stores clinical information about a patient's visit.
// In a real healthcare system, medical records are heavily regulated by HIPAA
// (Health Insurance Portability and Accountability Act). They must be stored
// securely and only accessed by authorized personnel.

namespace PatientManagement.Domain.Entities
{
    public class MedicalRecord : BaseEntity
    {
        // Which patient does this record belong to?
        public Guid PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        // What was the diagnosis? Example: "Type 2 Diabetes Mellitus"
        // In real systems, this would use standardized codes like ICD-10.
        public string Diagnosis { get; set; } = string.Empty;

        // What treatment was prescribed? Example: "Metformin 500mg twice daily"
        public string Treatment { get; set; } = string.Empty;

        // Additional clinical notes from the doctor.
        public string Notes { get; set; } = string.Empty;

        // When was this clinical encounter? 
        // (Different from CreatedAt — the record might be entered after the visit)
        public DateTime RecordDate { get; set; }

        // Which doctor created this record?
        public string DoctorName { get; set; } = string.Empty;
    }
}
