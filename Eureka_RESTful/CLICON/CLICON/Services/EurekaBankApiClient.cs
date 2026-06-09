using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using CLICON.DTOs;

namespace CLICON.Services;

public class EurekaBankApiClient
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;
    public LoginResponse? CurrentUser { get; private set; }

    public EurekaBankApiClient(string baseUrl)
    {
        _httpClient = new HttpClient { BaseAddress = new Uri(baseUrl) };
        _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
    }

    public async Task<bool> LoginAsync(string usuario, string clave)
    {
        var request = new LoginRequest { Usuario = usuario, Clave = clave };
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/Auth/login", request);

            if (response.IsSuccessStatusCode)
            {
                CurrentUser = await response.Content.ReadFromJsonAsync<LoginResponse>(_jsonOptions);
                if (CurrentUser?.Token != null)
                {
                    _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", CurrentUser.Token);
                    return true;
                }
            }
        }
        catch (HttpRequestException)
        {
            Console.WriteLine("\n[ERROR] No se pudo conectar a la API. Asegúrese de que la API de EurekaBank esté en ejecución (http://localhost:5154).");
        }

        return false;
    }

    public void Logout()
    {
        CurrentUser = null;
        _httpClient.DefaultRequestHeaders.Authorization = null;
    }

    public async Task<List<CuentaDto>> GetCuentasAsync()
    {
        var response = await _httpClient.GetAsync("api/Cuentas");
        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<List<CuentaDto>>(_jsonOptions) ?? new List<CuentaDto>();
        }
        return new List<CuentaDto>();
    }

    public async Task<List<CuentaDto>> GetCuentasPorClienteAsync(string codigoCliente)
    {
        var response = await _httpClient.GetAsync($"api/Cuentas/cliente/{codigoCliente}");
        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<List<CuentaDto>>(_jsonOptions) ?? new List<CuentaDto>();
        }
        return new List<CuentaDto>();
    }

    public async Task<List<MovimientoDto>> GetMovimientosAsync(string cuentaSesion)
    {
        var response = await _httpClient.GetAsync($"api/Movimientos/cuenta/{cuentaSesion}");
        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<List<MovimientoDto>>(_jsonOptions) ?? new List<MovimientoDto>();
        }
        return new List<MovimientoDto>();
    }

    public async Task<(bool success, string message, MovimientoDto? movimiento)> RegistrarMovimientoAsync(MovimientoRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync("api/Movimientos", request);
        
        if (response.IsSuccessStatusCode)
        {
            var movimiento = await response.Content.ReadFromJsonAsync<MovimientoDto>(_jsonOptions);
            return (true, "Movimiento registrado exitosamente.", movimiento);
        }

        var errorResponse = await response.Content.ReadAsStringAsync();
        return (false, $"Error al registrar movimiento: {errorResponse}", null);
    }
}
