using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParfumsManager.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AgregarInventarioInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "inventarios_productos",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    producto_id = table.Column<Guid>(type: "uuid", nullable: false),
                    unidades_disponibles = table.Column<int>(type: "integer", nullable: false),
                    fecha_creacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    fecha_actualizacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_inventarios_productos", x => x.id);
                    table.CheckConstraint("ck_inventarios_productos_unidades_no_negativas", "\"unidades_disponibles\" >= 0");
                    table.ForeignKey(
                        name: "FK_inventarios_productos_productos_producto_id",
                        column: x => x.producto_id,
                        principalTable: "productos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "movimientos_inventario",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    inventario_producto_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tipo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    cantidad = table.Column<int>(type: "integer", nullable: false),
                    unidades_anteriores = table.Column<int>(type: "integer", nullable: false),
                    unidades_resultantes = table.Column<int>(type: "integer", nullable: false),
                    motivo = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fecha = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_movimientos_inventario", x => x.id);
                    table.CheckConstraint("ck_movimientos_inventario_cantidad_positiva", "\"cantidad\" > 0");
                    table.CheckConstraint("ck_movimientos_inventario_existencias_no_negativas", "\"unidades_anteriores\" >= 0 AND \"unidades_resultantes\" >= 0");
                    table.ForeignKey(
                        name: "FK_movimientos_inventario_inventarios_productos_inventario_pro~",
                        column: x => x.inventario_producto_id,
                        principalTable: "inventarios_productos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ux_inventarios_productos_producto",
                table: "inventarios_productos",
                column: "producto_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_movimientos_inventario_inventario_fecha",
                table: "movimientos_inventario",
                columns: new[] { "inventario_producto_id", "fecha" });

            migrationBuilder.CreateIndex(
                name: "ix_movimientos_inventario_usuario",
                table: "movimientos_inventario",
                column: "usuario_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "movimientos_inventario");

            migrationBuilder.DropTable(
                name: "inventarios_productos");
        }
    }
}
