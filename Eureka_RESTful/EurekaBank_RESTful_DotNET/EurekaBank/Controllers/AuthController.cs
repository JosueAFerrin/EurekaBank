using Microsoft.AspNetCore.Mvc;
using EurekaBank.DTOs.Requests;
using EurekaBank.Services.Interfaces;

namespace EurekaBank.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// Autentica un usuario y retorna un token JWT.
    /// </summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var resultado = await _authService.LoginAsync(request);

        if (resultado == null)
            return Unauthorized(new { mensaje = "Credenciales inválidas o usuario inactivo." });

        return Ok(resultado);
    }

    /// <summary>
    /// Valida si un token JWT es válido.
    /// </summary>
    [HttpPost("validar-token")]
    public async Task<IActionResult> ValidarToken([FromBody] string token)
    {
        var esValido = await _authService.ValidarTokenAsync(token);

        if (!esValido)
            return Unauthorized(new { mensaje = "Token inválido o expirado." });

        return Ok(new { mensaje = "Token válido." });
    }
}
