using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrologiBackend.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCpfToString : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "cpf",
                table: "EntregadoresPessoas",
                newName: "Cpf");

            migrationBuilder.AlterColumn<string>(
                name: "Cpf",
                table: "EntregadoresPessoas",
                type: "nvarchar(14)",
                maxLength: 14,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Cpf",
                table: "EntregadoresPessoas",
                newName: "cpf");

            migrationBuilder.AlterColumn<int>(
                name: "cpf",
                table: "EntregadoresPessoas",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(14)",
                oldMaxLength: 14);
        }
    }
}
