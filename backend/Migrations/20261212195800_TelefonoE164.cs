using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WellnessNutricion.Api.Migrations
{
    /// <inheritdoc />
    public partial class TelefonoE164 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Pasa a E.164 los teléfonos ya cargados: quita separadores y los prefijos 54, 9 y 0.
            // Si alguno no queda con 10 dígitos, la restricción de abajo frena la migración
            // para corregirlo a mano en lugar de guardar un dato dudoso.
            migrationBuilder.Sql("""
                UPDATE "Cliente"
                SET "Telefono" = '+549' || regexp_replace(
                    regexp_replace("Telefono", '[^0-9]', '', 'g'), '^(54)?9?0?', '');
                """);

            migrationBuilder.AlterColumn<string>(
                name: "Telefono",
                table: "Cliente",
                type: "character varying(16)",
                maxLength: 16,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Cliente_Telefono",
                table: "Cliente",
                sql: "\"Telefono\" ~ '^\\+549[0-9]{10}$'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Cliente_Telefono",
                table: "Cliente");

            migrationBuilder.AlterColumn<string>(
                name: "Telefono",
                table: "Cliente",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(16)",
                oldMaxLength: 16);
        }
    }
}
