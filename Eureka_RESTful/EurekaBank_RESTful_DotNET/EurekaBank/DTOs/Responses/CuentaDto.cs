namespace EurekaBank.DTOs.Responses;

public class CuentaDto
{
    public string CuentaSesion { get; set; } = null!;
    public string? CodigoCliente { get; set; }
    public string? NombreCliente { get; set; }
    public string? Moneda { get; set; }
    public decimal Saldo { get; set; }
    public string? CodigoSucursal { get; set; }
    public string? NombreSucursal { get; set; }
    public int ContadorMovimientos { get; set; }
    public string? Estado { get; set; }
    public DateTime? FechaCreacion { get; set; }
}
