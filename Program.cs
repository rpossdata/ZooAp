using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using ZooAPI.Data;
using ZooAPI.Data.Seeding;
using ZooAPI.Repositories;
using ZooAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Baza: Postgres+PostGIS (produkcja/działki) lub SQLite (Development bez Dockera)
var dbProvider = builder.Configuration.GetValue<string>("Database:Provider") ?? "Postgres";
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")!;

builder.Services.AddDbContext<ApplicationDbContext>((sp, options) =>
{
    if (dbProvider.Equals("Sqlite", StringComparison.OrdinalIgnoreCase))
    {
        options.UseSqlite(connectionString, sqlite => sqlite.UseNetTopologySuite());
    }
    else
    {
        options.UseNpgsql(connectionString, npgsql => npgsql.UseNetTopologySuite());
    }
});

builder.Services.AddScoped<IParcelRepository, ParcelRepository>();
builder.Services.AddScoped<IFarmRepository, FarmRepository>();
builder.Services.AddScoped<IFarmParcelRepository, FarmParcelRepository>();
builder.Services.AddScoped<IParcelService, ParcelService>();
builder.Services.AddScoped<IFarmParcelService, FarmParcelService>();
builder.Services.AddScoped<IFarmService, FarmService>();

// Uwierzytelnianie JWT
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
                builder.Configuration.GetSection("Jwt:Key").Value!)),
            ValidateIssuer = false,
            ValidateAudience = false
        };
    });

// CORS – tylko środowisko deweloperskie
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddControllers();
builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 50 * 1024 * 1024;
});

// Swagger z obsługą JWT
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name        = "Authorization",
        Type        = SecuritySchemeType.Http,
        Scheme      = "bearer",
        BearerFormat = "JWT",
        In          = ParameterLocation.Header,
        Description = "Wpisz token JWT (bez 'Bearer ' na początku)"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id   = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });

    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    c.IncludeXmlComments(xmlPath);
});

var app = builder.Build();

// Migracje / inicjalizacja bazy i seed
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    var useSqlite = dbProvider.Equals("Sqlite", StringComparison.OrdinalIgnoreCase);

    try
    {
        if (useSqlite)
        {
            // Development bez PostgreSQL – schemat z modelu + seed
            await db.Database.EnsureCreatedAsync();
            logger.LogInformation("Baza SQLite (zoo.db) gotowa.");
        }
        else
        {
            await db.Database.MigrateAsync();
            logger.LogInformation("Migracje PostgreSQL + PostGIS zastosowane.");
        }

        await UserSeedData.InitializeAsync(db);

        if (!useSqlite)
            await ParcelSeedData.InitializeAsync(db);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Błąd inicjalizacji bazy ({Provider}).", dbProvider);
        throw;
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
