namespace CLICON.DTOs;

public class MovimientoRequest
{
    public string CuentaSesion { get; set; } = null!;
    public int TipoMovimiento { get; set; }
    public decimal Monto { get; set; }
    public string? CuentaReferencia { get; set; }
    public string CodigoEmpleado { get; set; } = null!;
}
