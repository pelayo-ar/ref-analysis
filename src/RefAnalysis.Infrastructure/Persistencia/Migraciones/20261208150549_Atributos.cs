using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RefAnalysis.Infrastructure.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class Atributos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Atributos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Tipo = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    Ambito = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Descripcion = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    EsObligatorio = table.Column<bool>(type: "INTEGER", nullable: false),
                    PermiteValoresPersonalizados = table.Column<bool>(type: "INTEGER", nullable: false),
                    Orden = table.Column<int>(type: "INTEGER", nullable: false),
                    ClaveNombre = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    Nombre = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Activo = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Atributos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OpcionesAtributo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    DefinicionId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Orden = table.Column<int>(type: "INTEGER", nullable: false),
                    ClaveNombre = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    Nombre = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Activo = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OpcionesAtributo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OpcionesAtributo_Atributos_DefinicionId",
                        column: x => x.DefinicionId,
                        principalTable: "Atributos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Atributos_ClaveNombre",
                table: "Atributos",
                column: "ClaveNombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OpcionesAtributo_DefinicionId_ClaveNombre",
                table: "OpcionesAtributo",
                columns: new[] { "DefinicionId", "ClaveNombre" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OpcionesAtributo");

            migrationBuilder.DropTable(
                name: "Atributos");
        }
    }
}
