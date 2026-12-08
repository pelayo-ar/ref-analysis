using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RefAnalysis.Infrastructure.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class ClaveNombreCatalogo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_NodosEtiqueta_Nombre",
                table: "NodosEtiqueta");

            migrationBuilder.DropIndex(
                name: "IX_NodosEtiqueta_PadreId_Nombre",
                table: "NodosEtiqueta");

            migrationBuilder.DropIndex(
                name: "IX_Federaciones_Nombre",
                table: "Federaciones");

            migrationBuilder.DropIndex(
                name: "IX_Equipos_Nombre",
                table: "Equipos");

            migrationBuilder.DropIndex(
                name: "IX_Competiciones_Nombre",
                table: "Competiciones");

            migrationBuilder.DropIndex(
                name: "IX_Categorias_Nombre",
                table: "Categorias");

            migrationBuilder.DropIndex(
                name: "IX_Arbitros_Nombre",
                table: "Arbitros");

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "NodosEtiqueta",
                type: "TEXT",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 200,
                oldCollation: "NOCASE");

            migrationBuilder.AddColumn<string>(
                name: "ClaveNombre",
                table: "NodosEtiqueta",
                type: "TEXT",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Federaciones",
                type: "TEXT",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 200,
                oldCollation: "NOCASE");

            migrationBuilder.AddColumn<string>(
                name: "ClaveNombre",
                table: "Federaciones",
                type: "TEXT",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Equipos",
                type: "TEXT",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 200,
                oldCollation: "NOCASE");

            migrationBuilder.AddColumn<string>(
                name: "ClaveNombre",
                table: "Equipos",
                type: "TEXT",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Competiciones",
                type: "TEXT",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 200,
                oldCollation: "NOCASE");

            migrationBuilder.AddColumn<string>(
                name: "ClaveNombre",
                table: "Competiciones",
                type: "TEXT",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Categorias",
                type: "TEXT",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 200,
                oldCollation: "NOCASE");

            migrationBuilder.AddColumn<string>(
                name: "ClaveNombre",
                table: "Categorias",
                type: "TEXT",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Arbitros",
                type: "TEXT",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 200,
                oldCollation: "NOCASE");

            migrationBuilder.AddColumn<string>(
                name: "ClaveNombre",
                table: "Arbitros",
                type: "TEXT",
                maxLength: 200,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_NodosEtiqueta_ClaveNombre",
                table: "NodosEtiqueta",
                column: "ClaveNombre",
                unique: true,
                filter: "\"PadreId\" IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_NodosEtiqueta_PadreId_ClaveNombre",
                table: "NodosEtiqueta",
                columns: new[] { "PadreId", "ClaveNombre" },
                unique: true,
                filter: "\"PadreId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Federaciones_ClaveNombre",
                table: "Federaciones",
                column: "ClaveNombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Equipos_ClaveNombre",
                table: "Equipos",
                column: "ClaveNombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Competiciones_ClaveNombre",
                table: "Competiciones",
                column: "ClaveNombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Categorias_ClaveNombre",
                table: "Categorias",
                column: "ClaveNombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Arbitros_ClaveNombre",
                table: "Arbitros",
                column: "ClaveNombre",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_NodosEtiqueta_ClaveNombre",
                table: "NodosEtiqueta");

            migrationBuilder.DropIndex(
                name: "IX_NodosEtiqueta_PadreId_ClaveNombre",
                table: "NodosEtiqueta");

            migrationBuilder.DropIndex(
                name: "IX_Federaciones_ClaveNombre",
                table: "Federaciones");

            migrationBuilder.DropIndex(
                name: "IX_Equipos_ClaveNombre",
                table: "Equipos");

            migrationBuilder.DropIndex(
                name: "IX_Competiciones_ClaveNombre",
                table: "Competiciones");

            migrationBuilder.DropIndex(
                name: "IX_Categorias_ClaveNombre",
                table: "Categorias");

            migrationBuilder.DropIndex(
                name: "IX_Arbitros_ClaveNombre",
                table: "Arbitros");

            migrationBuilder.DropColumn(
                name: "ClaveNombre",
                table: "NodosEtiqueta");

            migrationBuilder.DropColumn(
                name: "ClaveNombre",
                table: "Federaciones");

            migrationBuilder.DropColumn(
                name: "ClaveNombre",
                table: "Equipos");

            migrationBuilder.DropColumn(
                name: "ClaveNombre",
                table: "Competiciones");

            migrationBuilder.DropColumn(
                name: "ClaveNombre",
                table: "Categorias");

            migrationBuilder.DropColumn(
                name: "ClaveNombre",
                table: "Arbitros");

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "NodosEtiqueta",
                type: "TEXT",
                maxLength: 200,
                nullable: false,
                collation: "NOCASE",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Federaciones",
                type: "TEXT",
                maxLength: 200,
                nullable: false,
                collation: "NOCASE",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Equipos",
                type: "TEXT",
                maxLength: 200,
                nullable: false,
                collation: "NOCASE",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Competiciones",
                type: "TEXT",
                maxLength: 200,
                nullable: false,
                collation: "NOCASE",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Categorias",
                type: "TEXT",
                maxLength: 200,
                nullable: false,
                collation: "NOCASE",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Arbitros",
                type: "TEXT",
                maxLength: 200,
                nullable: false,
                collation: "NOCASE",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 200);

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

            migrationBuilder.CreateIndex(
                name: "IX_Federaciones_Nombre",
                table: "Federaciones",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Equipos_Nombre",
                table: "Equipos",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Competiciones_Nombre",
                table: "Competiciones",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Categorias_Nombre",
                table: "Categorias",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Arbitros_Nombre",
                table: "Arbitros",
                column: "Nombre",
                unique: true);
        }
    }
}
