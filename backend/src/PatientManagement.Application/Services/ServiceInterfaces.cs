// ServiceInterfaces.cs — Interfaces for our Application Services.
// These define WHAT our services can do, without specifying HOW.
// The actual implementation will be in separate classes.

using PatientManagement.Application.DTOs;

namespace PatientManagement.Application.Services
{
    // Everything a controller needs to do with patients.
    public interface IPatientService
    {
        Task<PaginatedResult<PatientListDto>> GetPatientsAsync(int page, int pageSize, string? search);
        Task<PatientDto?> GetPatientByIdAsync(Guid id);
        Task<PatientDto> CreatePatientAsync(CreatePatientDto dto, Guid createdById);
        Task<PatientDto?> UpdatePatientAsync(Guid id, UpdatePatientDto dto);
        Task<bool> DeletePatientAsync(Guid id);
    }

    // Everything a controller needs to do with appointments.
    public interface IAppointmentService
    {
        Task<IEnumerable<AppointmentDto>> GetAllAppointmentsAsync();
        Task<AppointmentDto?> GetAppointmentByIdAsync(Guid id);
        Task<IEnumerable<AppointmentDto>> GetPatientAppointmentsAsync(Guid patientId);
        Task<IEnumerable<AppointmentDto>> GetTodaysAppointmentsAsync();
        Task<AppointmentDto> CreateAppointmentAsync(CreateAppointmentDto dto);
        Task<AppointmentDto?> UpdateAppointmentAsync(Guid id, UpdateAppointmentDto dto);
        Task<bool> DeleteAppointmentAsync(Guid id);
    }

    // Everything a controller needs for medical records.
    public interface IMedicalRecordService
    {
        Task<IEnumerable<MedicalRecordDto>> GetPatientRecordsAsync(Guid patientId);
        Task<MedicalRecordDto> CreateRecordAsync(CreateMedicalRecordDto dto);
    }

    // Authentication and authorization operations.
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
        Task<AuthResponseDto?> LoginAsync(LoginDto dto);
    }

    // Dashboard statistics aggregation.
    public interface IDashboardService
    {
        Task<DashboardStatsDto> GetStatsAsync();
    }
}
