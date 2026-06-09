using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EurekaBank.Models;

[Table("Empleado")]
public class Empleado
{
    [Key]
    [Column("chr_emplcodigo")]
    [StringLength(4)]
    public string ChrEmplcodigo { get; set; } = null!;

    [Column("vch_emplpaterno")]
    [StringLength(25)]
    public string? VchEmplpaterno { get; set; }

    [Column("vch_emplmaterno")]
    [StringLength(25)]
    public string? VchEmplmaterno { get; set; }

    [Column("vch_emplnombre")]
    [StringLength(30)]
    public string? VchEmplnombre { get; set; }

    [Column("vch_emplciudad")]
    [StringLength(30)]
    public string? VchEmplciudad { get; set; }

    [Column("vch_empldireccion")]
    [StringLength(50)]
    public string? VchEmpldireccion { get; set; }

}
