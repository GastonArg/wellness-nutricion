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

    // Clientes y seguimiento
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<HistorialAccion> HistorialAcciones => Set<HistorialAccion>();
    public DbSet<RegistroActividad> RegistrosActividad => Set<RegistroActividad>();

    // Test EFCA
    public DbSet<TestEfca> TestsEfca => Set<TestEfca>();
    public DbSet<ResultadoFenotipo> ResultadosFenotipo => Set<ResultadoFenotipo>();
    public DbSet<Consentimiento> Consentimientos => Set<Consentimiento>();

    // Catálogos
    public DbSet<EstadoCliente> EstadosCliente => Set<EstadoCliente>();
    public DbSet<TransicionEstado> TransicionesEstado => Set<TransicionEstado>();
    public DbSet<Plan> Planes => Set<Plan>();
    public DbSet<DetallePlan> DetallesPlan => Set<DetallePlan>();
    public DbSet<PlanDetallePlan> PlanesDetallePlan => Set<PlanDetallePlan>();
    public DbSet<Fenotipo> Fenotipos => Set<Fenotipo>();
    public DbSet<Pregunta> Preguntas => Set<Pregunta>();
    public DbSet<Objetivo> Objetivos => Set<Objetivo>();
    public DbSet<Accion> Acciones => Set<Accion>();
    public DbSet<TextoConsentimiento> TextosConsentimiento => Set<TextoConsentimiento>();
    public DbSet<Administrador> Administradores => Set<Administrador>();

    // Fuera de alcance por ahora (ver Models/Pago.cs).
    public DbSet<Pago> Pagos => Set<Pago>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigurarCliente(modelBuilder);
        ConfigurarSeguimiento(modelBuilder);
        ConfigurarTestEfca(modelBuilder);
        ConfigurarCatalogos(modelBuilder);
        ConfigurarPago(modelBuilder);

        DatosIniciales.Cargar(modelBuilder);

        // Convención del modelo V5.0: tablas en español, singular, PascalCase
        // (el nombre de la tabla es el nombre de la clase).
        foreach (var entidad in modelBuilder.Model.GetEntityTypes())
        {
            entidad.SetTableName(entidad.ClrType.Name);
        }
    }

    private static void ConfigurarCliente(ModelBuilder modelBuilder)
    {
        var cliente = modelBuilder.Entity<Cliente>();

        cliente.Property(c => c.Id).ValueGeneratedNever();

        cliente.HasIndex(c => c.Email).IsUnique();
        cliente.HasIndex(c => c.TokenAcceso).IsUnique();

        cliente.Property(c => c.EstadoId).HasDefaultValue(EstadoCliente.InscriptoId);
        cliente.Property(c => c.Origen).HasDefaultValue(OrigenCliente.Manual);

        cliente.ToTable(t =>
        {
            t.HasCheckConstraint(
                "CK_Cliente_Origen",
                "\"Origen\" IN ('test_efca', 'manual')");

            // Si hay pago recibido, la fecha de pago es obligatoria.
            t.HasCheckConstraint(
                "CK_Cliente_FechaPago",
                "NOT \"PagoRecibido\" OR \"FechaPago\" IS NOT NULL");
        });

        cliente.HasOne(c => c.Estado)
            .WithMany()
            .HasForeignKey(c => c.EstadoId)
            .OnDelete(DeleteBehavior.Restrict);

        cliente.HasOne(c => c.Plan)
            .WithMany()
            .HasForeignKey(c => c.PlanId)
            .OnDelete(DeleteBehavior.Restrict);

        cliente.HasOne(c => c.Fenotipo)
            .WithMany()
            .HasForeignKey(c => c.FenotipoId)
            .OnDelete(DeleteBehavior.Restrict);

        cliente.HasOne(c => c.Objetivo)
            .WithMany()
            .HasForeignKey(c => c.ObjetivoId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigurarSeguimiento(ModelBuilder modelBuilder)
    {
        var historial = modelBuilder.Entity<HistorialAccion>();

        historial.Property(h => h.Id).ValueGeneratedNever();

        // Como máximo una acción pendiente (sin FechaRealizada) por cliente.
        historial.HasIndex(h => h.ClienteId)
            .IsUnique()
            .HasFilter("\"FechaRealizada\" IS NULL")
            .HasDatabaseName("IX_HistorialAccion_ClienteId_Pendiente");

        historial.ToTable(t => t.HasCheckConstraint(
            "CK_HistorialAccion_AlgunaFecha",
            "\"FechaProgramada\" IS NOT NULL OR \"FechaRealizada\" IS NOT NULL"));

        historial.HasOne(h => h.Cliente)
            .WithMany()
            .HasForeignKey(h => h.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        historial.HasOne(h => h.Accion)
            .WithMany()
            .HasForeignKey(h => h.AccionId)
            .OnDelete(DeleteBehavior.Restrict);

        historial.HasOne(h => h.Administrador)
            .WithMany()
            .HasForeignKey(h => h.AdministradorId)
            .OnDelete(DeleteBehavior.Restrict);

        var registro = modelBuilder.Entity<RegistroActividad>();

        registro.Property(r => r.Id).ValueGeneratedNever();

        registro.HasIndex(r => new { r.ClienteId, r.CreadoEn });

        registro.HasOne(r => r.Cliente)
            .WithMany()
            .HasForeignKey(r => r.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        registro.HasOne(r => r.Administrador)
            .WithMany()
            .HasForeignKey(r => r.AdministradorId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigurarTestEfca(ModelBuilder modelBuilder)
    {
        var test = modelBuilder.Entity<TestEfca>();

        test.Property(t => t.Id).ValueGeneratedNever();

        test.ToTable(t =>
        {
            t.HasCheckConstraint(
                "CK_TestEfca_Momento",
                "\"Momento\" IN ('inicial', 'final')");
            t.HasCheckConstraint(
                "CK_TestEfca_NivelPredominante",
                "\"NivelPredominante\" IN ('bajo', 'medio', 'alto')");
        });

        test.HasOne(t => t.Cliente)
            .WithMany()
            .HasForeignKey(t => t.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        test.HasOne(t => t.FenotipoPredominante)
            .WithMany()
            .HasForeignKey(t => t.FenotipoPredominanteId)
            .OnDelete(DeleteBehavior.Restrict);

        var resultado = modelBuilder.Entity<ResultadoFenotipo>();

        resultado.Property(r => r.Id).ValueGeneratedNever();

        // Un resultado por fenotipo en cada test.
        resultado.HasIndex(r => new { r.TestEfcaId, r.FenotipoId }).IsUnique();

        resultado.ToTable(t => t.HasCheckConstraint(
            "CK_ResultadoFenotipo_Nivel",
            "\"Nivel\" IN ('bajo', 'medio', 'alto')"));

        resultado.HasOne(r => r.TestEfca)
            .WithMany(t => t.Resultados)
            .HasForeignKey(r => r.TestEfcaId)
            .OnDelete(DeleteBehavior.Cascade);

        resultado.HasOne(r => r.Fenotipo)
            .WithMany()
            .HasForeignKey(r => r.FenotipoId)
            .OnDelete(DeleteBehavior.Restrict);

        var consentimiento = modelBuilder.Entity<Consentimiento>();

        consentimiento.Property(c => c.Id).ValueGeneratedNever();

        // 1 a 1 con TestEfca (EF crea el índice único sobre TestEfcaId).
        consentimiento.HasOne(c => c.TestEfca)
            .WithOne(t => t.Consentimiento)
            .HasForeignKey<Consentimiento>(c => c.TestEfcaId)
            .OnDelete(DeleteBehavior.Cascade);

        consentimiento.HasOne(c => c.TextoConsentimiento)
            .WithMany()
            .HasForeignKey(c => c.TextoConsentimientoId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigurarCatalogos(ModelBuilder modelBuilder)
    {
        // Los catálogos tienen ids fijos cargados en DatosIniciales.
        modelBuilder.Entity<EstadoCliente>().Property(e => e.Id).ValueGeneratedNever();
        modelBuilder.Entity<Fenotipo>().Property(f => f.Id).ValueGeneratedNever();
        modelBuilder.Entity<Pregunta>().Property(p => p.Id).ValueGeneratedNever();
        modelBuilder.Entity<Objetivo>().Property(o => o.Id).ValueGeneratedNever();
        modelBuilder.Entity<Accion>().Property(a => a.Id).ValueGeneratedNever();
        modelBuilder.Entity<Plan>().Property(p => p.Id).ValueGeneratedNever();
        modelBuilder.Entity<DetallePlan>().Property(d => d.Id).ValueGeneratedNever();
        modelBuilder.Entity<PlanDetallePlan>().Property(p => p.Id).ValueGeneratedNever();
        modelBuilder.Entity<TransicionEstado>().Property(t => t.Id).ValueGeneratedNever();
        modelBuilder.Entity<TextoConsentimiento>().Property(t => t.Id).ValueGeneratedNever();
        modelBuilder.Entity<Administrador>().Property(a => a.Id).ValueGeneratedNever();

        modelBuilder.Entity<Fenotipo>().HasIndex(f => f.Codigo).IsUnique();
        modelBuilder.Entity<Objetivo>().HasIndex(o => o.Codigo).IsUnique();
        modelBuilder.Entity<Accion>().HasIndex(a => a.Codigo).IsUnique();
        modelBuilder.Entity<Plan>().HasIndex(p => p.Codigo).IsUnique();
        modelBuilder.Entity<Administrador>().HasIndex(a => a.Email).IsUnique();
        modelBuilder.Entity<TextoConsentimiento>().HasIndex(t => t.Version).IsUnique();

        // Una sola versión del consentimiento activa a la vez.
        modelBuilder.Entity<TextoConsentimiento>()
            .HasIndex(t => t.EstaActivo)
            .IsUnique()
            .HasFilter("\"EstaActivo\"")
            .HasDatabaseName("IX_TextoConsentimiento_UnicoActivo");

        modelBuilder.Entity<Plan>()
            .Property(p => p.Precio)
            .HasPrecision(10, 2);

        modelBuilder.Entity<Pregunta>()
            .HasOne(p => p.Fenotipo)
            .WithMany()
            .HasForeignKey(p => p.FenotipoId)
            .OnDelete(DeleteBehavior.Restrict);

        var planDetalle = modelBuilder.Entity<PlanDetallePlan>();

        planDetalle.HasIndex(pd => new { pd.PlanId, pd.DetallePlanId }).IsUnique();

        planDetalle.HasOne(pd => pd.Plan)
            .WithMany(p => p.Detalles)
            .HasForeignKey(pd => pd.PlanId)
            .OnDelete(DeleteBehavior.Cascade);

        planDetalle.HasOne(pd => pd.DetallePlan)
            .WithMany()
            .HasForeignKey(pd => pd.DetallePlanId)
            .OnDelete(DeleteBehavior.Restrict);

        var transicion = modelBuilder.Entity<TransicionEstado>();

        transicion.HasIndex(t => new { t.EstadoOrigenId, t.EstadoDestinoId }).IsUnique();

        transicion.HasOne(t => t.EstadoOrigen)
            .WithMany()
            .HasForeignKey(t => t.EstadoOrigenId)
            .OnDelete(DeleteBehavior.Restrict);

        transicion.HasOne(t => t.EstadoDestino)
            .WithMany()
            .HasForeignKey(t => t.EstadoDestinoId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigurarPago(ModelBuilder modelBuilder)
    {
        var pago = modelBuilder.Entity<Pago>();

        pago.Property(p => p.Id).ValueGeneratedNever();

        pago.HasOne(p => p.Cliente)
            .WithMany()
            .HasForeignKey(p => p.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        pago.HasOne(p => p.Plan)
            .WithMany()
            .HasForeignKey(p => p.PlanId)
            .OnDelete(DeleteBehavior.Restrict);

        pago.HasOne(p => p.TestEfca)
            .WithMany()
            .HasForeignKey(p => p.TestEfcaId)
            .OnDelete(DeleteBehavior.Restrict);

        pago.HasOne(p => p.Administrador)
            .WithMany()
            .HasForeignKey(p => p.RegistradoPor)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
