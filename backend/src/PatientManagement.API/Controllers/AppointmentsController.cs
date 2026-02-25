// AppointmentsController.cs — Handles appointment-related HTTP endpoints.

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PatientManagement.Application.DTOs;
using PatientManagement.Application.Services;

namespace PatientManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;

        public AppointmentsController(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        // GET /api/appointments
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetAppointments()
        {
            var appointments = await _appointmentService.GetAllAppointmentsAsync();
            return Ok(appointments);
        }

        // GET /api/appointments/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<AppointmentDto>> GetAppointment(Guid id)
        {
            var appointment = await _appointmentService.GetAppointmentByIdAsync(id);
            if (appointment == null)
                return NotFound(new ApiErrorResponse { Message = $"Appointment not found." });
            return Ok(appointment);
        }

        // GET /api/appointments/patient/{patientId}
        [HttpGet("patient/{patientId}")]
        public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetPatientAppointments(Guid patientId)
        {
            var appointments = await _appointmentService.GetPatientAppointmentsAsync(patientId);
            return Ok(appointments);
        }

        // GET /api/appointments/today
        [HttpGet("today")]
        public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetTodaysAppointments()
        {
            var appointments = await _appointmentService.GetTodaysAppointmentsAsync();
            return Ok(appointments);
        }

        // POST /api/appointments
        [HttpPost]
        public async Task<ActionResult<AppointmentDto>> CreateAppointment([FromBody] CreateAppointmentDto dto)
        {
            try
            {
                var appointment = await _appointmentService.CreateAppointmentAsync(dto);
                return CreatedAtAction(nameof(GetAppointment), new { id = appointment.Id }, appointment);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new ApiErrorResponse { Message = ex.Message });
            }
        }

        // PUT /api/appointments/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult<AppointmentDto>> UpdateAppointment(Guid id, [FromBody] UpdateAppointmentDto dto)
        {
            var appointment = await _appointmentService.UpdateAppointmentAsync(id, dto);
            if (appointment == null)
                return NotFound(new ApiErrorResponse { Message = $"Appointment not found." });
            return Ok(appointment);
        }

        // DELETE /api/appointments/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> DeleteAppointment(Guid id)
        {
            var result = await _appointmentService.DeleteAppointmentAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }
    }

    // ===== Medical Records Controller =====
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class MedicalRecordsController : ControllerBase
    {
        private readonly IMedicalRecordService _recordService;

        public MedicalRecordsController(IMedicalRecordService recordService)
        {
            _recordService = recordService;
        }

        // GET /api/medicalrecords/patient/{patientId}
        [HttpGet("patient/{patientId}")]
        public async Task<ActionResult<IEnumerable<MedicalRecordDto>>> GetPatientRecords(Guid patientId)
        {
            var records = await _recordService.GetPatientRecordsAsync(patientId);
            return Ok(records);
        }

        // POST /api/medicalrecords
        [HttpPost]
        [Authorize(Roles = "Admin,Doctor")]
        public async Task<ActionResult<MedicalRecordDto>> CreateRecord([FromBody] CreateMedicalRecordDto dto)
        {
            var record = await _recordService.CreateRecordAsync(dto);
            return CreatedAtAction(nameof(GetPatientRecords), new { patientId = record.PatientId }, record);
        }
    }

    // ===== Dashboard Controller =====
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        // GET /api/dashboard/stats
        [HttpGet("stats")]
        public async Task<ActionResult<DashboardStatsDto>> GetStats()
        {
            var stats = await _dashboardService.GetStatsAsync();
            return Ok(stats);
        }
    }
}
