
using HospitalTickets.Api.Data;
using Microsoft.EntityFrameworkCore;
using HospitalTickets.Api.Entities;
using HospitalTickets.Api.Services;
using Microsoft.AspNetCore.Identity;
using HospitalTickets.Api.Settings;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using HospitalTickets.Api.Services.Users;
using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;
using HospitalTickets.Api.Services.Departments;
using HospitalTickets.Api.Services.TicketCategories;
using HospitalTickets.Api.Services.AssetTypes;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// DATABASE CONFIGURATION
// ==========================================

var databasePath = Path.Combine(
    builder.Environment.ContentRootPath,
    "..",
    "..",
    "Database",
    "hospital_tickets.db"
);

var databaseDirectory = Path.GetDirectoryName(databasePath)!;

Directory.CreateDirectory(databaseDirectory);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite($"Data Source={databasePath}")
);

// ==========================================
// SERVICES
// ==========================================

builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddPolicy("HospitalTicketsFrontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

builder.Services.AddOpenApi();
builder.Services.AddScoped<RefreshTokenService>();

builder.Services.AddScoped<IPasswordHasher<UserEntity>, PasswordHasher<UserEntity>>();
builder.Services.AddScoped<PasswordService>();

builder.Services.AddScoped<AdminSetupService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<DepartmentService>();
builder.Services.AddScoped<TicketCategoryService>();
builder.Services.AddScoped<AssetTypeService>();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.ParameterLocation.Header,
        Description = "Introducí el Access Token JWT. No agregués la palabra Bearer."
    });

    options.AddSecurityRequirement(document =>
        new Microsoft.OpenApi.OpenApiSecurityRequirement
        {
            {
                new Microsoft.OpenApi.OpenApiSecuritySchemeReference(
                    "Bearer",
                    document
                ),
                new List<string>()
            }
        });
});


builder.Services
    .AddOptions<JwtSettings>()
    .Bind(builder.Configuration.GetSection(JwtSettings.SectionName))
    .Validate(
        settings =>
            !string.IsNullOrWhiteSpace(settings.Issuer) &&
            !string.IsNullOrWhiteSpace(settings.Audience) &&
            !string.IsNullOrWhiteSpace(settings.SecretKey) &&
            settings.SecretKey.Length >= 44 &&
            settings.AccessTokenExpirationMinutes > 0 &&
            settings.RefreshTokenExpirationDays > 0,
        "La configuración JWT es inválida.")
    .ValidateOnStart();

var jwtSettings = builder.Configuration
.GetSection(JwtSettings.SectionName)
.Get<JwtSettings>()!;

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtSettings.Issuer,

            ValidateAudience = true,
            ValidAudience = jwtSettings.Audience,

            ValidateLifetime = true,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSettings.SecretKey)
            ),

            ClockSkew = TimeSpan.Zero
        };

        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
{
    var userIdValue = context.Principal?
        .FindFirstValue(ClaimTypes.NameIdentifier);

    var tokenVersionValue = context.Principal?
        .FindFirst("token_version")?.Value;

    if (!Guid.TryParse(userIdValue, out var userId) ||
        !int.TryParse(tokenVersionValue, out var tokenVersion))
    {
        context.Fail("Token sin identificador o versión válida.");
        return;
    }

    var dbContext = context.HttpContext.RequestServices
        .GetRequiredService<AppDbContext>();

    var user = await dbContext.Users
        .AsNoTracking()
        .Where(u => u.Id == userId)
        .Select(u => new
        {
            u.IsActive,
            u.TokenVersion
        })
        .FirstOrDefaultAsync();

    if (user is null || !user.IsActive)
    {
        context.Fail("La cuenta de usuario no existe o está inactiva.");
        return;
    }

    if (user.TokenVersion != tokenVersion)
    {
        context.Fail("El token ya no es válido.");
    }
}
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddScoped<JwtTokenService>();

var app = builder.Build();
// ==========================================
// DATABASE INITIALIZATION
// ==========================================

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    await DbInitializer.InitializeAsync(dbContext);
}

// ==========================================
// INITIAL ADMIN SETUP
// ==========================================

if (args.Contains("--setup-admin", StringComparer.OrdinalIgnoreCase))
{
    using var scope = app.Services.CreateScope();

    var adminSetupService = scope.ServiceProvider
        .GetRequiredService<AdminSetupService>();

    await adminSetupService.CreateInitialAdminAsync();

    return;
}

// ==========================================
// HTTP REQUEST PIPELINE
// ==========================================

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("HospitalTicketsFrontend");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
