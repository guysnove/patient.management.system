# Dockerfile — This file contains instructions for Docker to build a container image.
#
# WHAT'S A CONTAINER?
# A container is like a lightweight, portable virtual machine. It packages your
# application WITH everything it needs to run (runtime, libraries, settings).
# This means your app runs exactly the same on your laptop, your colleague's laptop,
# the CI/CD server, and the production server. No more "it works on my machine!"
#
# MULTI-STAGE BUILD:
# We use two stages to keep the final image small:
# Stage 1 (build): Uses the full .NET SDK (large) to compile the code
# Stage 2 (runtime): Uses only the .NET Runtime (small) to run the app
# The build tools are thrown away — they're not needed in production.

# ===== STAGE 1: BUILD =====
# Start from Microsoft's official .NET 8 SDK image.
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy the solution file and all project files FIRST.
# Docker caches each layer. If these files haven't changed, Docker skips
# the "dotnet restore" step on subsequent builds (MUCH faster rebuilds).
COPY PatientManagement.sln .
COPY src/PatientManagement.Domain/PatientManagement.Domain.csproj src/PatientManagement.Domain/
COPY src/PatientManagement.Application/PatientManagement.Application.csproj src/PatientManagement.Application/
COPY src/PatientManagement.Infrastructure/PatientManagement.Infrastructure.csproj src/PatientManagement.Infrastructure/
COPY src/PatientManagement.API/PatientManagement.API.csproj src/PatientManagement.API/

# Restore NuGet packages (download external libraries).
# This is separate from the build so Docker can cache this layer.
RUN dotnet restore

# Now copy ALL the source code.
COPY . .

# Build the application in Release mode (optimized for production).
# Publish creates a self-contained deployment package.
RUN dotnet publish src/PatientManagement.API/PatientManagement.API.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# ===== STAGE 2: RUNTIME =====
# Start from the much smaller ASP.NET Runtime image (no build tools).
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Copy only the published output from the build stage.
COPY --from=build /app/publish .

# Tell ASP.NET Core to listen on port 5000.
ENV ASPNETCORE_URLS=http://+:5000
ENV ASPNETCORE_ENVIRONMENT=Development

# Expose port 5000 (documentation for other developers).
EXPOSE 5000

# The command that runs when the container starts.
ENTRYPOINT ["dotnet", "PatientManagement.API.dll"]
