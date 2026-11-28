using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParfumsManager.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AgregarModuloPedidos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "pedidos",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    perfumeria_id = table.Column<Guid>(type: "uuid", nullable: false),
                    numero_pedido = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    usuario_creador_id = table.Column<Guid>(type: "uuid", nullable: false),
                    cliente_usuario_id = table.Column<Guid>(type: "uuid", nullable: true),
                    cliente_nombre = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    cliente_telefono = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    cliente_correo = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: true),
                    subtotal = table.Column<decimal>(type: "numeric(14,2)", precision: 14, scale: 2, nullable: false),
                    descuento_total = table.Column<decimal>(type: "numeric(14,2)", precision: 14, scale: 2, nullable: false),
                    costo_domicilio = table.Column<decimal>(type: "numeric(14,2)", precision: 14, scale: 2, nullable: false),
                    total = table.Column<decimal>(type: "numeric(14,2)", precision: 14, scale: 2, nullable: false),
                    estado = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    metodo_pago = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    estado_pago = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    venta_id = table.Column<Guid>(type: "uuid", nullable: true),
                    fecha_creacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    fecha_actualizacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    fecha_confirmacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    fecha_recogida = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    fecha_entrega = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    fecha_cancelacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    motivo_cancelacion = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pedidos", x => x.id);
                    table.CheckConstraint("ck_pedidos_descuento_valido", "descuento_total >= 0 AND descuento_total <= subtotal");
                    table.CheckConstraint("ck_pedidos_domicilio_no_negativo", "costo_domicilio >= 0");
                    table.CheckConstraint("ck_pedidos_subtotal_no_negativo", "subtotal >= 0");
                    table.CheckConstraint("ck_pedidos_total_no_negativo", "total >= 0");
                    table.ForeignKey(
                        name: "FK_pedidos_perfumerias_perfumeria_id",
                        column: x => x.perfumeria_id,
                        principalTable: "perfumerias",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_pedidos_usuarios_cliente_usuario_id",
                        column: x => x.cliente_usuario_id,
                        principalTable: "usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_pedidos_usuarios_usuario_creador_id",
                        column: x => x.usuario_creador_id,
                        principalTable: "usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_pedidos_ventas_venta_id",
                        column: x => x.venta_id,
                        principalTable: "ventas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "pedidos_detalles",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    pedido_id = table.Column<Guid>(type: "uuid", nullable: false),
                    producto_id = table.Column<Guid>(type: "uuid", nullable: false),
                    presentacion_id = table.Column<Guid>(type: "uuid", nullable: false),
                    marca = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    nombre_producto = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    tipo_perfume = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    concentracion = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    tipo_presentacion = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    volumen_ml = table.Column<decimal>(type: "numeric(8,2)", precision: 8, scale: 2, nullable: false),
                    cantidad = table.Column<int>(type: "integer", nullable: false),
                    precio_unitario = table.Column<decimal>(type: "numeric(14,2)", precision: 14, scale: 2, nullable: false),
                    descuento_unitario = table.Column<decimal>(type: "numeric(14,2)", precision: 14, scale: 2, nullable: false),
                    subtotal = table.Column<decimal>(type: "numeric(14,2)", precision: 14, scale: 2, nullable: false),
                    total = table.Column<decimal>(type: "numeric(14,2)", precision: 14, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pedidos_detalles", x => x.id);
                    table.CheckConstraint("ck_pedidos_detalles_cantidad_positiva", "cantidad > 0");
                    table.CheckConstraint("ck_pedidos_detalles_descuento_valido", "descuento_unitario >= 0 AND descuento_unitario <= precio_unitario");
                    table.CheckConstraint("ck_pedidos_detalles_precio_no_negativo", "precio_unitario >= 0");
                    table.CheckConstraint("ck_pedidos_detalles_totales_no_negativos", "subtotal >= 0 AND total >= 0");
                    table.CheckConstraint("ck_pedidos_detalles_volumen_positivo", "volumen_ml > 0");
                    table.ForeignKey(
                        name: "FK_pedidos_detalles_pedidos_pedido_id",
                        column: x => x.pedido_id,
                        principalTable: "pedidos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_pedidos_detalles_productos_presentaciones_presentacion_id",
                        column: x => x.presentacion_id,
                        principalTable: "productos_presentaciones",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_pedidos_detalles_productos_producto_id",
                        column: x => x.producto_id,
                        principalTable: "productos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "pedidos_entregas",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    pedido_id = table.Column<Guid>(type: "uuid", nullable: false),
                    direccion = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    ciudad = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    barrio = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    indicaciones = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    domiciliario_id = table.Column<Guid>(type: "uuid", nullable: true),
                    estado = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    fecha_asignacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    fecha_recogida = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    fecha_entrega = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ultima_novedad = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    fecha_creacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    fecha_actualizacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pedidos_entregas", x => x.id);
                    table.ForeignKey(
                        name: "FK_pedidos_entregas_pedidos_pedido_id",
                        column: x => x.pedido_id,
                        principalTable: "pedidos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_pedidos_entregas_usuarios_domiciliario_id",
                        column: x => x.domiciliario_id,
                        principalTable: "usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_pedidos_cliente_usuario",
                table: "pedidos",
                column: "cliente_usuario_id");

            migrationBuilder.CreateIndex(
                name: "ix_pedidos_perfumeria_estado_fecha",
                table: "pedidos",
                columns: new[] { "perfumeria_id", "estado", "fecha_creacion" });

            migrationBuilder.CreateIndex(
                name: "ix_pedidos_perfumeria_fecha",
                table: "pedidos",
                columns: new[] { "perfumeria_id", "fecha_creacion" });

            migrationBuilder.CreateIndex(
                name: "IX_pedidos_usuario_creador_id",
                table: "pedidos",
                column: "usuario_creador_id");

            migrationBuilder.CreateIndex(
                name: "IX_pedidos_venta_id",
                table: "pedidos",
                column: "venta_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_pedidos_perfumeria_numero",
                table: "pedidos",
                columns: new[] { "perfumeria_id", "numero_pedido" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_pedidos_detalles_pedido",
                table: "pedidos_detalles",
                column: "pedido_id");

            migrationBuilder.CreateIndex(
                name: "ix_pedidos_detalles_presentacion",
                table: "pedidos_detalles",
                column: "presentacion_id");

            migrationBuilder.CreateIndex(
                name: "ix_pedidos_detalles_producto",
                table: "pedidos_detalles",
                column: "producto_id");

            migrationBuilder.CreateIndex(
                name: "ix_pedidos_entregas_domiciliario_estado",
                table: "pedidos_entregas",
                columns: new[] { "domiciliario_id", "estado" });

            migrationBuilder.CreateIndex(
                name: "ux_pedidos_entregas_pedido",
                table: "pedidos_entregas",
                column: "pedido_id",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "pedidos_detalles");

            migrationBuilder.DropTable(
                name: "pedidos_entregas");

            migrationBuilder.DropTable(
                name: "pedidos");
        }
    }
}
