using Microsoft.EntityFrameworkCore;
using HwSe.DocumentImporter.Domain.Entities;

namespace HwSe.DocumentImporter.Infrastructure.Persistence;

public class DocumentImporterDbContext : DbContext
{
    public DocumentImporterDbContext(DbContextOptions<DocumentImporterDbContext> options)
        : base(options)
    {
    }

    public DbSet<Documento> Documentos => Set<Documento>();
    public DbSet<ExpedienteDocto> ExpedienteDoctos => Set<ExpedienteDocto>();
    public DbSet<ExpedienteDoctoHistorial> ExpedienteDoctoHistoriales => Set<ExpedienteDoctoHistorial>();
    public DbSet<ExpedienteEmpleado> ExpedienteEmpleados => Set<ExpedienteEmpleado>();
    public DbSet<ExpedienteEmpleadoHistorial> ExpedienteEmpleadoHistoriales => Set<ExpedienteEmpleadoHistorial>();
    public DbSet<ExpedienteSubcarpeta> ExpedienteSubcarpetas => Set<ExpedienteSubcarpeta>();
    public DbSet<TipoDocto> TipoDoctos => Set<TipoDocto>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Documento>(entity =>
        {
            entity.HasKey(e => e.DocumentoId);
            entity.Property(e => e.Url).IsRequired();
            entity.Property(e => e.NombreArchivo).IsRequired();
            entity.Property(e => e.NombreArchivoOriginal).IsRequired();
            entity.Property(e => e.Curp).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Numemp).IsRequired().HasMaxLength(50);
            entity.HasIndex(e => new { e.Curp, e.NombreArchivoOriginal });
        });

        modelBuilder.Entity<ExpedienteEmpleado>(entity =>
        {
            entity.HasKey(e => e.ExpedienteEmpleadoId);
            entity.Property(e => e.Curp).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Numemp).IsRequired().HasMaxLength(50);
            entity.HasIndex(e => e.Curp).IsUnique();
        });

        modelBuilder.Entity<ExpedienteDocto>(entity =>
        {
            entity.HasKey(e => new { e.ExpedienteEmpleadoId, e.DocumentoId });

            entity.HasOne(d => d.ExpedienteEmpleado)
                .WithMany(p => p.ExpedienteDoctos)
                .HasForeignKey(d => d.ExpedienteEmpleadoId);

            entity.HasOne(d => d.Documento)
                .WithMany()
                .HasForeignKey(d => d.DocumentoId);

            entity.HasOne(d => d.ExpedienteSubcarpeta)
                .WithMany()
                .HasForeignKey(d => d.ExpedienteSubcarpetaId);
        });

        modelBuilder.Entity<ExpedienteDoctoHistorial>(entity =>
        {
            entity.HasKey(e => e.ExpedienteDoctoHistorialId);
        });

        modelBuilder.Entity<ExpedienteEmpleadoHistorial>(entity =>
        {
            entity.HasKey(e => e.ExpedienteEmpleadoHistorialId);
        });

        modelBuilder.Entity<ExpedienteSubcarpeta>(entity =>
        {
            entity.HasKey(e => e.ExpedienteSubcarpetaId);
            entity.Property(e => e.Nombre).IsRequired().HasMaxLength(250);
        });

        modelBuilder.Entity<TipoDocto>(entity =>
        {
            entity.HasKey(e => e.TipoDoctoId);
            entity.Property(e => e.Nombre).IsRequired().HasMaxLength(250);
        });
    }
}
