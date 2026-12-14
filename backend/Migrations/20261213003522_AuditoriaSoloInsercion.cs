using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WellnessNutricion.Api.Migrations
{
    // La auditoría solo admite inserciones (modelo V5.0, 2.10): la base rechaza editar o borrar,
    // aunque se intente por fuera del Portal.
    /// <inheritdoc />
    public partial class AuditoriaSoloInsercion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                CREATE FUNCTION "RechazarCambioAuditoria"() RETURNS trigger LANGUAGE plpgsql AS $$
                BEGIN
                    RAISE EXCEPTION 'RegistroActividad es de solo inserción: no se puede editar ni borrar.';
                END;
                $$;

                CREATE TRIGGER "TR_RegistroActividad_SoloInsercion"
                BEFORE UPDATE OR DELETE OR TRUNCATE ON "RegistroActividad"
                FOR EACH STATEMENT EXECUTE FUNCTION "RechazarCambioAuditoria"();
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DROP TRIGGER "TR_RegistroActividad_SoloInsercion" ON "RegistroActividad";
                DROP FUNCTION "RechazarCambioAuditoria"();
                """);
        }
    }
}
