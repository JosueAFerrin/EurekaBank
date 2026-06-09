using EurekaBank.DTOs.Requests;
using EurekaBank.DTOs.Responses;

namespace EurekaBank.Services.Interfaces;

public interface IMovimientoService
{
    Task<IEnumerable<MovimientoDto>> ObtenerMovimientosPorCuentaAsync(string cuentaSesion);
    Task<MovimientoDto> RegistrarMovimientoAsync(MovimientoRequest request);
}
