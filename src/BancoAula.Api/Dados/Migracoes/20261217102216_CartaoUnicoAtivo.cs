using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BancoAula.Api.Dados.Migracoes
{
    /// <inheritdoc />
    public partial class CartaoUnicoAtivo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Cartoes_ContaId",
                table: "Cartoes");

            migrationBuilder.CreateIndex(
                name: "IX_Cartoes_UmAtivoPorConta",
                table: "Cartoes",
                column: "ContaId",
                unique: true,
                filter: "[Status] = 'Ativo'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Cartoes_UmAtivoPorConta",
                table: "Cartoes");

            migrationBuilder.CreateIndex(
                name: "IX_Cartoes_ContaId",
                table: "Cartoes",
                column: "ContaId");
        }
    }
}
