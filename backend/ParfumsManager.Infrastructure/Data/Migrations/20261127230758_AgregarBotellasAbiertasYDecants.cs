using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParfumsManager.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AgregarBotellasAbiertasYDecants : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ux_productos_presentaciones_producto_tipo_volumen",
                table: "productos_presentaciones");

            migrationBuilder.DropCheckConstraint(
                name: "ck_productos_presentaciones_precio_no_negativo",
                table: "productos_presentaciones");

            migrationBuilder.DropCheckConstraint(
                name: "ck_productos_presentaciones_volumen_positivo",
                table: "productos_presentaciones");

            migrationBuilder.RenameIndex(
                name: "ix_productos_presentaciones_producto",
                table: "productos_presentaciones",
                newName: "IX_productos_presentaciones_producto_id");

            migrationBuilder.CreateTable(
                name: "botellas_abiertas",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    perfumeria_id = table.Column<Guid>(type: "uuid", nullable: false),
                    producto_id = table.Column<Guid>(type: "uuid", nullable: false),
                    presentacion_origen_id = table.Column<Guid>(type: "uuid", nullable: false),
                    volumen_inicial_ml = table.Column<decimal>(type: "numeric(8,2)", precision: 8, scale: 2, nullable: false),
                    volumen_disponible_ml = table.Column<decimal>(type: "numeric(8,2)", precision: 8, scale: 2, nullable: false),
                    usuario_apertura_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fecha_apertura = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    fecha_agotamiento = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    estado = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    motivo_cierre = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    fecha_cierre = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_botellas_abiertas", x => x.id);
                    table.CheckConstraint("ck_botellas_abiertas_volumen_disponible", "volumen_disponible_ml >= 0 AND volumen_disponible_ml <= volumen_inicial_ml");
                    table.CheckConstraint("ck_botellas_abiertas_volumen_inicial", "volumen_inicial_ml > 0");
                    table.ForeignKey(
                        name: "FK_botellas_abiertas_productos_presentaciones_presentacion_ori~",
                        column: x => x.presentacion_origen_id,
                        principalTable: "productos_presentaciones",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "inventarios_decants",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    presentacion_id = table.Column<Guid>(type: "uuid", nullable: false),
                    unidades_disponibles = table.Column<int>(type: "integer", nullable: false),
                    fecha_creacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    fecha_actualizacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_inventarios_decants", x => x.id);
                    table.CheckConstraint("ck_inventarios_decants_unidades", "unidades_disponibles >= 0");
                    table.ForeignKey(
                        name: "FK_inventarios_decants_productos_presentaciones_presentacion_id",
                        column: x => x.presentacion_id,
                        principalTable: "productos_presentaciones",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.Sql("""
                INSERT INTO inventarios_decants
                    (id, presentacion_id, unidades_disponibles, fecha_creacion, fecha_actualizacion)
                SELECT
                    gen_random_uuid(),
                    pp.id,
                    0,
                    CURRENT_TIMESTAMP,
                    NULL
                FROM productos_presentaciones pp
                WHERE pp.tipo = 'Decant'
                  AND pp.activa = TRUE;
                """);
            migrationBuilder.CreateTable(
                name: "ajustes_botellas_abiertas",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    botella_abierta_id = table.Column<Guid>(type: "uuid", nullable: false),
                    volumen_anterior_ml = table.Column<decimal>(type: "numeric(8,2)", precision: 8, scale: 2, nullable: false),
                    volumen_resultante_ml = table.Column<decimal>(type: "numeric(8,2)", precision: 8, scale: 2, nullable: false),
                    diferencia_ml = table.Column<decimal>(type: "numeric(8,2)", precision: 8, scale: 2, nullable: false),
                    motivo = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fecha = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ajustes_botellas_abiertas", x => x.id);
                    table.CheckConstraint("ck_ajustes_botellas_abiertas_volumenes", "volumen_anterior_ml >= 0 AND volumen_resultante_ml >= 0");
                    table.ForeignKey(
                        name: "FK_ajustes_botellas_abiertas_botellas_abiertas_botella_abierta~",
                        column: x => x.botella_abierta_id,
                        principalTable: "botellas_abiertas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "preparaciones_decants",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    botella_abierta_id = table.Column<Guid>(type: "uuid", nullable: false),
                    inventario_decant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    unidades_preparadas = table.Column<int>(type: "integer", nullable: false),
                    volumen_por_unidad_ml = table.Column<decimal>(type: "numeric(8,2)", precision: 8, scale: 2, nullable: false),
                    volumen_total_consumido_ml = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fecha = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_preparaciones_decants", x => x.id);
                    table.CheckConstraint("ck_preparaciones_decants_unidades", "unidades_preparadas > 0");
                    table.CheckConstraint("ck_preparaciones_decants_volumen", "volumen_por_unidad_ml > 0 AND volumen_total_consumido_ml > 0");
                    table.ForeignKey(
                        name: "FK_preparaciones_decants_botellas_abiertas_botella_abierta_id",
                        column: x => x.botella_abierta_id,
                        principalTable: "botellas_abiertas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_preparaciones_decants_inventarios_decants_inventario_decant~",
                        column: x => x.inventario_decant_id,
                        principalTable: "inventarios_decants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "movimientos_inventario_decants",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    inventario_decant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tipo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    cantidad = table.Column<int>(type: "integer", nullable: false),
                    unidades_anteriores = table.Column<int>(type: "integer", nullable: false),
                    unidades_resultantes = table.Column<int>(type: "integer", nullable: false),
                    motivo = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    preparacion_id = table.Column<Guid>(type: "uuid", nullable: true),
                    fecha = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_movimientos_inventario_decants", x => x.id);
                    table.CheckConstraint("ck_movimientos_inventario_decants_cantidad", "cantidad > 0");
                    table.CheckConstraint("ck_movimientos_inventario_decants_existencias", "unidades_anteriores >= 0 AND unidades_resultantes >= 0");
                    table.ForeignKey(
                        name: "FK_movimientos_inventario_decants_inventarios_decants_inventar~",
                        column: x => x.inventario_decant_id,
                        principalTable: "inventarios_decants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_movimientos_inventario_decants_preparaciones_decants_prepar~",
                        column: x => x.preparacion_id,
                        principalTable: "preparaciones_decants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_productos_presentaciones_producto_id_tipo_volumen_ml",
                table: "productos_presentaciones",
                columns: new[] { "producto_id", "tipo", "volumen_ml" },
                unique: true,
                filter: "activa = TRUE");

            migrationBuilder.AddCheckConstraint(
                name: "ck_productos_presentaciones_precio",
                table: "productos_presentaciones",
                sql: "precio_venta >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "ck_productos_presentaciones_volumen",
                table: "productos_presentaciones",
                sql: "volumen_ml > 0");

            migrationBuilder.CreateIndex(
                name: "IX_ajustes_botellas_abiertas_botella_abierta_id_fecha",
                table: "ajustes_botellas_abiertas",
                columns: new[] { "botella_abierta_id", "fecha" });

            migrationBuilder.CreateIndex(
                name: "IX_ajustes_botellas_abiertas_usuario_id",
                table: "ajustes_botellas_abiertas",
                column: "usuario_id");

            migrationBuilder.CreateIndex(
                name: "IX_botellas_abiertas_perfumeria_id_estado_volumen_disponible_ml",
                table: "botellas_abiertas",
                columns: new[] { "perfumeria_id", "estado", "volumen_disponible_ml" });

            migrationBuilder.CreateIndex(
                name: "IX_botellas_abiertas_perfumeria_id_producto_id_estado",
                table: "botellas_abiertas",
                columns: new[] { "perfumeria_id", "producto_id", "estado" });

            migrationBuilder.CreateIndex(
                name: "IX_botellas_abiertas_presentacion_origen_id",
                table: "botellas_abiertas",
                column: "presentacion_origen_id");

            migrationBuilder.CreateIndex(
                name: "IX_inventarios_decants_presentacion_id",
                table: "inventarios_decants",
                column: "presentacion_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_movimientos_inventario_decants_inventario_decant_id_fecha",
                table: "movimientos_inventario_decants",
                columns: new[] { "inventario_decant_id", "fecha" });

            migrationBuilder.CreateIndex(
                name: "IX_movimientos_inventario_decants_preparacion_id",
                table: "movimientos_inventario_decants",
                column: "preparacion_id");

            migrationBuilder.CreateIndex(
                name: "IX_movimientos_inventario_decants_usuario_id",
                table: "movimientos_inventario_decants",
                column: "usuario_id");

            migrationBuilder.CreateIndex(
                name: "IX_preparaciones_decants_botella_abierta_id_fecha",
                table: "preparaciones_decants",
                columns: new[] { "botella_abierta_id", "fecha" });

            migrationBuilder.CreateIndex(
                name: "IX_preparaciones_decants_inventario_decant_id_fecha",
                table: "preparaciones_decants",
                columns: new[] { "inventario_decant_id", "fecha" });

            migrationBuilder.CreateIndex(
                name: "IX_preparaciones_decants_usuario_id",
                table: "preparaciones_decants",
                column: "usuario_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ajustes_botellas_abiertas");

            migrationBuilder.DropTable(
                name: "movimientos_inventario_decants");

            migrationBuilder.DropTable(
                name: "preparaciones_decants");

            migrationBuilder.DropTable(
                name: "botellas_abiertas");

            migrationBuilder.DropTable(
                name: "inventarios_decants");

            migrationBuilder.DropIndex(
                name: "IX_productos_presentaciones_producto_id_tipo_volumen_ml",
                table: "productos_presentaciones");

            migrationBuilder.DropCheckConstraint(
                name: "ck_productos_presentaciones_precio",
                table: "productos_presentaciones");

            migrationBuilder.DropCheckConstraint(
                name: "ck_productos_presentaciones_volumen",
                table: "productos_presentaciones");

            migrationBuilder.RenameIndex(
                name: "IX_productos_presentaciones_producto_id",
                table: "productos_presentaciones",
                newName: "ix_productos_presentaciones_producto");

            migrationBuilder.CreateIndex(
                name: "ux_productos_presentaciones_producto_tipo_volumen",
                table: "productos_presentaciones",
                columns: new[] { "producto_id", "tipo", "volumen_ml" },
                unique: true,
                filter: "\"activa\" = TRUE");

            migrationBuilder.AddCheckConstraint(
                name: "ck_productos_presentaciones_precio_no_negativo",
                table: "productos_presentaciones",
                sql: "\"precio_venta\" >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "ck_productos_presentaciones_volumen_positivo",
                table: "productos_presentaciones",
                sql: "\"volumen_ml\" > 0");
        }
    }
}

