using Microsoft.EntityFrameworkCore;
using EurekaBank.Data;
using EurekaBank.DTOs.Requests;
using EurekaBank.DTOs.Responses;
using EurekaBank.Services.Interfaces;

namespace EurekaBank.Services.Implementations;

public class MovimientoService : IMovimientoService
{
    private readonly EurekaBankContext _context;

    public MovimientoService(EurekaBankContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<MovimientoDto>> ObtenerMovimientosPorCuentaAsync(string cuentaSesion)
    {
        return await _context.Movimientos
            .Include(m => m.TipoMovimiento)
            .Where(m => m.ChrCuession == cuentaSesion)
            .OrderByDescending(m => m.DttMovifecha)
            .Select(m => new MovimientoDto
            {
                Codigo = m.IntMovicodigo,
                CuentaSesion = m.ChrCuession,
                TipoMovimientoCodigo = int.Parse(m.ChrTipocodigo),
                TipoMovimientoDescripcion = m.TipoMovimiento != null
                    ? m.TipoMovimiento.VchTipmodescripcion : null,
                Accion = m.TipoMovimiento != null
                    ? m.TipoMovimiento.VchTipmoaccion : null,
                Fecha = m.DttMovifecha,
                Monto = m.DecMovimonto,
                CuentaReferencia = m.ChrCuessionreferencia,
                CodigoEmpleado = m.ChrEmplcodigo,
                Contador = m.IntMovicontador
            })
            .ToListAsync();
    }

    public async Task<MovimientoDto> RegistrarMovimientoAsync(MovimientoRequest request)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            // Obtener la cuenta principal
            var cuenta = await _context.Cuentas
                .FirstOrDefaultAsync(c => c.ChrCuession == request.CuentaSesion)
                ?? throw new InvalidOperationException(
                    $"La cuenta {request.CuentaSesion} no existe.");

            if (cuenta.ChrCuenestado != "ACTIVO")
                throw new InvalidOperationException("La cuenta no está activa.");

            string tipoMovString = request.TipoMovimiento.ToString("D3");

            // Obtener tipo de movimiento
            var tipoMov = await _context.TipoMovimientos
                .FirstOrDefaultAsync(t => t.ChrTipocodigo == tipoMovString)
                ?? throw new InvalidOperationException(
                    $"El tipo de movimiento {request.TipoMovimiento} no existe.");

            // Aplicar el movimiento según la acción
            if (tipoMov.VchTipmoaccion == "INGRESO")
            {
                cuenta.DecCuensaldo += request.Monto;
            }
            else if (tipoMov.VchTipmoaccion == "SALIDA")
            {
                if (cuenta.DecCuensaldo < request.Monto)
                    throw new InvalidOperationException("Saldo insuficiente.");

                cuenta.DecCuensaldo -= request.Monto;
            }

            // Incrementar contador de movimientos
            cuenta.IntCuencontmov++;

            // Crear el movimiento
            var movimiento = new Models.Movimiento
            {
                IntMovicodigo = cuenta.IntCuencontmov,
                ChrCuession = request.CuentaSesion,
                ChrTipocodigo = tipoMovString,
                DttMovifecha = DateTime.UtcNow,
                DecMovimonto = request.Monto,
                ChrCuessionreferencia = request.CuentaReferencia,
                ChrEmplcodigo = request.CodigoEmpleado,
                IntMovicontador = cuenta.IntCuencontmov
            };

            // Si hay cuenta referencia y es una transferencia, hacer el movimiento espejo
            if (!string.IsNullOrEmpty(request.CuentaReferencia))
            {
                var cuentaRef = await _context.Cuentas
                    .FirstOrDefaultAsync(c => c.ChrCuession == request.CuentaReferencia)
                    ?? throw new InvalidOperationException(
                        $"La cuenta de referencia {request.CuentaReferencia} no existe.");

                if (cuentaRef.ChrCuenestado != "ACTIVO")
                    throw new InvalidOperationException(
                        "La cuenta de referencia no está activa.");

                // Solo hacemos movimientos espejo si es una transferencia
                if (tipoMovString == "009") // 009 es Transferencia SALIDA (Tú envías)
                {
                    cuentaRef.DecCuensaldo += request.Monto;
                    cuentaRef.IntCuencontmov++;

                    var movimientoRef = new Models.Movimiento
                    {
                        IntMovicodigo = cuentaRef.IntCuencontmov,
                        ChrCuession = request.CuentaReferencia,
                        ChrTipocodigo = "008", // 008 es Transferencia INGRESO (Ellos reciben)
                        DttMovifecha = DateTime.UtcNow,
                        DecMovimonto = request.Monto,
                        ChrCuessionreferencia = request.CuentaSesion, // Tú eres el origen
                        ChrEmplcodigo = request.CodigoEmpleado,
                        IntMovicontador = cuentaRef.IntCuencontmov
                    };
                    _context.Movimientos.Add(movimientoRef);
                }
                else if (tipoMovString == "008") // 008 es Transferencia INGRESO (Tú recibes)
                {
                    if (cuentaRef.DecCuensaldo < request.Monto)
                        throw new InvalidOperationException("Saldo insuficiente en la cuenta de referencia.");

                    cuentaRef.DecCuensaldo -= request.Monto;
                    cuentaRef.IntCuencontmov++;

                    var movimientoRef = new Models.Movimiento
                    {
                        IntMovicodigo = cuentaRef.IntCuencontmov,
                        ChrCuession = request.CuentaReferencia,
                        ChrTipocodigo = "009", // 009 es Transferencia SALIDA (Ellos envían)
                        DttMovifecha = DateTime.UtcNow,
                        DecMovimonto = request.Monto,
                        ChrCuessionreferencia = request.CuentaSesion, // Tú eres el destino
                        ChrEmplcodigo = request.CodigoEmpleado,
                        IntMovicontador = cuentaRef.IntCuencontmov
                    };
                    _context.Movimientos.Add(movimientoRef);
                }
            }

            _context.Movimientos.Add(movimiento);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return new MovimientoDto
            {
                Codigo = movimiento.IntMovicodigo,
                CuentaSesion = movimiento.ChrCuession,
                TipoMovimientoCodigo = int.Parse(movimiento.ChrTipocodigo),
                TipoMovimientoDescripcion = tipoMov.VchTipmodescripcion,
                Accion = tipoMov.VchTipmoaccion,
                Fecha = movimiento.DttMovifecha,
                Monto = movimiento.DecMovimonto,
                CuentaReferencia = movimiento.ChrCuessionreferencia,
                CodigoEmpleado = movimiento.ChrEmplcodigo,
                Contador = movimiento.IntMovicontador
            };
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}
