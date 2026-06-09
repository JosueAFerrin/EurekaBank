using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EurekaBank.Models;

[Table("Sucursal")]
public class Sucursal
{
    [Key]
    [Column("chr_sucucodigo")]
    [StringLength(3)]
    public string ChrSucucodigo { get; set; } = null!;

    [Column("vch_sucunombre")]
    [StringLength(50)]
    public string? VchSucunombre { get; set; }

    [Column("vch_sucuciudad")]
    [StringLength(30)]
    public string? VchSucuciudad { get; set; }

    [Column("vch_sucudireccion")]
    [StringLength(50)]
    public string? VchSucudireccion { get; set; }

    // Navegación
    public ICollection<Cuenta> Cuentas { get; set; } = new List<Cuenta>();
}
