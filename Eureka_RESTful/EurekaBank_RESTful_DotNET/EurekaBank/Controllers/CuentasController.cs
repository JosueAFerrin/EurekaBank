using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EurekaBank.Services.Interfaces;

namespace EurekaBank.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CuentasController : ControllerBase
{
    private readonly ICuentaService _cuentaService;

    public CuentasController(ICuentaService cuentaService)
    {
        _cuentaService = cuentaService;
    }

    /// <summary>
    /// Obtiene todas las cuentas registradas.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> ObtenerTodas()
    {
        var cuentas = await _cuentaService.ObtenerTodasLasCuentasAsync();
        return Ok(cuentas);
    }

    /// <summary>
    /// Obtiene una cuenta específica por su número de sesión.
    /// </summary>
    [HttpGet("{cuentaSesion}")]
    public async Task<IActionResult> ObtenerPorSesion(string cuentaSesion)
    {
        var cuenta = await _cuentaService.ObtenerCuentaPorSesionAsync(cuentaSesion);

        if (cuenta == null)
            return NotFound(new { mensaje = $"No se encontró la cuenta {cuentaSesion}." });

        return Ok(cuenta);
    }

    /// <summary>
    /// Obtiene todas las cuentas de un cliente específico.
    /// </summary>
    [HttpGet("cliente/{codigoCliente}")]
    public async Task<IActionResult> ObtenerPorCliente(string codigoCliente)
    {
        var cuentas = await _cuentaService.ObtenerCuentasPorClienteAsync(codigoCliente);
        return Ok(cuentas);
    }
}
