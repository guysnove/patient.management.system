// Program.cs — THE ENTRY POINT of the entire backend application.
//
// This is the MOST IMPORTANT file in the API layer. It's where you:
// 1. Configure the Dependency Injection (DI) container
// 2. Set up authentication (JWT)
// 3. Configure the database connection
// 4. Set up CORS (Cross-Origin Resource Sharing)
// 5. Add middleware (exception handling, authentication, etc.)
// 6. Map controllers to routes
// 7. Seed the database with initial data
//
// Think of this file as the "wiring diagram" for your application.
// It connects all the pieces together.

using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PatientManagement.API.Middleware;
using PatientManagement.Application.Services;
using PatientManagement.Domain.Interfaces;
using PatientManagement.Infrastructure.Data;
using PatientManagement.Infrastructure.Repositories;

// Allow DateTime with Kind=Unspecified to be written to PostgreSQL timestamp with time zone columns.
// Without this, Npgsql 6+ throws an error for any DateTime that isn't explicitly UTC.
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

// =====================================================
// STEP 1: CONFIGURE SERVICES (Dependency Injection)
// =====================================================
// This is where you REGISTER all your classes with the DI container.
// When a controller says "I need an IPatientService", the DI container
// knows to create a PatientService and hand it over.

// --- Database Configuration ---
// AddDbContext registers our AppDbContext with the DI container.
// UseNpgsql tells EF Core to use the PostgreSQL provider.
// The connection string comes from appsettings.json (or environment variables in Docker).
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        npgsqlOptions => npgsqlOptions.MigrationsAssembly("PatientManagement.Infrastructure")
    ));

// --- Repository Registration ---
// AddScoped means: create ONE instance per HTTP request, then dispose it.
// So every service and controller within the same request shares the same
// UnitOfWork (and therefore the same database transaction).
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// --- Service Registration ---
// The DI container now knows: "When someone asks for IPatientService, give them PatientService"
builder.Services.AddScoped<IPatientService, PatientService>();
builder.Services.AddScoped<IAppointmentService, AppointmentService>();
builder.Services.AddScoped<IMedicalRecordService, MedicalRecordService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

// --- Authentication Configuration (JWT) ---
// This tells ASP.NET Core HOW to validate JWT tokens on incoming requests.
var jwtKey = builder.Configuration["Jwt:Key"] ?? "YourSuperSecretKeyThatIsAtLeast32CharactersLong!";
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        // Validate the signature (was this token issued by us?)
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),

        // Validate the issuer (who issued this token?)
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "PatientManagementAPI",

        // Validate the audience (who is this token meant for?)
        ValidateAudience = true,
        ValidAudience = builder.Configuration["Jwt:Audience"] ?? "PatientManagementApp",

        // Validate the expiration time (has this token expired?)
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero  // No tolerance for expired tokens
    };
});

// --- CORS Configuration ---
// CORS = Cross-Origin Resource Sharing. Browsers block requests from one domain
// to another by default (security feature). Since our React frontend (localhost:3000)
// needs to call our API (localhost:5000), we must explicitly ALLOW this.
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy
            .WithOrigins(
                "http://localhost:3000",
                "http://frontend:3000",
                "http://localhost:80",
                "http://localhost"
            )
            .AllowAnyMethod()    // Allow GET, POST, PUT, DELETE, etc.
            .AllowAnyHeader()    // Allow Authorization header (for JWT), Content-Type, etc.
            .AllowCredentials(); // Allow cookies and auth headers
    });
});

// --- Controllers ---
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Use camelCase for JSON properties (JavaScript convention).
        // C# uses PascalCase (FirstName) but JavaScript uses camelCase (firstName).
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    });

// --- Swagger (API Documentation) ---
// Swagger auto-generates interactive documentation for your API.
// You can visit /swagger to see all endpoints and test them in a browser.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Patient Management API", Version = "v1" });

    // Add JWT authentication to Swagger UI so you can test protected endpoints.
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Description = "Enter 'Bearer' followed by your JWT token",
        Name = "Authorization",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});


// =====================================================
// STEP 2: BUILD THE APP AND CONFIGURE THE PIPELINE
// =====================================================
// The "pipeline" is the sequence of middleware that every HTTP request passes through.
// Order matters! Authentication must come before authorization, etc.

var app = builder.Build();

// --- Global Exception Handling (first in the pipeline = catches everything) ---
app.UseMiddleware<ExceptionMiddleware>();

// --- Swagger (only in Development mode) ---
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// --- CORS (must come before Authentication) ---
app.UseCors("AllowFrontend");

// --- Authentication & Authorization ---
// UseAuthentication: "Who are you?" (validates the JWT token)
// UseAuthorization: "Are you allowed to do this?" (checks roles/policies)
app.UseAuthentication();
app.UseAuthorization();

// --- Map Controllers to Routes ---
app.MapControllers();


// =====================================================
// STEP 3: DATABASE MIGRATION AND SEEDING
// =====================================================
// On startup, automatically create/update the database schema
// and populate it with sample data if it's empty.

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    
    // EnsureCreated() creates the database and all tables based on our
    // DbContext configuration. In production, you'd use Migrations instead.
    db.Database.EnsureCreated();
    
    // Seed sample data for development.
    await DbInitializer.SeedAsync(db);
}


// =====================================================
// STEP 4: START THE APPLICATION
// =====================================================
app.Run();
