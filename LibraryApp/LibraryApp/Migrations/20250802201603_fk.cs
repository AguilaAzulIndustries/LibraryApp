using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibraryApp.Migrations
{
    /// <inheritdoc />
    public partial class fk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PrestamoId",
                table: "Moras");

            migrationBuilder.DropColumn(
                name: "estado",
                table: "Estudiantes");

            migrationBuilder.AlterColumn<int>(
                name: "MoraId",
                table: "Prestamos",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "ExistenciaId",
                table: "Prestamos",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "EstudianteId",
                table: "Prestamos",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "GeneroId",
                table: "Libros",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "estadoId",
                table: "Existencias",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "LibroId",
                table: "Existencias",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "BibliotecaId",
                table: "Existencias",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_Prestamos_EstudianteId",
                table: "Prestamos",
                column: "EstudianteId");

            migrationBuilder.CreateIndex(
                name: "IX_Prestamos_ExistenciaId",
                table: "Prestamos",
                column: "ExistenciaId");

            migrationBuilder.CreateIndex(
                name: "IX_Prestamos_MoraId",
                table: "Prestamos",
                column: "MoraId");

            migrationBuilder.CreateIndex(
                name: "IX_Libros_GeneroId",
                table: "Libros",
                column: "GeneroId");

            migrationBuilder.CreateIndex(
                name: "IX_Existencias_BibliotecaId",
                table: "Existencias",
                column: "BibliotecaId");

            migrationBuilder.CreateIndex(
                name: "IX_Existencias_estadoId",
                table: "Existencias",
                column: "estadoId");

            migrationBuilder.CreateIndex(
                name: "IX_Existencias_LibroId",
                table: "Existencias",
                column: "LibroId");

            migrationBuilder.AddForeignKey(
                name: "FK_Existencias_Bibliotecas_BibliotecaId",
                table: "Existencias",
                column: "BibliotecaId",
                principalTable: "Bibliotecas",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Existencias_Estados_estadoId",
                table: "Existencias",
                column: "estadoId",
                principalTable: "Estados",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Existencias_Libros_LibroId",
                table: "Existencias",
                column: "LibroId",
                principalTable: "Libros",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Libros_Generos_GeneroId",
                table: "Libros",
                column: "GeneroId",
                principalTable: "Generos",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Prestamos_Estudiantes_EstudianteId",
                table: "Prestamos",
                column: "EstudianteId",
                principalTable: "Estudiantes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Prestamos_Existencias_ExistenciaId",
                table: "Prestamos",
                column: "ExistenciaId",
                principalTable: "Existencias",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Prestamos_Moras_MoraId",
                table: "Prestamos",
                column: "MoraId",
                principalTable: "Moras",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Existencias_Bibliotecas_BibliotecaId",
                table: "Existencias");

            migrationBuilder.DropForeignKey(
                name: "FK_Existencias_Estados_estadoId",
                table: "Existencias");

            migrationBuilder.DropForeignKey(
                name: "FK_Existencias_Libros_LibroId",
                table: "Existencias");

            migrationBuilder.DropForeignKey(
                name: "FK_Libros_Generos_GeneroId",
                table: "Libros");

            migrationBuilder.DropForeignKey(
                name: "FK_Prestamos_Estudiantes_EstudianteId",
                table: "Prestamos");

            migrationBuilder.DropForeignKey(
                name: "FK_Prestamos_Existencias_ExistenciaId",
                table: "Prestamos");

            migrationBuilder.DropForeignKey(
                name: "FK_Prestamos_Moras_MoraId",
                table: "Prestamos");

            migrationBuilder.DropIndex(
                name: "IX_Prestamos_EstudianteId",
                table: "Prestamos");

            migrationBuilder.DropIndex(
                name: "IX_Prestamos_ExistenciaId",
                table: "Prestamos");

            migrationBuilder.DropIndex(
                name: "IX_Prestamos_MoraId",
                table: "Prestamos");

            migrationBuilder.DropIndex(
                name: "IX_Libros_GeneroId",
                table: "Libros");

            migrationBuilder.DropIndex(
                name: "IX_Existencias_BibliotecaId",
                table: "Existencias");

            migrationBuilder.DropIndex(
                name: "IX_Existencias_estadoId",
                table: "Existencias");

            migrationBuilder.DropIndex(
                name: "IX_Existencias_LibroId",
                table: "Existencias");

            migrationBuilder.AlterColumn<int>(
                name: "MoraId",
                table: "Prestamos",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ExistenciaId",
                table: "Prestamos",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "EstudianteId",
                table: "Prestamos",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PrestamoId",
                table: "Moras",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "GeneroId",
                table: "Libros",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "estadoId",
                table: "Existencias",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "LibroId",
                table: "Existencias",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "BibliotecaId",
                table: "Existencias",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "estado",
                table: "Estudiantes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
