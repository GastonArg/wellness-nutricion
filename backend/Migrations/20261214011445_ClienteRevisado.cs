using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WellnessNutricion.Api.Migrations
{
    /// <inheritdoc />
    public partial class ClienteRevisado : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "RevisadoEn",
                table: "Cliente",
                type: "timestamp with time zone",
                nullable: true);

            // Quedan como nuevos los que llegaron por la web y nadie del equipo tocó todavía.
            // El resto, incluidos los cargados a mano, ya se conocen.
            migrationBuilder.Sql("""
                UPDATE "Cliente" c
                SET "RevisadoEn" = COALESCE(c."ActualizadoEn", c."CreadoEn")
                WHERE EXISTS (
                        SELECT 1 FROM "RegistroActividad" r
                        WHERE r."ClienteId" = c."Id" AND r."AdministradorId" IS NOT NULL)
                    OR (c."Origen" = 'manual' AND NOT EXISTS (
                        SELECT 1 FROM "RegistroActividad" r
                        WHERE r."ClienteId" = c."Id"
                            AND r."Descripcion" LIKE 'Persona agregada desde la web%'));
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RevisadoEn",
                table: "Cliente");
        }
    }
}
