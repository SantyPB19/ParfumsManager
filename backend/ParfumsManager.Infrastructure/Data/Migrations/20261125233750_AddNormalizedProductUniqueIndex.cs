using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParfumsManager.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddNormalizedProductUniqueIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "marca_normalizada",
                table: "productos",
                type: "text",
                nullable: true,
                computedColumnSql: "lower(trim(marca))",
                stored: true);

            migrationBuilder.AddColumn<string>(
                name: "nombre_normalizado",
                table: "productos",
                type: "text",
                nullable: true,
                computedColumnSql: "lower(trim(nombre))",
                stored: true);

            migrationBuilder.CreateIndex(
                name: "ux_productos_perfumeria_marca_nombre_normalizado",
                table: "productos",
                columns: new[] { "perfumeria_id", "marca_normalizada", "nombre_normalizado" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ux_productos_perfumeria_marca_nombre_normalizado",
                table: "productos");

            migrationBuilder.DropColumn(
                name: "marca_normalizada",
                table: "productos");

            migrationBuilder.DropColumn(
                name: "nombre_normalizado",
                table: "productos");
        }
    }
}
