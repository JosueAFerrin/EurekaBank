using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using EurekaBank.Data;
using EurekaBank.Services.Implementations;
using EurekaBank.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// ── Entity Framework Core - MySQL (AWS RDS) ──
var connectionString = builder.Configuration.GetConnectionString("EurekaBankDB")!;
builder.Services.AddDbContext<EurekaBankContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// ── Autenticación JWT ──
var jwtKey = builder.Configuration["Jwt:Key"]!;
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidateAudience = true,
        ValidAudience = builder.Configuration["Jwt:Audience"],
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

// ── Inyección de dependencias - Servicios ──
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ICuentaService, CuentaService>();
builder.Services.AddScoped<IMovimientoService, MovimientoService>();

// ── Controllers y OpenAPI ──
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// ── CORS - Permitir múltiples clientes (web, mobile, escritorio) ──
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowClients", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// ── Verificar conexión a la base de datos al iniciar ──
using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    var context = scope.ServiceProvider.GetRequiredService<EurekaBankContext>();

    try
    {
        if (await context.Database.CanConnectAsync())
        {
            logger.LogInformation("✅ Conexión exitosa a la base de datos AWS RDS");
            logger.LogInformation("   Servidor: {Server}", 
                builder.Configuration.GetConnectionString("EurekaBankDB")!
                    .Split(';').FirstOrDefault(s => s.StartsWith("Server="))?.Replace("Server=", ""));
        }
        else
        {
            logger.LogError("❌ No se pudo conectar a la base de datos");
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "❌ Error al conectar con la base de datos: {Message}", ex.Message);
    }
}

// ── Pipeline HTTP ──
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("AllowClients");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
