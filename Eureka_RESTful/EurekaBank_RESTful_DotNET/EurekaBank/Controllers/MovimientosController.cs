using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EurekaBank.DTOs.Requests;
using EurekaBank.Services.Interfaces;

namespace EurekaBank.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MovimientosController : ControllerBase
{
    private readonly IMovimientoService _movimientoService;

    public MovimientosController(IMovimientoService movimientoService)
    {
        _movimientoService = movimientoService;
    }

    /// <summary>
    /// Obtiene todos los movimientos de una cuenta.
    /// </summary>
    [HttpGet("cuenta/{cuentaSesion}")]
    public async Task<IActionResult> ObtenerPorCuenta(string cuentaSesion)
    {
        var movimientos = await _movimientoService
            .ObtenerMovimientosPorCuentaAsync(cuentaSesion);
        return Ok(movimientos);
    }

    /// <summary>
    /// Registra un nuevo movimiento (depósito, retiro o transferencia).
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Registrar([FromBody] MovimientoRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var resultado = await _movimientoService.RegistrarMovimientoAsync(request);
            return CreatedAtAction(
                nameof(ObtenerPorCuenta),
                new { cuentaSesion = resultado.CuentaSesion },
                resultado);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }
}
