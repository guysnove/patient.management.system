// AuthService.cs — Handles user registration and login.
// This is where security meets business logic.
//
// KEY SECURITY CONCEPTS:
// 1. BCrypt: A password hashing algorithm designed to be SLOW on purpose.
//    Why slow? Because if someone steals your database, they'd need to hash
//    billions of guesses. A slow hash (100ms each) makes brute-force attacks
//    take centuries instead of hours.
//
// 2. JWT (JSON Web Token): After login, we create a "token" containing the
//    user's ID and role, signed with a secret key. The frontend sends this token
//    with every request. The backend verifies the signature to confirm it's legit.
//    Think of it like a concert wristband — once you get it at the door, you can
//    enter any area your wristband color allows, without showing your ID again.

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using PatientManagement.Application.DTOs;
using PatientManagement.Domain.Entities;
using PatientManagement.Domain.Interfaces;

namespace PatientManagement.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;

        public AuthService(IUnitOfWork unitOfWork, IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _configuration = configuration;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
        {
            // Check if email is already taken.
            var existingUser = await _unitOfWork.Users
                .ExistsAsync(u => u.Email == dto.Email.ToLower());
            
            if (existingUser)
                throw new ArgumentException("A user with this email already exists.");

            // Hash the password using BCrypt.
            // BCrypt.HashPassword() automatically generates a random "salt" and includes
            // it in the hash. A salt is random data added to the password before hashing,
            // so two users with the same password get DIFFERENT hashes.
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = dto.Email.Trim().ToLower(),
                PasswordHash = passwordHash,
                FirstName = dto.FirstName.Trim(),
                LastName = dto.LastName.Trim(),
                Role = dto.Role,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();

            // Generate a JWT token so the user is immediately logged in after registering.
            return GenerateAuthResponse(user);
        }

        public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
        {
            // Find the user by email.
            var users = await _unitOfWork.Users
                .FindAsync(u => u.Email == dto.Email.ToLower());
            var user = users.FirstOrDefault();

            if (user == null) return null;

            // Verify the password.
            // BCrypt.Verify() hashes the attempted password with the same salt
            // that was used originally, then compares the results.
            var isPasswordValid = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);
            if (!isPasswordValid) return null;

            return GenerateAuthResponse(user);
        }

        private AuthResponseDto GenerateAuthResponse(User user)
        {
            var expiresAt = DateTime.UtcNow.AddHours(24);
            var token = GenerateJwtToken(user, expiresAt);

            return new AuthResponseDto
            {
                Token = token,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Role = user.Role,
                ExpiresAt = expiresAt
            };
        }

        private string GenerateJwtToken(User user, DateTime expiresAt)
        {
            // "Claims" are pieces of information embedded in the token.
            // Think of them as labels on your concert wristband.
            var claims = new List<Claim>
            {
                // "sub" (subject) — WHO this token represents
                new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                // "email" — the user's email
                new(JwtRegisteredClaimNames.Email, user.Email),
                // "given_name" — first name
                new(JwtRegisteredClaimNames.GivenName, user.FirstName),
                // "family_name" — last name
                new(JwtRegisteredClaimNames.FamilyName, user.LastName),
                // "role" — used by ASP.NET's authorization system
                new(ClaimTypes.Role, user.Role),
                // "jti" — a unique ID for this specific token (prevents token reuse attacks)
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            // The "signing key" is a secret that only our server knows.
            // It's used to create a digital signature that proves the token
            // was issued by US and hasn't been tampered with.
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"] ?? "YourSuperSecretKeyThatIsAtLeast32CharactersLong!"));

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: expiresAt,
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
