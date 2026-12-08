using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProyectoFinal_MonteroCamilo.Migrations
{
    /// <inheritdoc />
    public partial class MatriculaAprobada : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Aprobada",
                table: "Matriculas",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Aprobada",
                table: "Matriculas");
        }
    }
}
