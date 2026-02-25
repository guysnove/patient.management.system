// DashboardService.cs — Aggregates data from multiple repositories
// to provide dashboard statistics. This is a good example of why services
// exist: the dashboard needs data from BOTH patients AND appointments,
// so it doesn't belong in either individual repository.

using PatientManagement.Application.DTOs;
using PatientManagement.Domain.Interfaces;

namespace PatientManagement.Application.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DashboardService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<DashboardStatsDto> GetStatsAsync()
        {
            var now = DateTime.UtcNow;
            var startOfMonth = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);

            // Count total patients in the system.
            var totalPatients = await _unitOfWork.Patients.CountAsync();

            // Count today's appointments.
            var todayAppointments = await _unitOfWork.Appointments.GetTodaysAppointmentsAsync();

            // Count upcoming appointments (scheduled for the future).
            var upcomingCount = await _unitOfWork.Appointments
                .CountAsync(a => a.AppointmentDate > now && a.Status == "Scheduled");

            // Count completed appointments.
            var completedCount = await _unitOfWork.Appointments
                .CountAsync(a => a.Status == "Completed");

            // Count cancelled appointments.
            var cancelledCount = await _unitOfWork.Appointments
                .CountAsync(a => a.Status == "Cancelled");

            // Count new patients registered this month.
            var newPatientsThisMonth = await _unitOfWork.Patients
                .CountAsync(p => p.CreatedAt >= startOfMonth);

            return new DashboardStatsDto
            {
                TotalPatients = totalPatients,
                TodayAppointments = todayAppointments.Count(),
                UpcomingAppointments = upcomingCount,
                CompletedAppointments = completedCount,
                CancelledAppointments = cancelledCount,
                NewPatientsThisMonth = newPatientsThisMonth,
                TodaySchedule = todayAppointments.Select(a => new AppointmentDto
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
                }).ToList()
            };
        }
    }
}
