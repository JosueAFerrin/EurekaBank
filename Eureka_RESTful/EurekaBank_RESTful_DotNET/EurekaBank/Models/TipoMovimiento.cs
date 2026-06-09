using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EurekaBank.Models;

[Table("TipoMovimiento")]
public class TipoMovimiento
{
    [Key]
    [Column("chr_tipocodigo")]
    [StringLength(3)]
    public string ChrTipocodigo { get; set; } = null!;

    [Column("vch_tipodescripcion")]
    [StringLength(40)]
    public string? VchTipmodescripcion { get; set; }

    [Column("vch_tipoaccion")]
    [StringLength(10)]
    public string? VchTipmoaccion { get; set; }

    [Column("vch_tipoestado")]
    [StringLength(15)]
    public string? ChrTipmoestado { get; set; }

    // Navegación
    public ICollection<Movimiento> Movimientos { get; set; } = new List<Movimiento>();
}
