using Microsoft.EntityFrameworkCore;
using WebGimnasio.Api.Domain.Entities;

namespace WebGimnasio.Api.Infraestructure.Persistence;

public sealed class GimnasioDbContext : DbContext
{
    public GimnasioDbContext(DbContextOptions<GimnasioDbContext> options) : base(options) { }

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Plan> Planes => Set<Plan>();
    public DbSet<Membresia> Membresias => Set<Membresia>();
    public DbSet<Pago> Pagos => Set<Pago>();
    public DbSet<Asistencia> Asistencias => Set<Asistencia>();

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<WebGimnasio.Api.Domain.Common.EntityBase>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAtUtc = DateTime.UtcNow;
                    break;
                case EntityState.Modified:
                    entry.Entity.UpdatedAtUtc = DateTime.UtcNow;
                    break;
            }
        }
        return base.SaveChangesAsync(cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuración Cliente
        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.Documento).IsUnique();
            entity.Property(x => x.Documento).IsRequired().HasMaxLength(20);
            entity.Property(x => x.Nombre).IsRequired().HasMaxLength(100);
            entity.Property(x => x.Apellido).IsRequired().HasMaxLength(100);
            entity.Property(x => x.Email).IsRequired().HasMaxLength(100);
            entity.Property(x => x.Telefono).HasMaxLength(20);
            entity.HasQueryFilter(p => !p.IsDeleted);
        });

        // Configuración Plan
        modelBuilder.Entity<Plan>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Nombre).IsRequired().HasMaxLength(100);
            entity.Property(x => x.Precio).HasColumnType("decimal(10,2)");
            entity.HasQueryFilter(p => !p.IsDeleted);
        });

        // Configuración Membresia
        modelBuilder.Entity<Membresia>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasOne(x => x.Cliente)
                  .WithMany(x => x.Membresias)
                  .HasForeignKey(x => x.ClienteId);
            entity.HasOne(x => x.Plan)
                  .WithMany(x => x.Membresias)
                  .HasForeignKey(x => x.PlanId);
            entity.HasQueryFilter(p => !p.IsDeleted);
        });

        // Configuración Pago
        modelBuilder.Entity<Pago>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Monto).HasColumnType("decimal(10,2)");
            entity.Property(x => x.MetodoPago).HasMaxLength(50);
            entity.HasOne(x => x.Cliente)
                  .WithMany(x => x.Pagos)
                  .HasForeignKey(x => x.ClienteId);
            entity.HasOne(x => x.Membresia)
                  .WithMany(x => x.Pagos)
                  .HasForeignKey(x => x.MembresiaId);
            entity.HasQueryFilter(p => !p.IsDeleted);
        });

        // Configuración Asistencia
        modelBuilder.Entity<Asistencia>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasOne(x => x.Cliente)
                  .WithMany(x => x.Asistencias)
                  .HasForeignKey(x => x.ClienteId);
            entity.HasQueryFilter(p => !p.IsDeleted);
        });
    }
}
