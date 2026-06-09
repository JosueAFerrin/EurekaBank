using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EurekaBank.Models;

[Table("Cuenta")]
public class Cuenta
{
    [Key]
    [Column("chr_cuencodigo")]
    [StringLength(8)]
    public string ChrCuession { get; set; } = null!;

    [Column("chr_cliecodigo")]
    [StringLength(5)]
    public string? ChrCuencodigo { get; set; }

    [Column("chr_monecodigo")]
    [StringLength(2)]
    public string? VchCuenmoneda { get; set; }

    [Column("dec_cuensaldo", TypeName = "decimal(12,2)")]
    public decimal DecCuensaldo { get; set; }

    [Column("chr_sucucodigo")]
    [StringLength(3)]
    public string? ChrSucucodigo { get; set; }

    [Column("int_cuencontmov")]
    public int IntCuencontmov { get; set; }

    [Column("vch_cuenestado")]
    [StringLength(15)]
    public string? ChrCuenestado { get; set; }

    [Column("dtt_cuenfechacreacion")]
    public DateTime? DttCuenfechaCreacion { get; set; }

    [Column("chr_cuenclave")]
    [StringLength(6)]
    public string? ChrCueclave { get; set; }

    // Navegación
    [ForeignKey("ChrCuencodigo")]
    public Cliente? Cliente { get; set; }

    [ForeignKey("ChrSucucodigo")]
    public Sucursal? Sucursal { get; set; }

    public ICollection<Movimiento> Movimientos { get; set; } = new List<Movimiento>();
}
