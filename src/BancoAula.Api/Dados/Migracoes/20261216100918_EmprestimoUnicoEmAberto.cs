using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BancoAula.Api.Dados.Migracoes
{
    /// <inheritdoc />
    public partial class EmprestimoUnicoEmAberto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Emprestimos_ClienteId",
                table: "Emprestimos");

            migrationBuilder.CreateIndex(
                name: "IX_Emprestimos_UmEmAbertoPorCliente",
                table: "Emprestimos",
                column: "ClienteId",
                unique: true,
                filter: "[Status] = 'Aprovado'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Emprestimos_UmEmAbertoPorCliente",
                table: "Emprestimos");

            migrationBuilder.CreateIndex(
                name: "IX_Emprestimos_ClienteId",
                table: "Emprestimos",
                column: "ClienteId");
        }
    }
}
