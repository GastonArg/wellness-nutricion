using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WellnessNutricion.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Accion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false),
                    Codigo = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Descripcion = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    Orden = table.Column<int>(type: "integer", nullable: true),
                    EstaActivo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Accion", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Administrador",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false),
                    Nombre = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    NombreCompleto = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    Titulo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Matricula = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    Email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    EstaActivo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Administrador", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DetallePlan",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false),
                    Nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "text", nullable: true),
                    EstaActivo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetallePlan", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EstadoCliente",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false),
                    Descripcion = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    Orden = table.Column<int>(type: "integer", nullable: true),
                    EstaActivo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstadoCliente", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Fenotipo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false),
                    Codigo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Descripcion = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    NombreResultado = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    Icono = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    UmbralBajo = table.Column<int>(type: "integer", nullable: true),
                    UmbralMedio = table.Column<int>(type: "integer", nullable: true),
                    PuntajeMax = table.Column<int>(type: "integer", nullable: true),
                    TextoBajo = table.Column<string>(type: "text", nullable: true),
                    TextoMedio = table.Column<string>(type: "text", nullable: true),
                    TextoAlto = table.Column<string>(type: "text", nullable: true),
                    EstaActivo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fenotipo", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Objetivo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false),
                    Codigo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Descripcion = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Orden = table.Column<int>(type: "integer", nullable: true),
                    EstaActivo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Objetivo", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Plan",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false),
                    Nombre = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    Codigo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Subtitulo = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: true),
                    LeyendaPeriodo = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    DuracionSemanas = table.Column<int>(type: "integer", nullable: true),
                    EsDestacado = table.Column<bool>(type: "boolean", nullable: false),
                    Precio = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                    Moneda = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    Orden = table.Column<int>(type: "integer", nullable: true),
                    EstaActivo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Plan", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TextoConsentimiento",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false),
                    Version = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Titulo = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Contenido = table.Column<string>(type: "text", nullable: false),
                    VigenteDesde = table.Column<DateOnly>(type: "date", nullable: false),
                    EstaActivo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TextoConsentimiento", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TransicionEstado",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false),
                    EstadoOrigenId = table.Column<int>(type: "integer", nullable: false),
                    EstadoDestinoId = table.Column<int>(type: "integer", nullable: false),
                    Evento = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    RequiereConfirmacion = table.Column<bool>(type: "boolean", nullable: false),
                    EstaActivo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransicionEstado", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TransicionEstado_EstadoCliente_EstadoDestinoId",
                        column: x => x.EstadoDestinoId,
                        principalTable: "EstadoCliente",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TransicionEstado_EstadoCliente_EstadoOrigenId",
                        column: x => x.EstadoOrigenId,
                        principalTable: "EstadoCliente",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Pregunta",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false),
                    Texto = table.Column<string>(type: "text", nullable: false),
                    FenotipoId = table.Column<int>(type: "integer", nullable: false),
                    Invertida = table.Column<bool>(type: "boolean", nullable: false),
                    Orden = table.Column<int>(type: "integer", nullable: false),
                    EstaActivo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pregunta", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pregunta_Fenotipo_FenotipoId",
                        column: x => x.FenotipoId,
                        principalTable: "Fenotipo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Cliente",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Nombre = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Telefono = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    FechaNacimiento = table.Column<DateOnly>(type: "date", nullable: true),
                    ObjetivoId = table.Column<int>(type: "integer", nullable: true),
                    FenotipoId = table.Column<int>(type: "integer", nullable: true),
                    EstadoId = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    PlanId = table.Column<int>(type: "integer", nullable: true),
                    FechaInscripcion = table.Column<DateOnly>(type: "date", nullable: false),
                    PagoRecibido = table.Column<bool>(type: "boolean", nullable: false),
                    FechaPago = table.Column<DateOnly>(type: "date", nullable: true),
                    Observacion = table.Column<string>(type: "text", nullable: true),
                    Origen = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "manual"),
                    TokenAcceso = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    TokenVenceEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ActualizadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cliente", x => x.Id);
                    table.CheckConstraint("CK_Cliente_FechaPago", "NOT \"PagoRecibido\" OR \"FechaPago\" IS NOT NULL");
                    table.CheckConstraint("CK_Cliente_Origen", "\"Origen\" IN ('test_efca', 'manual')");
                    table.ForeignKey(
                        name: "FK_Cliente_EstadoCliente_EstadoId",
                        column: x => x.EstadoId,
                        principalTable: "EstadoCliente",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Cliente_Fenotipo_FenotipoId",
                        column: x => x.FenotipoId,
                        principalTable: "Fenotipo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Cliente_Objetivo_ObjetivoId",
                        column: x => x.ObjetivoId,
                        principalTable: "Objetivo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Cliente_Plan_PlanId",
                        column: x => x.PlanId,
                        principalTable: "Plan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PlanDetallePlan",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false),
                    PlanId = table.Column<int>(type: "integer", nullable: false),
                    DetallePlanId = table.Column<int>(type: "integer", nullable: false),
                    Orden = table.Column<int>(type: "integer", nullable: true),
                    EstaActivo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlanDetallePlan", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlanDetallePlan_DetallePlan_DetallePlanId",
                        column: x => x.DetallePlanId,
                        principalTable: "DetallePlan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PlanDetallePlan_Plan_PlanId",
                        column: x => x.PlanId,
                        principalTable: "Plan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HistorialAccion",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ClienteId = table.Column<Guid>(type: "uuid", nullable: false),
                    AccionId = table.Column<int>(type: "integer", nullable: false),
                    FechaProgramada = table.Column<DateOnly>(type: "date", nullable: true),
                    FechaRealizada = table.Column<DateOnly>(type: "date", nullable: true),
                    AdministradorId = table.Column<int>(type: "integer", nullable: true),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistorialAccion", x => x.Id);
                    table.CheckConstraint("CK_HistorialAccion_AlgunaFecha", "\"FechaProgramada\" IS NOT NULL OR \"FechaRealizada\" IS NOT NULL");
                    table.ForeignKey(
                        name: "FK_HistorialAccion_Accion_AccionId",
                        column: x => x.AccionId,
                        principalTable: "Accion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HistorialAccion_Administrador_AdministradorId",
                        column: x => x.AdministradorId,
                        principalTable: "Administrador",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HistorialAccion_Cliente_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Cliente",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RegistroActividad",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ClienteId = table.Column<Guid>(type: "uuid", nullable: false),
                    AdministradorId = table.Column<int>(type: "integer", nullable: true),
                    Descripcion = table.Column<string>(type: "text", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegistroActividad", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RegistroActividad_Administrador_AdministradorId",
                        column: x => x.AdministradorId,
                        principalTable: "Administrador",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegistroActividad_Cliente_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Cliente",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TestEfca",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ClienteId = table.Column<Guid>(type: "uuid", nullable: false),
                    Momento = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    FenotipoPredominanteId = table.Column<int>(type: "integer", nullable: false),
                    NivelPredominante = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    RealizadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestEfca", x => x.Id);
                    table.CheckConstraint("CK_TestEfca_Momento", "\"Momento\" IN ('inicial', 'final')");
                    table.CheckConstraint("CK_TestEfca_NivelPredominante", "\"NivelPredominante\" IN ('bajo', 'medio', 'alto')");
                    table.ForeignKey(
                        name: "FK_TestEfca_Cliente_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Cliente",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TestEfca_Fenotipo_FenotipoPredominanteId",
                        column: x => x.FenotipoPredominanteId,
                        principalTable: "Fenotipo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Consentimiento",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TestEfcaId = table.Column<Guid>(type: "uuid", nullable: false),
                    TextoConsentimientoId = table.Column<int>(type: "integer", nullable: false),
                    Aceptado = table.Column<bool>(type: "boolean", nullable: false),
                    AceptadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IpOrigen = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Consentimiento", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Consentimiento_TestEfca_TestEfcaId",
                        column: x => x.TestEfcaId,
                        principalTable: "TestEfca",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Consentimiento_TextoConsentimiento_TextoConsentimientoId",
                        column: x => x.TextoConsentimientoId,
                        principalTable: "TextoConsentimiento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Pago",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ClienteId = table.Column<Guid>(type: "uuid", nullable: false),
                    PlanId = table.Column<int>(type: "integer", nullable: false),
                    TestEfcaId = table.Column<Guid>(type: "uuid", nullable: true),
                    MetodoRegistro = table.Column<string>(type: "text", nullable: false),
                    Estado = table.Column<string>(type: "text", nullable: false),
                    Monto = table.Column<decimal>(type: "numeric", nullable: false),
                    Moneda = table.Column<string>(type: "text", nullable: false),
                    ComprobanteUrl = table.Column<string>(type: "text", nullable: true),
                    Notas = table.Column<string>(type: "text", nullable: true),
                    RegistradoPor = table.Column<int>(type: "integer", nullable: true),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ConfirmadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pago", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pago_Administrador_RegistradoPor",
                        column: x => x.RegistradoPor,
                        principalTable: "Administrador",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Pago_Cliente_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Cliente",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Pago_Plan_PlanId",
                        column: x => x.PlanId,
                        principalTable: "Plan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Pago_TestEfca_TestEfcaId",
                        column: x => x.TestEfcaId,
                        principalTable: "TestEfca",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ResultadoFenotipo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TestEfcaId = table.Column<Guid>(type: "uuid", nullable: false),
                    FenotipoId = table.Column<int>(type: "integer", nullable: false),
                    Puntaje = table.Column<int>(type: "integer", nullable: false),
                    Nivel = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    EsPredominante = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResultadoFenotipo", x => x.Id);
                    table.CheckConstraint("CK_ResultadoFenotipo_Nivel", "\"Nivel\" IN ('bajo', 'medio', 'alto')");
                    table.ForeignKey(
                        name: "FK_ResultadoFenotipo_Fenotipo_FenotipoId",
                        column: x => x.FenotipoId,
                        principalTable: "Fenotipo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ResultadoFenotipo_TestEfca_TestEfcaId",
                        column: x => x.TestEfcaId,
                        principalTable: "TestEfca",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Accion",
                columns: new[] { "Id", "Codigo", "Descripcion", "EstaActivo", "Orden" },
                values: new object[,]
                {
                    { 1, "mail_bienvenida", "Mail de Bienvenida", true, 1 },
                    { 2, "mail_programa", "Mail programa completo", true, 2 },
                    { 3, "mail_menu", "Mail con Menu", true, 3 },
                    { 4, "consulta_recibida", "Consulta Recibida", true, 4 },
                    { 5, "mail_respuesta", "Mail de Respuesta a Consulta", true, 5 },
                    { 6, "mail_semana1", "Mail Semana 1", true, 6 },
                    { 7, "mail_semana2", "Mail Semana 2", true, 7 },
                    { 8, "mail_semana3", "Mail Semana 3", true, 8 },
                    { 9, "mail_semana4", "Mail Semana 4", true, 9 },
                    { 10, "informe_personalizado", "Informe Personalizado", true, 10 },
                    { 11, "encuentro_agendado", "Encuentro Agendado", true, 11 },
                    { 12, "mail_certificado", "Mail Certificado Participación", true, 12 }
                });

            migrationBuilder.InsertData(
                table: "Administrador",
                columns: new[] { "Id", "Email", "EstaActivo", "Matricula", "Nombre", "NombreCompleto", "Titulo" },
                values: new object[,]
                {
                    { 1, "sofia@pendiente.local", true, "MP 1440/2", "Sofia", "Lic. Ana Sofía Alurralde", "Licenciada en Nutrición" },
                    { 2, "marilina@pendiente.local", true, "MP 1512/2", "Marilina", "Lic. Marilina Borras", "Licenciada en Nutrición" }
                });

            migrationBuilder.InsertData(
                table: "DetallePlan",
                columns: new[] { "Id", "Descripcion", "EstaActivo", "Nombre" },
                values: new object[,]
                {
                    { 1, null, true, "Test EFCA + identificación de fenotipo" },
                    { 2, null, true, "Programa de reeducación alimentaria (4 semanas) por mail" },
                    { 3, null, true, "Menús y plan de 15 días personalizado" },
                    { 4, null, true, "Lista de compras saludable" },
                    { 5, null, true, "Escalas y registros en PDF" },
                    { 6, null, true, "Técnicas de Mindful Eating" },
                    { 7, null, true, "Test inicial y final de hábitos" },
                    { 8, null, true, "Consultas por mail semana a semana durante las 4 semanas" },
                    { 9, null, true, "Adaptaciones del plan según tu fenotipo" },
                    { 10, null, true, "Informe y devolución de cierre personalizado" },
                    { 11, null, true, "Consultas por mail personalizadas durante las 4 semanas" },
                    { 12, null, true, "Plan alimentario adaptado a tu rutina" },
                    { 13, null, true, "Experiencia grupal virtual: 1 encuentro con los profesionales y la comunidad" },
                    { 14, null, true, "Certificado de participación" }
                });

            migrationBuilder.InsertData(
                table: "EstadoCliente",
                columns: new[] { "Id", "Descripcion", "EstaActivo", "Orden" },
                values: new object[,]
                {
                    { 1, "Inscripto", true, 1 },
                    { 2, "Activo", true, 2 },
                    { 3, "Pausado", true, 3 },
                    { 4, "Finalizado", true, 4 }
                });

            migrationBuilder.InsertData(
                table: "Fenotipo",
                columns: new[] { "Id", "Codigo", "Descripcion", "EstaActivo", "Icono", "NombreResultado", "PuntajeMax", "TextoAlto", "TextoBajo", "TextoMedio", "UmbralBajo", "UmbralMedio" },
                values: new object[,]
                {
                    { 1, "desorganizado", "Desorganización", true, "⏳", "Comedor Desorganizado", 15, "Salteas al menos 1 comida principal al día y pasás períodos de ayuno de más de 5 horas. Estructurar tus comidas es tu objetivo central.", "No tendés a saltear comidas habitualmente. Mantener este orden es una gran fortaleza.", "Salteas comidas en ocasiones de urgencia aunque no es de tu agrado. Hay oportunidad de mejorar la estructura.", 4, 7 },
                    { 2, "hedonico", "Hedónico / Sensorial", true, "👁️", "Comedor Hedónico", 20, "Pensás en tu próxima comida apenas terminás de comer y no podés evitar comer cuando sentís olores o ves comida que te gusta.", "Te regís principalmente por el hambre real para comer y pensás poco en la comida entre momentos de ingesta.", "Comés cuando sentís olores o ves comida sin sentir hambre. Los estímulos sensoriales tienen influencia sobre tus elecciones.", 11, 15 },
                    { 3, "compulsivo", "Compulsivo", true, "⚡", "Comedor Compulsivo", 10, "Comés excesivamente rápido en todas las comidas y en cantidades abusivas sin darte cuenta.", "Tendés a comer en tiempos prudentes que facilitan la digestión.", "Cuando tenés hambre, no lográs controlar del todo comer rápido y en mayor cantidad.", 3, 7 },
                    { 4, "emocional", "Emocional / Picoteador", true, "🎭", "Emocional / Picoteador", 20, "Comés para compensar angustia, aburrimiento, miedo o cansancio. Siempre encontrás una excusa para comer por emociones, incluyendo colaciones de noche.", "Tenés períodos en que reconocés necesitar colaciones por ansiedad, pero que desaparecen con el tiempo.", "Reconocés que en ocasiones comés por ansiedad y realizás pequeñas ingestas más frecuentes durante el día.", 8, 13 },
                    { 5, "hiperfagico", "Hiperfágico", true, "🍔", "Hiperfágico", 15, "Generalmente consumís doble ración y cantidades excesivas de alimentos en las comidas.", "Solés mantener las porciones de alimentos de preferencia en gran parte de tus comidas.", "En ocasiones especiales o festivas solés aumentar la porción y repetir.", 5, 9 }
                });

            migrationBuilder.InsertData(
                table: "Objetivo",
                columns: new[] { "Id", "Codigo", "Descripcion", "EstaActivo", "Orden" },
                values: new object[,]
                {
                    { 1, "mejorar_relacion", "Mejorar mi relación con la comida", true, 1 },
                    { 2, "reducir_ansiedad", "Reducir la ansiedad al comer", true, 2 },
                    { 3, "habitos_saludables", "Incorporar hábitos saludables", true, 3 },
                    { 4, "bajar_peso", "Acompañar un proceso de bajada de peso", true, 4 },
                    { 5, "otro", "Otro", true, 5 }
                });

            migrationBuilder.InsertData(
                table: "Plan",
                columns: new[] { "Id", "Codigo", "DuracionSemanas", "EsDestacado", "EstaActivo", "LeyendaPeriodo", "Moneda", "Nombre", "Orden", "Precio", "Subtitulo" },
                values: new object[,]
                {
                    { 1, "esencial", 4, false, true, "pago único · acceso de por vida al material", "ARS", "Esencial", 1, null, "Solo Materiales" },
                    { 2, "completo", 4, true, true, "pago único · 4 semanas de acompañamiento", "ARS", "Completo", 2, null, "Con Acompañamiento" },
                    { 3, "premium", 4, false, true, "pago único · máximo acompañamiento y experiencia grupal virtual", "ARS", "Premium", 3, null, "Experiencia Grupal" }
                });

            migrationBuilder.InsertData(
                table: "TextoConsentimiento",
                columns: new[] { "Id", "Contenido", "EstaActivo", "Titulo", "Version", "VigenteDesde" },
                values: new object[] { 1, "1. Objetivo del programa\nEl presente programa tiene como finalidad brindar educación, acompañamiento y estrategias prácticas de alimentación consciente a población adulta sana, promoviendo hábitos alimentarios más equilibrados y una mejor relación con la comida. No reemplaza la atención médica ni nutricional personalizada en caso de enfermedad.\n\n2. Modalidad\nEl programa se desarrollará en formato virtual, autogestionado, mediante materiales digitales enviados por correo electrónico con frecuencia semanal para desarrollarse en un período de 4 semanas. Incluye herramientas de educación alimentaria, recomendaciones nutricionales, recetarios, lista de compras, ejercicios prácticos y técnicas de mindfulness. La participación es voluntaria, pudiendo el/la participante retirarse en cualquier momento sin consecuencias.\n\n3. Alcances y limitaciones\nDirigido exclusivamente a personas adultas sanas. No está destinado a personas con enfermedades diagnosticadas (ej. diabetes, enfermedad renal, cáncer, trastornos de la conducta alimentaria, etc.) sin supervisión médica y nutricional específica. El/la profesional a cargo no realiza diagnóstico médico ni indica tratamientos farmacológicos.\n\n4. Confidencialidad y protección de datos\nToda la información personal compartida será tratada con confidencialidad y respeto a la privacidad, conforme a la Ley de Protección de Datos Personales N° 25.326 (Argentina) o normativa equivalente en el país de residencia. Los datos recolectados se utilizarán únicamente para fines relacionados con el programa y no serán compartidos con terceros sin consentimiento expreso.\n\n5. Riesgos y beneficios\nBeneficios: aprendizaje de herramientas para mejorar la relación con la alimentación según tu fenotipo de comportamiento alimentario, mayor conciencia en la elección y registro de los alimentos, con la finalidad de lograr hábitos alimentarios saludables y sostenibles.\nRiesgos: malestar emocional leve al explorar experiencias personales con la comida o frustración ante cambios de hábitos.\n\nLic. Alurralde Ana Sofía · Licenciada en Nutrición · MP 1440/2\nLic. Marilina Borras · Licenciada en Nutrición · MP 1512/2\n\nHe leído y comprendido el consentimiento informado. Declaro ser mayor de 18 años, ser una persona adulta sana y acepto participar de forma voluntaria en el Programa Virtual de Alimentación Consciente. Autorizo el uso de mis datos de manera confidencial y exclusivamente para el desarrollo del programa.", true, "Consentimiento Informado · Programa Virtual de Alimentación Consciente", "1.0", new DateOnly(2026, 11, 23) });

            migrationBuilder.InsertData(
                table: "PlanDetallePlan",
                columns: new[] { "Id", "DetallePlanId", "EstaActivo", "Orden", "PlanId" },
                values: new object[,]
                {
                    { 1, 1, true, 1, 1 },
                    { 2, 2, true, 2, 1 },
                    { 3, 3, true, 3, 1 },
                    { 4, 4, true, 4, 1 },
                    { 5, 5, true, 5, 1 },
                    { 6, 6, true, 6, 1 },
                    { 7, 7, true, 7, 1 },
                    { 8, 1, true, 1, 2 },
                    { 9, 2, true, 2, 2 },
                    { 10, 3, true, 3, 2 },
                    { 11, 4, true, 4, 2 },
                    { 12, 5, true, 5, 2 },
                    { 13, 6, true, 6, 2 },
                    { 14, 7, true, 7, 2 },
                    { 15, 8, true, 8, 2 },
                    { 16, 9, true, 9, 2 },
                    { 17, 10, true, 10, 2 },
                    { 18, 1, true, 1, 3 },
                    { 19, 2, true, 2, 3 },
                    { 20, 3, true, 3, 3 },
                    { 21, 4, true, 4, 3 },
                    { 22, 5, true, 5, 3 },
                    { 23, 6, true, 6, 3 },
                    { 24, 7, true, 7, 3 },
                    { 25, 8, true, 8, 3 },
                    { 26, 9, true, 9, 3 },
                    { 27, 10, true, 10, 3 },
                    { 28, 11, true, 11, 3 },
                    { 29, 12, true, 12, 3 },
                    { 30, 13, true, 13, 3 },
                    { 31, 14, true, 14, 3 }
                });

            migrationBuilder.InsertData(
                table: "Pregunta",
                columns: new[] { "Id", "EstaActivo", "FenotipoId", "Invertida", "Orden", "Texto" },
                values: new object[,]
                {
                    { 1, true, 5, false, 1, "Como hasta sentirme muy lleno/a." },
                    { 2, true, 4, false, 2, "Calmo mis emociones con comida." },
                    { 3, true, 5, false, 3, "Pido más comida cuando termino mi plato." },
                    { 4, true, 4, false, 4, "Tengo la costumbre de picotear (realizar pequeñas ingestas entre las comidas principales sin medir la cantidad)." },
                    { 5, true, 2, false, 5, "Cuando empiezo a comer algo que me gusta mucho, me cuesta detenerme." },
                    { 6, true, 5, false, 6, "Suelo comer más de un plato en las comidas principales." },
                    { 7, true, 4, false, 7, "Picoteo entre comidas por ansiedad, aburrimiento, soledad, miedo, enojo, tristeza y/o cansancio." },
                    { 8, true, 2, false, 8, "Me siento tentado/a de comer cuando veo o huelo comida que me gusta, o cuando paso frente a un kiosco, panadería o fast food." },
                    { 9, true, 1, true, 9, "Desayuno todos los días." },
                    { 10, true, 4, false, 10, "Como en los momentos en que estoy aburrido/a, ansioso/a, nervioso/a, triste, cansado/a, enojado/a y/o solo/a." },
                    { 11, true, 1, false, 11, "Salteo alguna o al menos una de las comidas principales (desayuno, almuerzo, merienda o cena)." },
                    { 12, true, 2, false, 12, "Cuando estoy frente a comida que me gusta mucho, aunque no tenga hambre, termino comiéndola." },
                    { 13, true, 3, false, 13, "Como mucha comida en poco tiempo." },
                    { 14, true, 2, false, 14, "Cuando como algo que me gusta, finalizo toda la porción." },
                    { 15, true, 3, false, 15, "Cuando como algo que me gusta, lo como muy rápido." },
                    { 16, true, 1, false, 16, "Paso más de 5 horas en el día sin comer." }
                });

            migrationBuilder.InsertData(
                table: "TransicionEstado",
                columns: new[] { "Id", "EstaActivo", "EstadoDestinoId", "EstadoOrigenId", "Evento", "RequiereConfirmacion" },
                values: new object[,]
                {
                    { 1, true, 2, 1, "Pago confirmado", false },
                    { 2, true, 3, 2, "Solicita pausa", false },
                    { 3, true, 2, 3, "Retoma el programa", false },
                    { 4, true, 4, 2, "Completa las 4 semanas del programa", false },
                    { 5, true, 4, 3, "Decide no continuar / no retoma en el plazo acordado", false },
                    { 6, true, 4, 1, "Se da de baja sin haber pagado (excepción)", true }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Accion_Codigo",
                table: "Accion",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Administrador_Email",
                table: "Administrador",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cliente_Email",
                table: "Cliente",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cliente_EstadoId",
                table: "Cliente",
                column: "EstadoId");

            migrationBuilder.CreateIndex(
                name: "IX_Cliente_FenotipoId",
                table: "Cliente",
                column: "FenotipoId");

            migrationBuilder.CreateIndex(
                name: "IX_Cliente_ObjetivoId",
                table: "Cliente",
                column: "ObjetivoId");

            migrationBuilder.CreateIndex(
                name: "IX_Cliente_PlanId",
                table: "Cliente",
                column: "PlanId");

            migrationBuilder.CreateIndex(
                name: "IX_Cliente_TokenAcceso",
                table: "Cliente",
                column: "TokenAcceso",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Consentimiento_TestEfcaId",
                table: "Consentimiento",
                column: "TestEfcaId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Consentimiento_TextoConsentimientoId",
                table: "Consentimiento",
                column: "TextoConsentimientoId");

            migrationBuilder.CreateIndex(
                name: "IX_Fenotipo_Codigo",
                table: "Fenotipo",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HistorialAccion_AccionId",
                table: "HistorialAccion",
                column: "AccionId");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialAccion_AdministradorId",
                table: "HistorialAccion",
                column: "AdministradorId");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialAccion_ClienteId_Pendiente",
                table: "HistorialAccion",
                column: "ClienteId",
                unique: true,
                filter: "\"FechaRealizada\" IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Objetivo_Codigo",
                table: "Objetivo",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Pago_ClienteId",
                table: "Pago",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Pago_PlanId",
                table: "Pago",
                column: "PlanId");

            migrationBuilder.CreateIndex(
                name: "IX_Pago_RegistradoPor",
                table: "Pago",
                column: "RegistradoPor");

            migrationBuilder.CreateIndex(
                name: "IX_Pago_TestEfcaId",
                table: "Pago",
                column: "TestEfcaId");

            migrationBuilder.CreateIndex(
                name: "IX_Plan_Codigo",
                table: "Plan",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PlanDetallePlan_DetallePlanId",
                table: "PlanDetallePlan",
                column: "DetallePlanId");

            migrationBuilder.CreateIndex(
                name: "IX_PlanDetallePlan_PlanId_DetallePlanId",
                table: "PlanDetallePlan",
                columns: new[] { "PlanId", "DetallePlanId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Pregunta_FenotipoId",
                table: "Pregunta",
                column: "FenotipoId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistroActividad_AdministradorId",
                table: "RegistroActividad",
                column: "AdministradorId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistroActividad_ClienteId_CreadoEn",
                table: "RegistroActividad",
                columns: new[] { "ClienteId", "CreadoEn" });

            migrationBuilder.CreateIndex(
                name: "IX_ResultadoFenotipo_FenotipoId",
                table: "ResultadoFenotipo",
                column: "FenotipoId");

            migrationBuilder.CreateIndex(
                name: "IX_ResultadoFenotipo_TestEfcaId_FenotipoId",
                table: "ResultadoFenotipo",
                columns: new[] { "TestEfcaId", "FenotipoId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TestEfca_ClienteId",
                table: "TestEfca",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_TestEfca_FenotipoPredominanteId",
                table: "TestEfca",
                column: "FenotipoPredominanteId");

            migrationBuilder.CreateIndex(
                name: "IX_TextoConsentimiento_UnicoActivo",
                table: "TextoConsentimiento",
                column: "EstaActivo",
                unique: true,
                filter: "\"EstaActivo\"");

            migrationBuilder.CreateIndex(
                name: "IX_TextoConsentimiento_Version",
                table: "TextoConsentimiento",
                column: "Version",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TransicionEstado_EstadoDestinoId",
                table: "TransicionEstado",
                column: "EstadoDestinoId");

            migrationBuilder.CreateIndex(
                name: "IX_TransicionEstado_EstadoOrigenId_EstadoDestinoId",
                table: "TransicionEstado",
                columns: new[] { "EstadoOrigenId", "EstadoDestinoId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Consentimiento");

            migrationBuilder.DropTable(
                name: "HistorialAccion");

            migrationBuilder.DropTable(
                name: "Pago");

            migrationBuilder.DropTable(
                name: "PlanDetallePlan");

            migrationBuilder.DropTable(
                name: "Pregunta");

            migrationBuilder.DropTable(
                name: "RegistroActividad");

            migrationBuilder.DropTable(
                name: "ResultadoFenotipo");

            migrationBuilder.DropTable(
                name: "TransicionEstado");

            migrationBuilder.DropTable(
                name: "TextoConsentimiento");

            migrationBuilder.DropTable(
                name: "Accion");

            migrationBuilder.DropTable(
                name: "DetallePlan");

            migrationBuilder.DropTable(
                name: "Administrador");

            migrationBuilder.DropTable(
                name: "TestEfca");

            migrationBuilder.DropTable(
                name: "Cliente");

            migrationBuilder.DropTable(
                name: "EstadoCliente");

            migrationBuilder.DropTable(
                name: "Fenotipo");

            migrationBuilder.DropTable(
                name: "Objetivo");

            migrationBuilder.DropTable(
                name: "Plan");
        }
    }
}
