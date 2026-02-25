// PatientsController.cs — Handles all patient-related HTTP endpoints.
//
// [Authorize] means EVERY endpoint in this controller requires a valid JWT token.
// If someone tries to access /api/patients without a token (or with an expired one),
// ASP.NET Core automatically returns 401 Unauthorized before the code even runs.

using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PatientManagement.Application.DTOs;
using PatientManagement.Application.Services;

namespace PatientManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]  // All endpoints require authentication
    public class PatientsController : ControllerBase
    {
        private readonly IPatientService _patientService;

        public PatientsController(IPatientService patientService)
        {
            _patientService = patientService;
        }

        // GET /api/patients?page=1&pageSize=10&search=Smith
        // Returns a paginated list of patients, optionally filtered by search term.
        // [FromQuery] means these parameters come from the URL query string.
        [HttpGet]
        public async Task<ActionResult<PaginatedResult<PatientListDto>>> GetPatients(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null)
        {
            var result = await _patientService.GetPatientsAsync(page, pageSize, search);
            return Ok(result);
        }

        // GET /api/patients/{id}
        // Returns a single patient with all their details.
        // {id} is a "route parameter" — it's extracted from the URL.
        // Example: GET /api/patients/550e8400-e29b-41d4-a716-446655440000
        [HttpGet("{id}")]
        public async Task<ActionResult<PatientDto>> GetPatient(Guid id)
        {
            var patient = await _patientService.GetPatientByIdAsync(id);

            if (patient == null)
                return NotFound(new ApiErrorResponse { Message = $"Patient with ID {id} not found." });

            return Ok(patient);
        }

        // POST /api/patients
        // Creates a new patient. The request body contains the patient data as JSON.
        [HttpPost]
        public async Task<ActionResult<PatientDto>> CreatePatient([FromBody] CreatePatientDto dto)
        {
            // Get the current user's ID from the JWT token claims.
            // This is set automatically by ASP.NET Core's JWT middleware.
            var userId = GetCurrentUserId();

            var patient = await _patientService.CreatePatientAsync(dto, userId);

            // 201 Created with a Location header pointing to the new resource.
            // This follows REST conventions: after creating a resource, tell the
            // client WHERE it can find the new resource.
            return CreatedAtAction(nameof(GetPatient), new { id = patient.Id }, patient);
        }

        // PUT /api/patients/{id}
        // Updates an existing patient. PUT means "replace the entire resource."
        [HttpPut("{id}")]
        public async Task<ActionResult<PatientDto>> UpdatePatient(Guid id, [FromBody] UpdatePatientDto dto)
        {
            var patient = await _patientService.UpdatePatientAsync(id, dto);

            if (patient == null)
                return NotFound(new ApiErrorResponse { Message = $"Patient with ID {id} not found." });

            return Ok(patient);
        }

        // DELETE /api/patients/{id}
        // Deletes a patient. Only Admins can do this (Role-Based Access Control).
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]  // Only users with the "Admin" role can delete
        public async Task<ActionResult> DeletePatient(Guid id)
        {
            var result = await _patientService.DeletePatientAsync(id);

            if (!result)
                return NotFound(new ApiErrorResponse { Message = $"Patient with ID {id} not found." });

            // 204 No Content — standard response for successful deletion.
            // We don't return any data because the resource no longer exists.
            return NoContent();
        }

        // Helper method: extracts the user ID from the JWT token.
        private Guid GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)
                ?? User.FindFirst("sub");

            if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
                throw new UnauthorizedAccessException("User ID not found in token.");

            return userId;
        }
    }
}
