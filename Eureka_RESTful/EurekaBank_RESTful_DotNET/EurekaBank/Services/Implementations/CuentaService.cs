using Microsoft.EntityFrameworkCore;
using EurekaBank.Data;
using EurekaBank.DTOs.Responses;
using EurekaBank.Services.Interfaces;

namespace EurekaBank.Services.Implementations;

public class CuentaService : ICuentaService
{
    private readonly EurekaBankContext _context;

    public CuentaService(EurekaBankContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<CuentaDto>> ObtenerCuentasPorClienteAsync(string codigoCliente)
    {
        return await _context.Cuentas
            .Include(c => c.Cliente)
            .Include(c => c.Sucursal)
            .Where(c => c.ChrCuencodigo == codigoCliente)
            .Select(c => MapToCuentaDto(c))
            .ToListAsync();
    }

    public async Task<CuentaDto?> ObtenerCuentaPorSesionAsync(string cuentaSesion)
    {
        var cuenta = await _context.Cuentas
            .Include(c => c.Cliente)
            .Include(c => c.Sucursal)
            .FirstOrDefaultAsync(c => c.ChrCuession == cuentaSesion);

        if (cuenta == null)
            return null;

        return MapToCuentaDto(cuenta);
    }

    public async Task<IEnumerable<CuentaDto>> ObtenerTodasLasCuentasAsync()
    {
        return await _context.Cuentas
            .Include(c => c.Cliente)
            .Include(c => c.Sucursal)
            .Select(c => MapToCuentaDto(c))
            .ToListAsync();
    }

    private static CuentaDto MapToCuentaDto(Models.Cuenta cuenta)
    {
        return new CuentaDto
        {
            CuentaSesion = cuenta.ChrCuession,
            CodigoCliente = cuenta.ChrCuencodigo,
            NombreCliente = cuenta.Cliente != null
                ? $"{cuenta.Cliente.VchClienombre} {cuenta.Cliente.VchCliepaterno} {cuenta.Cliente.VchCliematerno}"
                : null,
            Moneda = cuenta.VchCuenmoneda,
            Saldo = cuenta.DecCuensaldo,
            CodigoSucursal = cuenta.ChrSucucodigo,
            NombreSucursal = cuenta.Sucursal?.VchSucunombre,
            ContadorMovimientos = cuenta.IntCuencontmov,
            Estado = cuenta.ChrCuenestado,
            FechaCreacion = cuenta.DttCuenfechaCreacion
        };
    }
}
