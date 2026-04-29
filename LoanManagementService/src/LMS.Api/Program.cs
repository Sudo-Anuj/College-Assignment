using System.Security.Claims;
using System.Text;
using LMS.Abstraction;
using LMS.Persistance;
using LMS.Service;
using LoanOnboarding.Client;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Driver;
using Wallet.Client.WalletClient;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();

// MongoDb Config

string connectionUrl = builder.Configuration["MONGODB_CONNECTION_STRING"]
?? throw new Exception("MongoDB connection URL is NULL");
string databaseName = builder.Configuration["DATABASE_NAME"]
?? throw new Exception("Database Name URL is NULL");

builder.Services.AddSingleton<IMongoClient>(sp =>
{
    return new MongoClient(connectionUrl);
});

builder.Services.AddScoped<IMongoDatabase>(sp =>
{
    var client = sp.GetRequiredService<IMongoClient>();
    return client.GetDatabase(databaseName);
});

// MongoDb Config End

// cors issue 

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy =>
        {
            policy.WithOrigins("http://localhost:5173") // your frontend URL
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

//cors end

// JWT CONFIG


builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{
    //debug section 
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            Console.WriteLine("Token Received: " + context.Token);
            return Task.CompletedTask;
        },
        OnAuthenticationFailed = context =>
        {
            Console.WriteLine("Auth Failed: " + context.Exception.Message);
            return Task.CompletedTask;
        },
        OnChallenge = context =>
        {
            Console.WriteLine("OnChallenge Error: " + context.Error);
            Console.WriteLine("OnChallenge Desc: " + context.ErrorDescription);
            return Task.CompletedTask;
        }
    };
    //debug section end

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = false,
        ValidateIssuerSigningKey = true,

        // ValidIssuer = issuer,
        // ValidAudience = audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT_SECRET"])),
        RoleClaimType = ClaimTypes.Role,
        
    };
    options.Events = new JwtBearerEvents
    {
        OnForbidden = async context =>
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            context.Response.ContentType = "application/json";

            var response = new
            {
                status = 403,
                message = "You are not authorized to access this resource."
            };

            await context.Response.WriteAsJsonAsync(response);
        },
        //custom response on 401 response 
        OnChallenge = async context =>
        {
            context.HandleResponse();

            context.Response.StatusCode = 401;
            context.Response.ContentType = "application/json";

            await context.Response.WriteAsJsonAsync(new
            {
                status = 401,
                message = "Authentication failed. Invalid or missing token."
            });
        }
    }; 
});

// JWT Config END

// http client registration for external api calling
builder.Services.AddHttpClient();

// dependency injections
builder.Services.AddSingleton<MongoDbContext>();

builder.Services.AddScoped<ILoanService, LoanService>();
builder.Services.AddScoped<ILoanRepository, LoanRepository>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<LMS.Abstraction.IAuthService, AuthService>();
builder.Services.AddScoped<IBorrowerRepository, BorrowerRepository>();
builder.Services.AddScoped<IBorrowerService, BorrowerService>();

builder.Services.AddHttpClient<IWalletClient, WalletClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Wallet_Client_Base_URL"]) 
    ?? throw new Exception ("WalletClient Base URL Missing");
});

builder.Services.AddHttpClient<IVerifyClient, VerifyClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Onboarding_Client_Base_URL"])
    ?? throw new Exception ("OnboardingClient Base URL Missing");
});


// dependency injections end

var app = builder.Build();

app.MapControllers();
app.UseCors("AllowFrontend");

app.Run();