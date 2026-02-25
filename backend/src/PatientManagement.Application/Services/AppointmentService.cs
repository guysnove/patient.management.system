// AppointmentService.cs — Business logic for managing appointments.

using PatientManagement.Application.DTOs;
using PatientManagement.Domain.Entities;
using PatientManagement.Domain.Interfaces;

namespace PatientManagement.Application.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AppointmentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<AppointmentDto>> GetAllAppointmentsAsync()
        {
            var appointments = await _unitOfWork.Appointments.GetAllWithPatientAsync();
            return appointments.Select(MapToDto);
        }

        public async Task<AppointmentDto?> GetAppointmentByIdAsync(Guid id)
        {
            var appointment = await _unitOfWork.Appointments.GetByIdAsync(id);
            return appointment == null ? null : MapToDto(appointment);
        }

        public async Task<IEnumerable<AppointmentDto>> GetPatientAppointmentsAsync(Guid patientId)
        {
            var appointments = await _unitOfWork.Appointments.GetByPatientIdAsync(patientId);
            return appointments.Select(MapToDto);
        }

        public async Task<IEnumerable<AppointmentDto>> GetTodaysAppointmentsAsync()
        {
            var appointments = await _unitOfWork.Appointments.GetTodaysAppointmentsAsync();
            return appointments.Select(MapToDto);
        }

        public async Task<AppointmentDto> CreateAppointmentAsync(CreateAppointmentDto dto)
        {
            // Business rule: verify the patient exists before creating an appointment.
            var patientExists = await _unitOfWork.Patients.ExistsAsync(p => p.Id == dto.PatientId);
            if (!patientExists)
                throw new ArgumentException($"Patient with ID {dto.PatientId} not found.");

            var appointment = new Appointment
            {
                Id = Guid.NewGuid(),
                PatientId = dto.PatientId,
                DoctorName = dto.DoctorName.Trim(),
                AppointmentDate = dto.AppointmentDate,
                DurationMinutes = dto.DurationMinutes,
                Status = "Scheduled",
                Type = dto.Type,
                Notes = dto.Notes.Trim(),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Appointments.AddAsync(appointment);
            await _unitOfWork.SaveChangesAsync();

            return MapToDto(appointment);
        }

        public async Task<AppointmentDto?> UpdateAppointmentAsync(Guid id, UpdateAppointmentDto dto)
        {
            var appointment = await _unitOfWork.Appointments.GetByIdAsync(id);
            if (appointment == null) return null;

            appointment.DoctorName = dto.DoctorName.Trim();
            appointment.AppointmentDate = dto.AppointmentDate;
            appointment.DurationMinutes = dto.DurationMinutes;
            appointment.Status = dto.Status;
            appointment.Type = dto.Type;
            appointment.Notes = dto.Notes.Trim();
            appointment.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Appointments.UpdateAsync(appointment);
            await _unitOfWork.SaveChangesAsync();

            return MapToDto(appointment);
        }

        public async Task<bool> DeleteAppointmentAsync(Guid id)
        {
            var appointment = await _unitOfWork.Appointments.GetByIdAsync(id);
            if (appointment == null) return false;

            await _unitOfWork.Appointments.DeleteAsync(appointment);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        private static AppointmentDto MapToDto(Appointment a) => new()
        {
            Id = a.Id,
            PatientId = a.PatientId,
            PatientName = a.Patient?.FullName ?? "Unknown",
            DoctorName = a.DoctorName,
            AppointmentDate = a.AppointmentDate,
            DurationMinutes = a.DurationMinutes,
            Status = a.Status,
            Type = a.Type,
            Notes = a.Notes,
            CreatedAt = a.CreatedAt
        };
    }

    // ===== Medical Record Service =====
    public class MedicalRecordService : IMedicalRecordService
    {
        private readonly IUnitOfWork _unitOfWork;

        public MedicalRecordService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<MedicalRecordDto>> GetPatientRecordsAsync(Guid patientId)
        {
            var records = await _unitOfWork.MedicalRecords
                .FindAsync(r => r.PatientId == patientId);
            return records.OrderByDescending(r => r.RecordDate).Select(MapToDto);
        }

        public async Task<MedicalRecordDto> CreateRecordAsync(CreateMedicalRecordDto dto)
        {
            var record = new MedicalRecord
            {
                Id = Guid.NewGuid(),
                PatientId = dto.PatientId,
                Diagnosis = dto.Diagnosis.Trim(),
                Treatment = dto.Treatment.Trim(),
                Notes = dto.Notes.Trim(),
                RecordDate = dto.RecordDate,
                DoctorName = dto.DoctorName.Trim(),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _unitOfWork.MedicalRecords.AddAsync(record);
            await _unitOfWork.SaveChangesAsync();

            return MapToDto(record);
        }

        private static MedicalRecordDto MapToDto(MedicalRecord r) => new()
        {
            Id = r.Id,
            PatientId = r.PatientId,
            Diagnosis = r.Diagnosis,
            Treatment = r.Treatment,
            Notes = r.Notes,
            RecordDate = r.RecordDate,
            DoctorName = r.DoctorName,
            CreatedAt = r.CreatedAt
        };
    }
}
