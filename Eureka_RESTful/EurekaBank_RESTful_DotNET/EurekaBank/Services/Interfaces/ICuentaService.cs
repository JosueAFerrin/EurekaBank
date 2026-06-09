using EurekaBank.DTOs.Responses;

namespace EurekaBank.Services.Interfaces;

public interface ICuentaService
{
    Task<IEnumerable<CuentaDto>> ObtenerCuentasPorClienteAsync(string codigoCliente);
    Task<CuentaDto?> ObtenerCuentaPorSesionAsync(string cuentaSesion);
    Task<IEnumerable<CuentaDto>> ObtenerTodasLasCuentasAsync();
}
