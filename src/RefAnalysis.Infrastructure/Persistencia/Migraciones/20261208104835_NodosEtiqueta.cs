using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RefAnalysis.Infrastructure.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class NodosEtiqueta : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "NodosEtiqueta",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    PadreId = table.Column<Guid>(type: "TEXT", nullable: true),
                    Orden = table.Column<int>(type: "INTEGER", nullable: false),
                    Nombre = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false, collation: "NOCASE"),
                    Activo = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NodosEtiqueta", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NodosEtiqueta_NodosEtiqueta_PadreId",
                        column: x => x.PadreId,
                        principalTable: "NodosEtiqueta",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_NodosEtiqueta_Nombre",
                table: "NodosEtiqueta",
                column: "Nombre",
                unique: true,
                filter: "\"PadreId\" IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_NodosEtiqueta_PadreId_Nombre",
                table: "NodosEtiqueta",
                columns: new[] { "PadreId", "Nombre" },
                unique: true,
                filter: "\"PadreId\" IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "NodosEtiqueta");
        }
    }
}
