using Microsoft.EntityFrameworkCore;
using EurekaBank.Models;

namespace EurekaBank.Data;

public class EurekaBankContext : DbContext
{
    public EurekaBankContext(DbContextOptions<EurekaBankContext> options)
        : base(options)
    {
    }

    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<Cuenta> Cuentas { get; set; }
    public DbSet<Empleado> Empleados { get; set; }
    public DbSet<Movimiento> Movimientos { get; set; }
    public DbSet<Sucursal> Sucursales { get; set; }
    public DbSet<TipoMovimiento> TipoMovimientos { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configurar relaciones
        modelBuilder.Entity<Cuenta>(entity =>
        {
            entity.HasOne(c => c.Cliente)
                  .WithMany(cl => cl.Cuentas)
                  .HasForeignKey(c => c.ChrCuencodigo);

            entity.HasOne(c => c.Sucursal)
                  .WithMany(s => s.Cuentas)
                  .HasForeignKey(c => c.ChrSucucodigo);
        });

        modelBuilder.Entity<Movimiento>(entity =>
        {
            entity.HasKey(m => new { m.ChrCuession, m.IntMovicodigo });

            entity.HasOne(m => m.Cuenta)
                  .WithMany(c => c.Movimientos)
                  .HasForeignKey(m => m.ChrCuession);

            entity.HasOne(m => m.TipoMovimiento)
                  .WithMany(t => t.Movimientos)
                  .HasForeignKey(m => m.ChrTipocodigo);

            entity.HasOne(m => m.Empleado)
                  .WithMany()
                  .HasForeignKey(m => m.ChrEmplcodigo);
        });


        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasOne(u => u.Empleado)
                  .WithMany()
                  .HasForeignKey(u => u.ChrEmplcodigo);
        });
    }
}
