
using Microsoft.EntityFrameworkCore;
using WellnessNutricion.Api.Models;

namespace WellnessNutricion.Api.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Cliente> Clientes { get; set; }

    public DbSet<TestEfca> TestsEfca { get; set; }

    public DbSet<CatalogoPregunta> CatalogoPreguntas { get; set; }

    public DbSet<CatalogoFenotipo> CatalogoFenotipos { get; set; }

    public DbSet<TestResultadosFenotipo> TestResultadosFenotipos { get; set; }

    public DbSet<Plan> Planes { get; set; }

    public DbSet<DetallePlan> DetallesPlan { get; set; }

    public DbSet<Administrador> Administradores { get; set; }
    
    public DbSet<Consentimiento> Consentimientos { get; set; }

    public DbSet<Pago> Pagos { get; set; }
    public DbSet<HistorialActividad> HistorialesActividad { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // IDs UUID generados desde C#.
        modelBuilder.Entity<Cliente>()
            .Property(c => c.Id).ValueGeneratedNever();

        modelBuilder.Entity<TestEfca>()
            .Property(s => s.Id).ValueGeneratedNever();

        modelBuilder.Entity<TestResultadosFenotipo>()
            .Property(r => r.Id).ValueGeneratedNever();

        // Cliente -> TestEfca
        modelBuilder.Entity<TestEfca>()
            .HasOne(s => s.Cliente)
            .WithMany()
            .HasForeignKey(s => s.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        // TestEfca -> TestResultadosFenotipo
        modelBuilder.Entity<TestResultadosFenotipo>()
            .HasOne(r => r.TestEfca)
            .WithMany()
            .HasForeignKey(r => r.TestEfcaId)
            .OnDelete(DeleteBehavior.Cascade);

        // CatalogoFenotipo usa el código como clave.
        modelBuilder.Entity<CatalogoFenotipo>()
            .HasKey(f => f.Codigo);

        // CatalogoFenotipo -> TestResultadosFenotipo
        modelBuilder.Entity<TestResultadosFenotipo>()
            .HasOne(r => r.Fenotipo)
            .WithMany()
            .HasForeignKey(r => r.FenotipoCodigo)
            .OnDelete(DeleteBehavior.Restrict);

        // Un resultado por fenotipo en cada test.
        modelBuilder.Entity<TestResultadosFenotipo>()
            .HasIndex(r => new { r.TestEfcaId, r.FenotipoCodigo })
            .IsUnique();

        // IDs UUID generados desde C#.
        modelBuilder.Entity<Plan>()
            .Property(p => p.Id)
            .ValueGeneratedNever();

        modelBuilder.Entity<DetallePlan>()
            .Property(d => d.Id)
            .ValueGeneratedNever();

        // Administrador
        modelBuilder.Entity<Administrador>()
            .Property(a => a.Id)
            .ValueGeneratedNever();

        modelBuilder.Entity<Administrador>()
            .HasIndex(a => a.Email)
            .IsUnique();

        // Consentimiento
        modelBuilder.Entity<Consentimiento>()
            .Property(c => c.Id)
            .ValueGeneratedNever();

        modelBuilder.Entity<Consentimiento>()
            .HasOne(c => c.TestEfca)
            .WithOne(s => s.Consentimiento)
            .HasForeignKey<Consentimiento>(c => c.TestEfcaId)
            .OnDelete(DeleteBehavior.Restrict);
        
        // Pago
        modelBuilder.Entity<Pago>()
            .Property(p => p.Id)
            .ValueGeneratedNever();

        modelBuilder.Entity<Pago>()
            .HasOne(p => p.Cliente)
            .WithMany()
            .HasForeignKey(p => p.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Pago>()
            .HasOne(p => p.Plan)
            .WithMany()
            .HasForeignKey(p => p.PlanId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Pago>()
            .HasOne(p => p.TestEfca)
            .WithMany()
            .HasForeignKey(p => p.TestEfcaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Pago>()
            .HasOne(p => p.Administrador)
            .WithMany()
            .HasForeignKey(p => p.RegistradoPor)
            .OnDelete(DeleteBehavior.Restrict);


        // HistorialActividad
        modelBuilder.Entity<HistorialActividad>()
            .Property(h => h.Id)
            .ValueGeneratedNever();

        modelBuilder.Entity<HistorialActividad>()
            .HasOne(h => h.Cliente)
            .WithMany()
            .HasForeignKey(h => h.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<HistorialActividad>()
            .HasOne(h => h.Administrador)
            .WithMany()
            .HasForeignKey(h => h.AdministradorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
