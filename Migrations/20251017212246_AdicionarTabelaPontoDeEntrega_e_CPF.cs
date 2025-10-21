using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrologiBackend.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarTabelaPontoDeEntrega_e_CPF : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "cpf",
                table: "EntregadoresPessoas",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "cpf",
                table: "EntregadoresPessoas");
        }
    }
}
