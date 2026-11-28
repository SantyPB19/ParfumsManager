
using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParfumsManager.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AgregarModuloVentas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ventas",
                columns: table => new
                {
                    id = table.Column<Guid>(
                        type: "uuid",
                        nullable: false),

                    perfumeria_id = table.Column<Guid>(
                        type: "uuid",
                        nullable: false),

                    usuario_id = table.Column<Guid>(
                        type: "uuid",
                        nullable: false),

                    fecha_venta = table.Column<DateTimeOffset>(
                        type: "timestamp with time zone",
                        nullable: false),

                    subtotal = table.Column<decimal>(
                        type: "numeric(14,2)",
                        precision: 14,
                        scale: 2,
                        nullable: false),

                    descuento_total = table.Column<decimal>(
                        type: "numeric(14,2)",
                        precision: 14,
                        scale: 2,
                        nullable: false),

                    total = table.Column<decimal>(
                        type: "numeric(14,2)",
                        precision: 14,
                        scale: 2,
                        nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ventas", x => x.id);

                    table.CheckConstraint(
                        "ck_ventas_descuento_no_negativo",
                        "descuento_total >= 0");

                    table.CheckConstraint(
                        "ck_ventas_subtotal_no_negativo",
                        "subtotal >= 0");

                    table.CheckConstraint(
                        "ck_ventas_total_no_negativo",
                        "total >= 0");

                    table.ForeignKey(
                        name: "FK_ventas_perfumerias_perfumeria_id",
                        column: x => x.perfumeria_id,
                        principalTable: "perfumerias",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ventas_detalles",
                columns: table => new
                {
                    id = table.Column<Guid>(
                        type: "uuid",
                        nullable: false),

                    venta_id = table.Column<Guid>(
                        type: "uuid",
                        nullable: false),

                    producto_id = table.Column<Guid>(
                        type: "uuid",
                        nullable: false),

                    presentacion_id = table.Column<Guid>(
                        type: "uuid",
                        nullable: false),

                    marca = table.Column<string>(
                        type: "character varying(120)",
                        maxLength: 120,
                        nullable: false),

                    nombre_producto = table.Column<string>(
                        type: "character varying(180)",
                        maxLength: 180,
                        nullable: false),

                    tipo_perfume = table.Column<string>(
                        type: "character varying(30)",
                        maxLength: 30,
                        nullable: false),

                    concentracion = table.Column<string>(
                        type: "character varying(60)",
                        maxLength: 60,
                        nullable: false),

                    tipo_presentacion = table.Column<string>(
                        type: "character varying(30)",
                        maxLength: 30,
                        nullable: false),

                    volumen_ml = table.Column<decimal>(
                        type: "numeric(8,2)",
                        precision: 8,
                        scale: 2,
                        nullable: false),

                    cantidad = table.Column<int>(
                        type: "integer",
                        nullable: false),

                    precio_unitario = table.Column<decimal>(
                        type: "numeric(14,2)",
                        precision: 14,
                        scale: 2,
                        nullable: false),

                    descuento_unitario = table.Column<decimal>(
                        type: "numeric(14,2)",
                        precision: 14,
                        scale: 2,
                        nullable: false),

                    subtotal = table.Column<decimal>(
                        type: "numeric(14,2)",
                        precision: 14,
                        scale: 2,
                        nullable: false),

                    total = table.Column<decimal>(
                        type: "numeric(14,2)",
                        precision: 14,
                        scale: 2,
                        nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey(
                        "PK_ventas_detalles",
                        x => x.id);

                    table.CheckConstraint(
                        "ck_ventas_detalles_cantidad_positiva",
                        "cantidad > 0");

                    table.CheckConstraint(
                        "ck_ventas_detalles_descuento_valido",
                        "descuento_unitario >= 0 AND descuento_unitario <= precio_unitario");

                    table.CheckConstraint(
                        "ck_ventas_detalles_precio_no_negativo",
                        "precio_unitario >= 0");

                    table.CheckConstraint(
                        "ck_ventas_detalles_totales_no_negativos",
                        "subtotal >= 0 AND total >= 0");

                    table.CheckConstraint(
                        "ck_ventas_detalles_volumen_positivo",
                        "volumen_ml > 0");

                    table.ForeignKey(
                        name: "FK_ventas_detalles_productos_presentaciones_presentacion_id",
                        column: x => x.presentacion_id,
                        principalTable: "productos_presentaciones",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);

                    table.ForeignKey(
                        name: "FK_ventas_detalles_productos_producto_id",
                        column: x => x.producto_id,
                        principalTable: "productos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);

                    table.ForeignKey(
                        name: "FK_ventas_detalles_ventas_venta_id",
                        column: x => x.venta_id,
                        principalTable: "ventas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_ventas_perfumeria_fecha",
                table: "ventas",
                columns: new[] { "perfumeria_id", "fecha_venta" });

            migrationBuilder.CreateIndex(
                name: "ix_ventas_perfumeria_usuario_fecha",
                table: "ventas",
                columns: new[]
                {
                    "perfumeria_id",
                    "usuario_id",
                    "fecha_venta"
                });

            migrationBuilder.CreateIndex(
                name: "ix_ventas_detalles_presentacion",
                table: "ventas_detalles",
                column: "presentacion_id");

            migrationBuilder.CreateIndex(
                name: "ix_ventas_detalles_producto",
                table: "ventas_detalles",
                column: "producto_id");

            migrationBuilder.CreateIndex(
                name: "ix_ventas_detalles_venta",
                table: "ventas_detalles",
                column: "venta_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ventas_detalles");

            migrationBuilder.DropTable(
                name: "ventas");
        }
    }
}
