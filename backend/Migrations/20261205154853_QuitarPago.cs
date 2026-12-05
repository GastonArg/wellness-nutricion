using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WellnessNutricion.Api.Migrations
{
    /// <inheritdoc />
    public partial class QuitarPago : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Pago");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Pago",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ClienteId = table.Column<Guid>(type: "uuid", nullable: false),
                    PlanId = table.Column<int>(type: "integer", nullable: false),
                    RegistradoPor = table.Column<int>(type: "integer", nullable: true),
                    TestEfcaId = table.Column<Guid>(type: "uuid", nullable: true),
                    ComprobanteUrl = table.Column<string>(type: "text", nullable: true),
                    ConfirmadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Estado = table.Column<string>(type: "text", nullable: false),
                    MetodoRegistro = table.Column<string>(type: "text", nullable: false),
                    Moneda = table.Column<string>(type: "text", nullable: false),
                    Monto = table.Column<decimal>(type: "numeric", nullable: false),
                    Notas = table.Column<string>(type: "text", nullable: true)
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
        }
    }
}
