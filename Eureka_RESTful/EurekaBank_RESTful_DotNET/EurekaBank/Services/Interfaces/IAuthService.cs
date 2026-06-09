using EurekaBank.DTOs.Requests;
using EurekaBank.DTOs.Responses;

namespace EurekaBank.Services.Interfaces;

public interface IAuthService
{
    Task<UsuarioResponse?> LoginAsync(LoginRequest request);
    Task<bool> ValidarTokenAsync(string token);
}
