// PatientService.cs — The IMPLEMENTATION of IPatientService.
// This is where the actual business logic lives.
//
// Notice how this class depends on IUnitOfWork (an interface), NOT on
// the actual database code. This is Dependency Injection in action:
// the constructor says "I need something that implements IUnitOfWork,"
// and the DI container provides the actual implementation at runtime.

using PatientManagement.Application.DTOs;
using PatientManagement.Domain.Entities;
using PatientManagement.Domain.Interfaces;

namespace PatientManagement.Application.Services
{
    public class PatientService : IPatientService
    {
        // The Unit of Work gives us access to all repositories.
        private readonly IUnitOfWork _unitOfWork;

        // Constructor Injection: .NET's DI container will automatically
        // provide an IUnitOfWork implementation when creating this service.
        public PatientService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PaginatedResult<PatientListDto>> GetPatientsAsync(
            int page, int pageSize, string? search)
        {
            var (patients, totalCount) = await _unitOfWork.Patients
                .GetPaginatedAsync(page, pageSize, search);

            return new PaginatedResult<PatientListDto>
            {
                Items = patients.Select(MapToListDto),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<PatientDto?> GetPatientByIdAsync(Guid id)
        {
            var patient = await _unitOfWork.Patients.GetByIdWithDetailsAsync(id);
            return patient == null ? null : MapToDto(patient);
        }

        public async Task<PatientDto> CreatePatientAsync(CreatePatientDto dto, Guid createdById)
        {
            // Map the incoming DTO to a domain entity.
            var patient = new Patient
            {
                Id = Guid.NewGuid(),
                FirstName = dto.FirstName.Trim(),
                LastName = dto.LastName.Trim(),
                DateOfBirth = dto.DateOfBirth,
                Gender = dto.Gender,
                Email = dto.Email.Trim().ToLower(),
                Phone = dto.Phone.Trim(),
                Address = dto.Address.Trim(),
                City = dto.City.Trim(),
                State = dto.State.Trim(),
                ZipCode = dto.ZipCode.Trim(),
                InsuranceProvider = dto.InsuranceProvider.Trim(),
                InsurancePolicyNumber = dto.InsurancePolicyNumber.Trim(),
                EmergencyContactName = dto.EmergencyContactName.Trim(),
                EmergencyContactPhone = dto.EmergencyContactPhone.Trim(),
                CreatedById = createdById,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Patients.AddAsync(patient);
            await _unitOfWork.SaveChangesAsync();

            return MapToDto(patient);
        }

        public async Task<PatientDto?> UpdatePatientAsync(Guid id, UpdatePatientDto dto)
        {
            var patient = await _unitOfWork.Patients.GetByIdAsync(id);
            if (patient == null) return null;

            // Update only the fields that were provided.
            patient.FirstName = dto.FirstName.Trim();
            patient.LastName = dto.LastName.Trim();
            patient.DateOfBirth = dto.DateOfBirth;
            patient.Gender = dto.Gender;
            patient.Email = dto.Email.Trim().ToLower();
            patient.Phone = dto.Phone.Trim();
            patient.Address = dto.Address.Trim();
            patient.City = dto.City.Trim();
            patient.State = dto.State.Trim();
            patient.ZipCode = dto.ZipCode.Trim();
            patient.InsuranceProvider = dto.InsuranceProvider.Trim();
            patient.InsurancePolicyNumber = dto.InsurancePolicyNumber.Trim();
            patient.EmergencyContactName = dto.EmergencyContactName.Trim();
            patient.EmergencyContactPhone = dto.EmergencyContactPhone.Trim();
            patient.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Patients.UpdateAsync(patient);
            await _unitOfWork.SaveChangesAsync();

            return MapToDto(patient);
        }

        public async Task<bool> DeletePatientAsync(Guid id)
        {
            var patient = await _unitOfWork.Patients.GetByIdAsync(id);
            if (patient == null) return false;

            await _unitOfWork.Patients.DeleteAsync(patient);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        // ===== Private Mapping Methods =====
        // These convert between Domain Entities and DTOs.
        // In larger projects, you'd use a library like AutoMapper for this.
        // For learning purposes, manual mapping makes it clear what's happening.

        private static PatientDto MapToDto(Patient p) => new()
        {
            Id = p.Id,
            FirstName = p.FirstName,
            LastName = p.LastName,
            FullName = p.FullName,
            DateOfBirth = p.DateOfBirth,
            Age = p.Age,
            Gender = p.Gender,
            Email = p.Email,
            Phone = p.Phone,
            Address = p.Address,
            City = p.City,
            State = p.State,
            ZipCode = p.ZipCode,
            InsuranceProvider = p.InsuranceProvider,
            InsurancePolicyNumber = p.InsurancePolicyNumber,
            EmergencyContactName = p.EmergencyContactName,
            EmergencyContactPhone = p.EmergencyContactPhone,
            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt
        };

        private static PatientListDto MapToListDto(Patient p) => new()
        {
            Id = p.Id,
            FullName = p.FullName,
            DateOfBirth = p.DateOfBirth,
            Age = p.Age,
            Gender = p.Gender,
            Phone = p.Phone,
            InsuranceProvider = p.InsuranceProvider,
            CreatedAt = p.CreatedAt
        };
    }
}
