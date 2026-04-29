# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copy solution file
COPY Loan_Onboarding_service.sln ./

# Copy all project folders
COPY src/LoanOnboarding.Api/ ./src/LoanOnboarding.Api/
COPY src/LoanOnboarding.Service/ ./src/LoanOnboarding.Service/
COPY src/LoanOnboarding.Persistence/ ./src/LoanOnboarding.Persistence/
COPY src/LoanOnboarding.Client/ ./src/LoanOnboarding.Client/
COPY src/LoanOnboarding.Abstraction/ ./src/LoanOnboarding.Abstraction/

# Restore all projects (local project references)
RUN dotnet restore

# Publish API project
RUN dotnet publish src/LoanOnboarding.Api/LoanOnboarding.Api.csproj -c Release -o out

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

# Copy published output
COPY --from=build /app/out .

EXPOSE 8080

# Start the API
ENTRYPOINT ["dotnet", "LoanOnboarding.Api.dll"]