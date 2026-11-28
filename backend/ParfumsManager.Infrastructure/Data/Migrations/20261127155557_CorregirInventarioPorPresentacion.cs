
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParfumsManager.Infrastructure.Data.Migrations
{
    public partial class CorregirInventarioPorPresentacion : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_inventarios_productos_productos_producto_id",
                table: "inventarios_productos");

            migrationBuilder.RenameColumn(
                name: "producto_id",
                table: "inventarios_productos",
                newName: "presentacion_id");

            migrationBuilder.RenameIndex(
                name: "ux_inventarios_productos_producto",
                table: "inventarios_productos",
                newName: "ux_inventarios_productos_presentacion");

            migrationBuilder.AddForeignKey(
                name: "fk_inventarios_productos_presentacion",
                table: "inventarios_productos",
                column: "presentacion_id",
                principalTable: "productos_presentaciones",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            // Crear inventario inicial para las presentaciones
            // de tipo FrascoCompleto que ya existen.
            // Los decants no manejan unidades en esta tabla.
            migrationBuilder.Sql(
                """
                INSERT INTO inventarios_productos
                (
                    id,
                    presentacion_id,
                    unidades_disponibles,
                    fecha_creacion,
                    fecha_actualizacion
                )
                SELECT
                    gen_random_uuid(),
                    presentacion.id,
                    0,
                    NOW(),
                    NOW()
                FROM productos_presentaciones AS presentacion
                WHERE presentacion.tipo = 'FrascoCompleto'
                  AND NOT EXISTS
                  (
                      SELECT 1
                      FROM inventarios_productos AS inventario
                      WHERE inventario.presentacion_id = presentacion.id
                  );
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_inventarios_productos_presentacion",
                table: "inventarios_productos");

            migrationBuilder.RenameColumn(
                name: "presentacion_id",
                table: "inventarios_productos",
                newName: "producto_id");

            migrationBuilder.RenameIndex(
                name: "ux_inventarios_productos_presentacion",
                table: "inventarios_productos",
                newName: "ux_inventarios_productos_producto");

            migrationBuilder.AddForeignKey(
                name: "FK_inventarios_productos_productos_producto_id",
                table: "inventarios_productos",
                column: "producto_id",
                principalTable: "productos",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
