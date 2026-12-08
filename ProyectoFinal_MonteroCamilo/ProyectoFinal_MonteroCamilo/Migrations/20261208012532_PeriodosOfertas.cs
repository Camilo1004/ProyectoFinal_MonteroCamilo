using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProyectoFinal_MonteroCamilo.Migrations
{
    /// <inheritdoc />
    public partial class PeriodosOfertas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cursos_Docentes_DocenteId",
                table: "Cursos");

            migrationBuilder.DropForeignKey(
                name: "FK_Matriculas_Cursos_CursoId",
                table: "Matriculas");

            migrationBuilder.DropIndex(
                name: "IX_Matriculas_EstudianteId",
                table: "Matriculas");

            migrationBuilder.DropIndex(
                name: "IX_Cursos_DocenteId",
                table: "Cursos");

            migrationBuilder.DropColumn(
                name: "Periodo",
                table: "Matriculas");

            migrationBuilder.DropColumn(
                name: "DocenteId",
                table: "Cursos");

            migrationBuilder.RenameColumn(
                name: "CursoId",
                table: "Matriculas",
                newName: "OfertaCursoId");

            migrationBuilder.RenameIndex(
                name: "IX_Matriculas_CursoId",
                table: "Matriculas",
                newName: "IX_Matriculas_OfertaCursoId");

            migrationBuilder.CreateTable(
                name: "Periodos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    InicioMatricula = table.Column<DateOnly>(type: "date", nullable: false),
                    CierreMatricula = table.Column<DateOnly>(type: "date", nullable: false),
                    InicioRetiro = table.Column<DateOnly>(type: "date", nullable: false),
                    CierreRetiro = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Periodos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OfertasCurso",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CursoId = table.Column<int>(type: "int", nullable: false),
                    PeriodoMatriculaId = table.Column<int>(type: "int", nullable: false),
                    DocenteId = table.Column<int>(type: "int", nullable: false),
                    Aula = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Dia = table.Column<int>(type: "int", nullable: false),
                    HoraInicio = table.Column<TimeOnly>(type: "time", nullable: false),
                    HoraFin = table.Column<TimeOnly>(type: "time", nullable: false),
                    CupoMaximo = table.Column<int>(type: "int", nullable: false),
                    Activa = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OfertasCurso", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OfertasCurso_Cursos_CursoId",
                        column: x => x.CursoId,
                        principalTable: "Cursos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OfertasCurso_Docentes_DocenteId",
                        column: x => x.DocenteId,
                        principalTable: "Docentes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OfertasCurso_Periodos_PeriodoMatriculaId",
                        column: x => x.PeriodoMatriculaId,
                        principalTable: "Periodos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Matriculas_EstudianteId_OfertaCursoId",
                table: "Matriculas",
                columns: new[] { "EstudianteId", "OfertaCursoId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OfertasCurso_CursoId_PeriodoMatriculaId",
                table: "OfertasCurso",
                columns: new[] { "CursoId", "PeriodoMatriculaId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OfertasCurso_DocenteId",
                table: "OfertasCurso",
                column: "DocenteId");

            migrationBuilder.CreateIndex(
                name: "IX_OfertasCurso_PeriodoMatriculaId",
                table: "OfertasCurso",
                column: "PeriodoMatriculaId");

            migrationBuilder.CreateIndex(
                name: "IX_Periodos_Nombre",
                table: "Periodos",
                column: "Nombre",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Matriculas_OfertasCurso_OfertaCursoId",
                table: "Matriculas",
                column: "OfertaCursoId",
                principalTable: "OfertasCurso",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Matriculas_OfertasCurso_OfertaCursoId",
                table: "Matriculas");

            migrationBuilder.DropTable(
                name: "OfertasCurso");

            migrationBuilder.DropTable(
                name: "Periodos");

            migrationBuilder.DropIndex(
                name: "IX_Matriculas_EstudianteId_OfertaCursoId",
                table: "Matriculas");

            migrationBuilder.RenameColumn(
                name: "OfertaCursoId",
                table: "Matriculas",
                newName: "CursoId");

            migrationBuilder.RenameIndex(
                name: "IX_Matriculas_OfertaCursoId",
                table: "Matriculas",
                newName: "IX_Matriculas_CursoId");

            migrationBuilder.AddColumn<string>(
                name: "Periodo",
                table: "Matriculas",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "DocenteId",
                table: "Cursos",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Matriculas_EstudianteId",
                table: "Matriculas",
                column: "EstudianteId");

            migrationBuilder.CreateIndex(
                name: "IX_Cursos_DocenteId",
                table: "Cursos",
                column: "DocenteId");

            migrationBuilder.AddForeignKey(
                name: "FK_Cursos_Docentes_DocenteId",
                table: "Cursos",
                column: "DocenteId",
                principalTable: "Docentes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Matriculas_Cursos_CursoId",
                table: "Matriculas",
                column: "CursoId",
                principalTable: "Cursos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
