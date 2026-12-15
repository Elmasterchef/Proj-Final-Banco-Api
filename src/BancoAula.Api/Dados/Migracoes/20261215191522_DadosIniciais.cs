using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BancoAula.Api.Dados.Migracoes
{
    /// <inheritdoc />
    public partial class DadosIniciais : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Agencias",
                columns: new[] { "Id", "Cidade", "Nome" },
                values: new object[,]
                {
                    { 1, "Campo Grande", "Centro" },
                    { 2, "Campo Grande", "Moreninhas" }
                });

            migrationBuilder.InsertData(
                table: "Clientes",
                columns: new[] { "Id", "Cidade", "Cpf", "Email", "Nome" },
                values: new object[,]
                {
                    { 1, "Campo Grande", "11111111111", null, "João da Silva" },
                    { 2, "Campo Grande", "22222222222", null, "Maria Oliveira" },
                    { 3, "Campo Grande", "34567890123", "carla.mendes@email.com", "Carla Mendes" },
                    { 4, "Campo Grande", "45678901234", "diego.rocha@email.com", "Diego Rocha" },
                    { 5, "Campo Grande", "56789012345", "eduarda.alves@email.com", "Eduarda Alves" }
                });

            migrationBuilder.InsertData(
                table: "Contas",
                columns: new[] { "Id", "AgenciaId", "Ativa", "ClienteId", "Numero", "Saldo", "Tipo" },
                values: new object[,]
                {
                    { 1, 1, true, 1, "10001-1", 2500.00m, "Corrente" },
                    { 2, 1, true, 1, "10001-2", 8000.00m, "Poupanca" },
                    { 3, 2, true, 2, "20001-1", 1200.00m, "Corrente" },
                    { 4, 2, true, 3, "20002-1", 3200.00m, "Salario" },
                    { 5, 1, true, 4, "30001-1", 450.00m, "Corrente" },
                    { 6, 2, true, 5, "30002-1", 0.00m, "Corrente" }
                });

            migrationBuilder.InsertData(
                table: "Transacoes",
                columns: new[] { "Id", "ContaId", "DataHora", "Descricao", "Tipo", "Valor" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 11, 2, 9, 0, 0, 0, DateTimeKind.Unspecified), "Depósito inicial", "Deposito", 3000.00m },
                    { 2, 1, new DateTime(2026, 11, 5, 14, 20, 0, 0, DateTimeKind.Unspecified), "Saque no caixa eletrônico", "Saque", 500.00m },
                    { 3, 2, new DateTime(2026, 11, 2, 9, 15, 0, 0, DateTimeKind.Unspecified), "Depósito inicial", "Deposito", 8000.00m },
                    { 4, 3, new DateTime(2026, 11, 3, 10, 0, 0, 0, DateTimeKind.Unspecified), "Depósito inicial", "Deposito", 1215.00m },
                    { 5, 3, new DateTime(2026, 11, 10, 8, 0, 0, 0, DateTimeKind.Unspecified), "Tarifa de manutenção", "Tarifa", 15.00m },
                    { 6, 4, new DateTime(2026, 11, 5, 7, 0, 0, 0, DateTimeKind.Unspecified), "Crédito de salário", "Deposito", 3200.00m },
                    { 7, 5, new DateTime(2026, 11, 6, 16, 45, 0, 0, DateTimeKind.Unspecified), "Depósito inicial", "Deposito", 450.00m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Contas",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Transacoes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Transacoes",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Transacoes",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Transacoes",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Transacoes",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Transacoes",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Transacoes",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Contas",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Contas",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Contas",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Contas",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Contas",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Agencias",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Agencias",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
