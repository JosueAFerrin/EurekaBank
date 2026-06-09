namespace EurekaBank.DTOs.Responses;

public class MovimientoDto
{
    public int Codigo { get; set; }
    public string? CuentaSesion { get; set; }
    public int TipoMovimientoCodigo { get; set; }
    public string? TipoMovimientoDescripcion { get; set; }
    public string? Accion { get; set; }
    public DateTime Fecha { get; set; }
    public decimal Monto { get; set; }
    public string? CuentaReferencia { get; set; }
    public string? CodigoEmpleado { get; set; }
    public int Contador { get; set; }
}
