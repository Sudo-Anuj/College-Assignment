using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using LoanOnboarding.Abstraction;
using LoanOnboarding.Service;
using LoanOnboarding.Persistence;
using MongoDB.Driver;
using Microsoft.AspNetCore.Mvc;
using LoanOnboarding.Service.Repository;

var builder = WebApplication.CreateBuilder(args);



builder.Services.AddSingleton<IMongoClient>(sp =>
{
    var connectionString = Environment.GetEnvironmentVariable("ConnectionString");

    if (string.IsNullOrEmpty(connectionString))
        throw new Exception("ConnectionString environment variable is missing");

    return new MongoClient(connectionString);
});



builder.Services.AddScoped<IMongoDatabase>(sp =>
{
    var client = sp.GetRequiredService<IMongoClient>();
    return client.GetDatabase("LoanOnboardingDb");
});


builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IKycRepository, KycRepository>();
builder.Services.AddScoped<IVerificationRepository, VerificationRepository>();
builder.Services.AddScoped<IOtpRepository,OtpRepository>();
builder.Services.AddScoped<IFinalStatusRepository,FinalStatusRepository>();

builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy =>
        {
            policy.WithOrigins("http://localhost:5173")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });

//  options.AddPolicy("Allowuser",
//         policy =>
//         {
//             policy.WithOrigins("http://0.0.0.0:80")
//                   .AllowAnyHeader()
//                   .AllowAnyMethod();
//         });
       
        
});

var secretKey = Environment.GetEnvironmentVariable("JWT_SECRET");
if (string.IsNullOrEmpty(secretKey))
{
    throw new Exception("JWT_SECRET environment variable is missing.");
}
var issuer = Environment.GetEnvironmentVariable("JWT_ISSUER") ?? "LoanOnboardingAPI";
var audience = Environment.GetEnvironmentVariable("JWT_AUDIENCE") ?? "LoanOnboardingClients";

var key = Encoding.UTF8.GetBytes(secretKey);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = issuer,
        ValidAudience = audience,
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});






builder.Services.AddControllers()
.ConfigureApiBehaviorOptions(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var firstError = context.ModelState
            .Values
            .SelectMany(v => v.Errors)
            .FirstOrDefault()?.ErrorMessage;

        return new BadRequestObjectResult(new
        {
            Message = firstError
        });
    };
});




builder.Services.AddAuthorization();

var app = builder.Build();

// --------------------------
// Middleware
// --------------------------
app.UseCors("AllowFrontend");

app.UseAuthentication(); 
app.UseAuthorization();

app.MapControllers();

app.Run();