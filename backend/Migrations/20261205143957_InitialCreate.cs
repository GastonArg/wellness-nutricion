using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace WellnessNutricion.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Administradores",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Nombre = table.Column<string>(type: "text", nullable: false),
                    Email = table.Column<string>(type: "text", nullable: false),
                    Activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Administradores", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CatalogoFenotipos",
                columns: table => new
                {
                    Codigo = table.Column<string>(type: "text", nullable: false),
                    Nombre = table.Column<string>(type: "text", nullable: false),
                    UmbralBajo = table.Column<int>(type: "integer", nullable: false),
                    UmbralMedio = table.Column<int>(type: "integer", nullable: false),
                    PuntajeMax = table.Column<int>(type: "integer", nullable: false),
                    DescBajo = table.Column<string>(type: "text", nullable: true),
                    DescMedio = table.Column<string>(type: "text", nullable: true),
                    DescAlto = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CatalogoFenotipos", x => x.Codigo);
                });

            migrationBuilder.CreateTable(
                name: "CatalogoPreguntas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Texto = table.Column<string>(type: "text", nullable: false),
                    Fenotipo = table.Column<string>(type: "text", nullable: false),
                    Invertida = table.Column<bool>(type: "boolean", nullable: false),
                    Activa = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CatalogoPreguntas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Clientes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Nombre = table.Column<string>(type: "text", nullable: false),
                    Email = table.Column<string>(type: "text", nullable: false),
                    Telefono = table.Column<string>(type: "text", nullable: true),
                    FechaNacimiento = table.Column<DateOnly>(type: "date", nullable: true),
                    Objetivo = table.Column<string>(type: "text", nullable: false),
                    Estado = table.Column<string>(type: "text", nullable: false),
                    FenotipoCodigo = table.Column<string>(type: "text", nullable: true),
                    PlanId = table.Column<Guid>(type: "uuid", nullable: true),
                    FechaInscripcion = table.Column<DateOnly>(type: "date", nullable: false),
                    FechaContacto = table.Column<DateOnly>(type: "date", nullable: true),
                    Notas = table.Column<string>(type: "text", nullable: true),
                    FlagPagoRecibido = table.Column<bool>(type: "boolean", nullable: false),
                    FlagEmailEnviado = table.Column<bool>(type: "boolean", nullable: false),
                    FlagEfcaCompletado = table.Column<bool>(type: "boolean", nullable: false),
                    FlagConsentimiento = table.Column<bool>(type: "boolean", nullable: false),
                    FlagContactado = table.Column<bool>(type: "boolean", nullable: false),
                    FlagWhatsapp = table.Column<bool>(type: "boolean", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ActualizadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clientes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DetallesPlan",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Nombre = table.Column<string>(type: "text", nullable: false),
                    Posicion = table.Column<int>(type: "integer", nullable: false),
                    Activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetallesPlan", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Planes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Nombre = table.Column<string>(type: "text", nullable: false),
                    Tier = table.Column<string>(type: "text", nullable: false),
                    Precio = table.Column<decimal>(type: "numeric", nullable: false),
                    Moneda = table.Column<string>(type: "text", nullable: false),
                    Activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Planes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HistorialesActividad",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ClienteId = table.Column<Guid>(type: "uuid", nullable: false),
                    AdministradorId = table.Column<Guid>(type: "uuid", nullable: true),
                    Accion = table.Column<string>(type: "text", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistorialesActividad", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HistorialesActividad_Administradores_AdministradorId",
                        column: x => x.AdministradorId,
                        principalTable: "Administradores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HistorialesActividad_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TestsEfca",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ClienteId = table.Column<Guid>(type: "uuid", nullable: false),
                    Momento = table.Column<string>(type: "text", nullable: false),
                    FenotipoPredominante = table.Column<string>(type: "text", nullable: false),
                    NivelPredominante = table.Column<string>(type: "text", nullable: false),
                    RealizadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestsEfca", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TestsEfca_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Consentimientos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TestEfcaId = table.Column<Guid>(type: "uuid", nullable: false),
                    VersionTexto = table.Column<string>(type: "text", nullable: false),
                    Aceptado = table.Column<bool>(type: "boolean", nullable: false),
                    AceptadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IpOrigen = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Consentimientos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Consentimientos_TestsEfca_TestEfcaId",
                        column: x => x.TestEfcaId,
                        principalTable: "TestsEfca",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Pagos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ClienteId = table.Column<Guid>(type: "uuid", nullable: false),
                    PlanId = table.Column<Guid>(type: "uuid", nullable: false),
                    TestEfcaId = table.Column<Guid>(type: "uuid", nullable: true),
                    MetodoRegistro = table.Column<string>(type: "text", nullable: false),
                    Estado = table.Column<string>(type: "text", nullable: false),
                    Monto = table.Column<decimal>(type: "numeric", nullable: false),
                    Moneda = table.Column<string>(type: "text", nullable: false),
                    ComprobanteUrl = table.Column<string>(type: "text", nullable: true),
                    Notas = table.Column<string>(type: "text", nullable: true),
                    RegistradoPor = table.Column<Guid>(type: "uuid", nullable: true),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ConfirmadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pagos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pagos_Administradores_RegistradoPor",
                        column: x => x.RegistradoPor,
                        principalTable: "Administradores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Pagos_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Pagos_Planes_PlanId",
                        column: x => x.PlanId,
                        principalTable: "Planes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Pagos_TestsEfca_TestEfcaId",
                        column: x => x.TestEfcaId,
                        principalTable: "TestsEfca",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TestResultadosFenotipos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TestEfcaId = table.Column<Guid>(type: "uuid", nullable: false),
                    FenotipoCodigo = table.Column<string>(type: "text", nullable: false),
                    Puntaje = table.Column<int>(type: "integer", nullable: false),
                    Nivel = table.Column<string>(type: "text", nullable: false),
                    EsPredominante = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestResultadosFenotipos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TestResultadosFenotipos_CatalogoFenotipos_FenotipoCodigo",
                        column: x => x.FenotipoCodigo,
                        principalTable: "CatalogoFenotipos",
                        principalColumn: "Codigo",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TestResultadosFenotipos_TestsEfca_TestEfcaId",
                        column: x => x.TestEfcaId,
                        principalTable: "TestsEfca",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Administradores_Email",
                table: "Administradores",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Consentimientos_TestEfcaId",
                table: "Consentimientos",
                column: "TestEfcaId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HistorialesActividad_AdministradorId",
                table: "HistorialesActividad",
                column: "AdministradorId");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialesActividad_ClienteId",
                table: "HistorialesActividad",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Pagos_ClienteId",
                table: "Pagos",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Pagos_PlanId",
                table: "Pagos",
                column: "PlanId");

            migrationBuilder.CreateIndex(
                name: "IX_Pagos_RegistradoPor",
                table: "Pagos",
                column: "RegistradoPor");

            migrationBuilder.CreateIndex(
                name: "IX_Pagos_TestEfcaId",
                table: "Pagos",
                column: "TestEfcaId");

            migrationBuilder.CreateIndex(
                name: "IX_TestResultadosFenotipos_FenotipoCodigo",
                table: "TestResultadosFenotipos",
                column: "FenotipoCodigo");

            migrationBuilder.CreateIndex(
                name: "IX_TestResultadosFenotipos_TestEfcaId_FenotipoCodigo",
                table: "TestResultadosFenotipos",
                columns: new[] { "TestEfcaId", "FenotipoCodigo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TestsEfca_ClienteId",
                table: "TestsEfca",
                column: "ClienteId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CatalogoPreguntas");

            migrationBuilder.DropTable(
                name: "Consentimientos");

            migrationBuilder.DropTable(
                name: "DetallesPlan");

            migrationBuilder.DropTable(
                name: "HistorialesActividad");

            migrationBuilder.DropTable(
                name: "Pagos");

            migrationBuilder.DropTable(
                name: "TestResultadosFenotipos");

            migrationBuilder.DropTable(
                name: "Administradores");

            migrationBuilder.DropTable(
                name: "Planes");

            migrationBuilder.DropTable(
                name: "CatalogoFenotipos");

            migrationBuilder.DropTable(
                name: "TestsEfca");

            migrationBuilder.DropTable(
                name: "Clientes");
        }
    }
}
