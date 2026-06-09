using System.ComponentModel.DataAnnotations;

namespace EurekaBank.DTOs.Requests;

public class MovimientoRequest
{
    [Required(ErrorMessage = "La cuenta de sesión es obligatoria")]
    [StringLength(8)]
    public string CuentaSesion { get; set; } = null!;

    [Required(ErrorMessage = "El tipo de movimiento es obligatorio")]
    public int TipoMovimiento { get; set; }

    [Required(ErrorMessage = "El monto es obligatorio")]
    [Range(0.01, double.MaxValue, ErrorMessage = "El monto debe ser mayor a 0")]
    public decimal Monto { get; set; }

    [StringLength(8)]
    public string? CuentaReferencia { get; set; }

    [Required(ErrorMessage = "El código de empleado es obligatorio")]
    [StringLength(4)]
    public string CodigoEmpleado { get; set; } = null!;
}
