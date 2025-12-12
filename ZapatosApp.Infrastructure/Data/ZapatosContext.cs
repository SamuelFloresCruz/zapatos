using Microsoft.EntityFrameworkCore;
using ZapatosApp.Domain.Entities;

namespace ZapatosApp.Infrastructure.Data;

public class ZapatosContext : DbContext
{
    public ZapatosContext(DbContextOptions<ZapatosContext> options)
        : base(options)
    {
    }

    public DbSet<Zapato> Zapatos { get; set; }
    public DbSet<Categoria> Categorias { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuración de Categoria
        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nombre)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.Descripcion)
                .HasMaxLength(500);
        });

        // Configuración de Zapato
        modelBuilder.Entity<Zapato>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nombre)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.Marca)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.Precio)
                .HasPrecision(18, 2);
            entity.Property(e => e.Talla)
                .IsRequired()
                .HasMaxLength(10);
            entity.Property(e => e.Color)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.Descripcion)
                .HasMaxLength(500);

            // Relación con Categoria
            entity.HasOne(e => e.Categoria)
                .WithMany(c => c.Zapatos)
                .HasForeignKey(e => e.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}