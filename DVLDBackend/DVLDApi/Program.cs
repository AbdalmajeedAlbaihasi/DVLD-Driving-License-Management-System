using DVLDAPI.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using DVLDBusiness;
using DVLDDataAccess;
using DVLDDataAccess.Entities;
using DVLDDataAccessLayer;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var jwtSection = builder.Configuration.GetSection("Jwt");

builder.Services.Configure<JwtSettings>(jwtSection);

var jwtSettings = jwtSection.Get<JwtSettings>()
    ?? throw new InvalidOperationException("JWT settings are missing.");

if (string.IsNullOrWhiteSpace(jwtSettings.Issuer) ||
    string.IsNullOrWhiteSpace(jwtSettings.Audience) ||
    string.IsNullOrWhiteSpace(jwtSettings.Key) ||
    jwtSettings.ExpirationMinutes <= 0)
{
    throw new InvalidOperationException("Invalid JWT configuration.");
}


byte[] keyBytes = Convert.FromBase64String(jwtSettings.Key);

if (keyBytes.Length < 32)
{
    throw new InvalidOperationException("JWT key must be at least 32 bytes.");
}

builder.Services.AddSingleton<JwtTokenService>();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtSettings.Issuer,

            ValidateAudience = true,
            ValidAudience = jwtSettings.Audience,

            ValidateLifetime = true,
            RequireExpirationTime = true,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(keyBytes),

            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme)
        .RequireAuthenticatedUser()
        .Build();
});



builder.Services.AddDbContext<DVLDContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<clsPeopleDataAccess>();
builder.Services.AddScoped<clsPeopleBusiness>();

builder.Services.AddScoped<clsApplicationsTypeDataAccess>();
builder.Services.AddScoped<clsApplicationsTypeBusiness>();

builder.Services.AddScoped<clsUsersDataAccess>();
builder.Services.AddScoped<clsUsersBusiness>();

builder.Services.AddScoped<clsTestTypeDataAccess>();
builder.Services.AddScoped<clsTestTypeBusiness>();

builder.Services.AddScoped<clsLocalDrivingLicenseApplicationDataAccess>();
builder.Services.AddScoped<clsLocalDrivingLicenseApplicationBusiness>();

builder.Services.AddScoped<clsApplicationsDataAccess>();
builder.Services.AddScoped<clsApplicationsBusiness>();

builder.Services.AddScoped<clsNationalitiesData>();
builder.Services.AddScoped<clsNationalitiesBusiness>();

builder.Services.AddScoped<clsLicenseClassesDataAccess>();
builder.Services.AddScoped<clsLicenseClassesBusiness>();

builder.Services.AddScoped<clsTestAppointmentDataAccess>();
builder.Services.AddScoped<clsTestAppointmentBusiness>();

builder.Services.AddScoped<clsTestDataAccess>();
builder.Services.AddScoped<clsTestBusiness>();

builder.Services.AddScoped<clsRetakeTestDataAccess>();
builder.Services.AddScoped<clsRetakeTestBusiness>();

builder.Services.AddScoped<clsLicenseDataAccess>();
builder.Services.AddScoped<clsLicenseBusiness>();

builder.Services.AddScoped<clsDriverDataAccess>();
builder.Services.AddScoped<clsDriverBusiness>();

builder.Services.AddScoped<clsInternationalLicenseDataAccess>();
builder.Services.AddScoped<clsInternationalLicenseBusiness>();

builder.Services.AddScoped<clsLicenseRenewalDataAccess>();
builder.Services.AddScoped<clsLicenseRenewalBusiness>();

builder.Services.AddScoped<clsLicenseReplacementDataAccess>();
builder.Services.AddScoped<clsLicenseReplacementBusiness>();

builder.Services.AddScoped<clsDetainedLicenseDataAccess>();
builder.Services.AddScoped<clsDetainedLicenseBusiness>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
