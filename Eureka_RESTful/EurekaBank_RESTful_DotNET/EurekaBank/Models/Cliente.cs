using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EurekaBank.Models;

[Table("Cliente")]
public class Cliente
{
    [Key]
    [Column("chr_cliecodigo")]
    [StringLength(5)]
    public string ChrCliecodigo { get; set; } = null!;

    [Column("vch_cliepaterno")]
    [StringLength(25)]
    public string? VchCliepaterno { get; set; }

    [Column("vch_cliematerno")]
    [StringLength(25)]
    public string? VchCliematerno { get; set; }

    [Column("vch_clienombre")]
    [StringLength(30)]
    public string? VchClienombre { get; set; }

    [Column("chr_cliedni")]
    [StringLength(8)]
    public string? ChrCliedni { get; set; }

    [Column("vch_clieciudad")]
    [StringLength(30)]
    public string? VchClieciudad { get; set; }

    [Column("vch_cliedireccion")]
    [StringLength(50)]
    public string? VchCliedireccion { get; set; }

    [Column("vch_clietelefono")]
    [StringLength(20)]
    public string? VchClietelefono { get; set; }

    [Column("vch_clieemail")]
    [StringLength(50)]
    public string? VchClieemail { get; set; }

    // Navegación
    public ICollection<Cuenta> Cuentas { get; set; } = new List<Cuenta>();
}
