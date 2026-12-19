using GestorIA.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GestorIA.Infrastructure.Data;

public class GestorIADbContext(DbContextOptions<GestorIADbContext> options) : DbContext(options)
{
    public DbSet<Estado> Estados => Set<Estado>();
    public DbSet<Municipio> Municipios => Set<Municipio>();
    public DbSet<Sucursal> Sucursales => Set<Sucursal>();
    public DbSet<TipoTramite> TiposTramite => Set<TipoTramite>();
    public DbSet<Permiso> Permisos => Set<Permiso>();
    public DbSet<Gestor> Gestores => Set<Gestor>();
    public DbSet<Arrendador> Arrendadores => Set<Arrendador>();
    public DbSet<Contrato> Contratos => Set<Contrato>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Sucursal>().Ignore(s => s.EstadoGeneral);

        modelBuilder.Entity<Contrato>()
            .Property(c => c.RentaMensual)
            .HasPrecision(12, 2);

        modelBuilder.Entity<Estado>()
            .HasIndex(e => e.Clave)
            .IsUnique();

        modelBuilder.Entity<Usuario>()
            .HasIndex(u => u.Email)
            .IsUnique();
    }
}
