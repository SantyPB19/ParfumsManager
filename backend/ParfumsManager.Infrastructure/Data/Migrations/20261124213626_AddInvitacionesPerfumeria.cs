using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParfumsManager.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddInvitacionesPerfumeria : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "invitaciones_perfumeria",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    perfumeria_id = table.Column<Guid>(type: "uuid", nullable: false),
                    correo = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: false),
                    correo_normalizado = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: false),
                    rol = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    token_hash = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    usuario_invitador_id = table.Column<Guid>(type: "uuid", nullable: false),
                    usuario_aceptante_id = table.Column<Guid>(type: "uuid", nullable: true),
                    estado = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    fecha_creacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    fecha_expiracion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    fecha_respuesta = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_invitaciones_perfumeria", x => x.id);
                    table.ForeignKey(
                        name: "FK_invitaciones_perfumeria_perfumerias_perfumeria_id",
                        column: x => x.perfumeria_id,
                        principalTable: "perfumerias",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_invitaciones_perfumeria_usuarios_usuario_aceptante_id",
                        column: x => x.usuario_aceptante_id,
                        principalTable: "usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_invitaciones_perfumeria_usuarios_usuario_invitador_id",
                        column: x => x.usuario_invitador_id,
                        principalTable: "usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_invitaciones_perfumeria_correo",
                table: "invitaciones_perfumeria",
                column: "correo_normalizado");

            migrationBuilder.CreateIndex(
                name: "ix_invitaciones_perfumeria_estado",
                table: "invitaciones_perfumeria",
                columns: new[] { "perfumeria_id", "estado" });

            migrationBuilder.CreateIndex(
                name: "IX_invitaciones_perfumeria_usuario_aceptante_id",
                table: "invitaciones_perfumeria",
                column: "usuario_aceptante_id");

            migrationBuilder.CreateIndex(
                name: "IX_invitaciones_perfumeria_usuario_invitador_id",
                table: "invitaciones_perfumeria",
                column: "usuario_invitador_id");

            migrationBuilder.CreateIndex(
                name: "ux_invitaciones_perfumeria_correo_pendiente",
                table: "invitaciones_perfumeria",
                columns: new[] { "perfumeria_id", "correo_normalizado" },
                unique: true,
                filter: "\"estado\" = 'Pendiente'");

            migrationBuilder.CreateIndex(
                name: "ux_invitaciones_perfumeria_token_hash",
                table: "invitaciones_perfumeria",
                column: "token_hash",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "invitaciones_perfumeria");
        }
    }
}
