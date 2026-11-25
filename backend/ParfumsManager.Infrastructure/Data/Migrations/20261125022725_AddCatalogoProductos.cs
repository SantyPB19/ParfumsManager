using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParfumsManager.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCatalogoProductos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "productos",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    perfumeria_id = table.Column<Guid>(type: "uuid", nullable: false),
                    marca = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    nombre = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    tipo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    concentracion = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    descripcion = table.Column<string>(type: "character varying(1500)", maxLength: 1500, nullable: true),
                    familia_olfativa = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    fecha_creacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    fecha_actualizacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_productos", x => x.id);
                    table.ForeignKey(
                        name: "FK_productos_perfumerias_perfumeria_id",
                        column: x => x.perfumeria_id,
                        principalTable: "perfumerias",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "productos_notas_olfativas",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    producto_id = table.Column<Guid>(type: "uuid", nullable: false),
                    nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    etapa = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_productos_notas_olfativas", x => x.id);
                    table.ForeignKey(
                        name: "FK_productos_notas_olfativas_productos_producto_id",
                        column: x => x.producto_id,
                        principalTable: "productos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "productos_presentaciones",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    producto_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tipo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    volumen_ml = table.Column<decimal>(type: "numeric(8,2)", precision: 8, scale: 2, nullable: false),
                    precio_venta = table.Column<decimal>(type: "numeric(14,2)", precision: 14, scale: 2, nullable: false),
                    activa = table.Column<bool>(type: "boolean", nullable: false),
                    fecha_creacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    fecha_actualizacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_productos_presentaciones", x => x.id);
                    table.CheckConstraint("ck_productos_presentaciones_precio_no_negativo", "\"precio_venta\" >= 0");
                    table.CheckConstraint("ck_productos_presentaciones_volumen_positivo", "\"volumen_ml\" > 0");
                    table.ForeignKey(
                        name: "FK_productos_presentaciones_productos_producto_id",
                        column: x => x.producto_id,
                        principalTable: "productos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_productos_perfumeria_nombre",
                table: "productos",
                columns: new[] { "perfumeria_id", "nombre" });

            migrationBuilder.CreateIndex(
                name: "ix_productos_perfumeria_tipo_activo",
                table: "productos",
                columns: new[] { "perfumeria_id", "tipo", "activo" });

            migrationBuilder.CreateIndex(
                name: "ux_productos_notas_producto_etapa_nombre",
                table: "productos_notas_olfativas",
                columns: new[] { "producto_id", "etapa", "nombre" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_productos_presentaciones_producto",
                table: "productos_presentaciones",
                column: "producto_id");

            migrationBuilder.CreateIndex(
                name: "ux_productos_presentaciones_producto_tipo_volumen",
                table: "productos_presentaciones",
                columns: new[] { "producto_id", "tipo", "volumen_ml" },
                unique: true,
                filter: "\"activa\" = TRUE");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "productos_notas_olfativas");

            migrationBuilder.DropTable(
                name: "productos_presentaciones");

            migrationBuilder.DropTable(
                name: "productos");
        }
    }
}
