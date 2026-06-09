using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using EurekaBank.Data;
using EurekaBank.DTOs.Requests;
using EurekaBank.DTOs.Responses;
using EurekaBank.Services.Interfaces;

namespace EurekaBank.Services.Implementations;

public class AuthService : IAuthService
{
    private readonly EurekaBankContext _context;
    private readonly IConfiguration _configuration;

    public AuthService(EurekaBankContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task<UsuarioResponse?> LoginAsync(LoginRequest request)
    {
        // Hash de la contraseña con SHA1
        var hashBytes = System.Security.Cryptography.SHA1.HashData(System.Text.Encoding.UTF8.GetBytes(request.Clave));
        var hashString = BitConverter.ToString(hashBytes).Replace("-", "").ToLower();

        var usuario = await _context.Usuarios
            .Include(u => u.Empleado)
            .FirstOrDefaultAsync(u =>
                u.VchEmplusuario == request.Usuario &&
                u.VchEmplclave == hashString &&
                u.VchEmplestado == "ACTIVO");

        if (usuario == null)
            return null;

        var token = GenerarToken(usuario);

        return new UsuarioResponse
        {
            CodigoUsuario = usuario.VchEmplusuario,
            Rol = "empleado", // El rol ya no está en la BD, lo forzamos a empleado
            Estado = usuario.VchEmplestado,
            CodigoEmpleado = usuario.ChrEmplcodigo,
            NombreEmpleado = usuario.Empleado != null
                ? $"{usuario.Empleado.VchEmplnombre} {usuario.Empleado.VchEmplpaterno}"
                : null,
            Token = token
        };
    }

    public Task<bool> ValidarTokenAsync(string token)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!);

        try
        {
            tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidIssuer = _configuration["Jwt:Issuer"],
                ValidateAudience = true,
                ValidAudience = _configuration["Jwt:Audience"],
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            }, out _);

            return Task.FromResult(true);
        }
        catch
        {
            return Task.FromResult(false);
        }
    }

    private string GenerarToken(Models.Usuario usuario)
    {
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.VchEmplusuario),
            new Claim(ClaimTypes.Role, "empleado"),
            new Claim("empleado", usuario.ChrEmplcodigo ?? "")
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
