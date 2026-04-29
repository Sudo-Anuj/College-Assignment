# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app

# Copy solution file
COPY LoanManagementService.sln ./

# Copy all project folders
COPY src/LMS.Abstraction/ ./src/LMS.Abstraction/
COPY src/LMS.Api/ ./src/LMS.Api/
COPY src/LMS.Service/ ./src/LMS.Service/
COPY src/LMS.Persistance/ ./src/LMS.Persistance/
COPY src/LMS.Client/ ./src/LMS.Client/
COPY Packages ./Packages

# Restore all projects (local project references)
RUN dotnet restore -s ./Packages/ -s https://api.nuget.org/v3/index.json

# Publish API project
RUN dotnet publish src/LMS.Api/LMS.Api.csproj -c Release -o out

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app

# Copy published output
COPY --from=build /app/out .

EXPOSE 8080

# Start the API
ENTRYPOINT ["dotnet", "LMS.Api.dll"]