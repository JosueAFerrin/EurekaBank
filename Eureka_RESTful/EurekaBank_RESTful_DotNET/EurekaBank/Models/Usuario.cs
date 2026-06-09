using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EurekaBank.Models;

[Table("Usuario")]
public class Usuario
{
    [Key]
    [Column("chr_emplcodigo")]
    [StringLength(4)]
    public string ChrEmplcodigo { get; set; } = null!;

    [Column("vch_emplusuario")]
    [StringLength(20)]
    public string VchEmplusuario { get; set; } = null!;

    [Column("vch_emplclave")]
    [StringLength(50)]
    public string? VchEmplclave { get; set; }

    [Column("vch_emplestado")]
    [StringLength(15)]
    public string? VchEmplestado { get; set; }

    // Navegación
    [ForeignKey("ChrEmplcodigo")]
    public Empleado? Empleado { get; set; }
}
