using System.ComponentModel.DataAnnotations;

namespace EurekaBank.DTOs.Requests;

public class LoginRequest
{
    [Required(ErrorMessage = "El código de usuario es obligatorio")]
    public string Usuario { get; set; } = null!;

    [Required(ErrorMessage = "La clave es obligatoria")]
    public string Clave { get; set; } = null!;
}
