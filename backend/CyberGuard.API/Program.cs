using System.Text;
using CyberGuard.API.Data;
using CyberGuard.API.Interfaces;
using CyberGuard.API.Middleware;
using CyberGuard.API.Repositories;
using CyberGuard.API.Security;
using CyberGuard.API.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

using System.Net.NetworkInformation;

// Check if port 5023 is already in use by another listener
try
{
    var ipProperties = IPGlobalProperties.GetIPGlobalProperties();
    var activeTcpListeners = ipProperties.GetActiveTcpListeners();
    if (activeTcpListeners.Any(l => l.Port == 5023))
    {
        Console.WriteLine("==========================================================================");
        Console.WriteLine("⚠️ WARNING: Port 5023 is already in use by another active service.");
        Console.WriteLine("An instance of CyberGuardLab API is likely already running. Exiting gracefully.");
        Console.WriteLine("==========================================================================");
        return; // Graceful exit
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Port check validation failed: {ex.Message}. Continuing startup...");
}

var builder = WebApplication.CreateBuilder(args);

// Add Database Context
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configure Authentication & JWT
var jwtKey = builder.Configuration["Jwt:Key"];
if (string.IsNullOrEmpty(jwtKey))
{
    throw new InvalidOperationException("JWT Key is not configured in appsettings.json.");
}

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

        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],

        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        ClockSkew = TimeSpan.Zero // Set clock skew to zero to invalidate tokens immediately on expiration
    };
});

builder.Services.AddAuthorization();

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy", policy =>
    {
        var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
        if (allowedOrigins.Length > 0)
        {
            policy.WithOrigins(allowedOrigins)
                  .AllowAnyMethod()
                  .AllowAnyHeader()
                  .AllowCredentials();
        }
        else
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        }
    });
});

// Dependency Injection Configurations
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IScanJobRepository, ScanJobRepository>();
builder.Services.AddScoped<IScanResultRepository, ScanResultRepository>();
builder.Services.AddScoped<IScanScheduleRepository, ScanScheduleRepository>();
builder.Services.AddScoped<IPortScanner, PortScanner>();
builder.Services.AddScoped<INetworkScanner, NetworkScanner>();
builder.Services.AddScoped<IVulnerabilityScanner, VulnerabilityScanner>();
builder.Services.AddScoped<IMalwareScanner, MalwareScanner>();
builder.Services.AddScoped<IPacketAnalyzer, PacketAnalyzer>();
builder.Services.AddScoped<IPasswordHasher, BCryptPasswordHasher>();
builder.Services.AddScoped<ITokenService, JwtTokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IAssetService, AssetService>();
builder.Services.AddScoped<IScanService, ScanService>();
builder.Services.AddHostedService<ScanSchedulerService>();

// Add Controllers and API explorer
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Configure Swagger with JWT Authorization Button
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "CyberGuardLab API",
        Version = "v1",
        Description = "Clean Architecture production-ready Web API for CyberGuardLab vulnerability scanner portal"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT Authorization header using the Bearer scheme. \r\n\r\nEnter 'Bearer' [space] and then your token in the text input below.\r\n\r\nExample: \"Bearer 12345abcdef\""
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>()
    });
});

var app = builder.Build();

// Enable Global Exception Middleware
app.UseMiddleware<ExceptionMiddleware>();

// Enable Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "CyberGuardLab API v1");
    });
}

app.UseHttpsRedirection();

// Apply CORS Policy
app.UseCors("CorsPolicy");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
