namespace EurekaBank.DTOs.Responses;

public class UsuarioResponse
{
    public string CodigoUsuario { get; set; } = null!;
    public string? Rol { get; set; }
    public string? Estado { get; set; }
    public string? CodigoEmpleado { get; set; }
    public string? NombreEmpleado { get; set; }
    public string? Token { get; set; }
}
