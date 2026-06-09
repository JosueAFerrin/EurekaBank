using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EurekaBank.Models;

[Table("Movimiento")]
public class Movimiento
{
    [Column("int_movinumero")]
    public int IntMovicodigo { get; set; }

    [Column("chr_cuencodigo")]
    [StringLength(8)]
    public string? ChrCuession { get; set; }

    [Column("chr_tipocodigo")]
    [StringLength(3)]
    public string ChrTipocodigo { get; set; } = null!;

    [Column("dtt_movifecha")]
    public DateTime DttMovifecha { get; set; }

    [Column("dec_moviimporte", TypeName = "decimal(12,2)")]
    public decimal DecMovimonto { get; set; }

    [Column("chr_cuenreferencia")]
    [StringLength(8)]
    public string? ChrCuessionreferencia { get; set; }

    [Column("chr_emplcodigo")]
    [StringLength(4)]
    public string? ChrEmplcodigo { get; set; }

    [NotMapped]
    public int IntMovicontador { get; set; }

    // Navegación
    [ForeignKey("ChrCuession")]
    public Cuenta? Cuenta { get; set; }

    [ForeignKey("ChrTipocodigo")]
    public TipoMovimiento? TipoMovimiento { get; set; }

    [ForeignKey("ChrEmplcodigo")]
    public Empleado? Empleado { get; set; }
}
