using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Streamer.Infrastructure.Dados.Migrations
{
    /// <inheritdoc />
    public partial class AjustarPlanosAssinatura : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "PlanosAssinatura",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeee1"));

            migrationBuilder.UpdateData(
                table: "PlanosAssinatura",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeee2"),
                column: "Descricao",
                value: "Pagamento aprovado na simulacao.");

            migrationBuilder.UpdateData(
                table: "PlanosAssinatura",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeee3"),
                column: "Descricao",
                value: "Pagamento negado na simulacao.");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "PlanosAssinatura",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeee2"),
                column: "Descricao",
                value: "Plano individual para demonstracao.");

            migrationBuilder.UpdateData(
                table: "PlanosAssinatura",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeee3"),
                column: "Descricao",
                value: "Plano premium para demonstracao.");

            migrationBuilder.InsertData(
                table: "PlanosAssinatura",
                columns: new[] { "Id", "Descricao", "Nome", "Preco" },
                values: new object[] { new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeee1"), "Acesso basico ao catalogo.", "Gratuito", 0m });
        }
    }
}
