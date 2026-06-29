using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Streamer.Infrastructure.Dados.Migrations
{
    /// <inheritdoc />
    public partial class RemoverAssinaturaDemoPadrao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Assinaturas",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-ffff-ffff-ffff-fffffffffff1"));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Assinaturas",
                columns: new[] { "Id", "Ativa", "EncerradaEm", "IniciadaEm", "PlanoAssinaturaId", "UsuarioId" },
                values: new object[] { new Guid("ffffffff-ffff-ffff-ffff-fffffffffff1"), true, null, new DateTime(2026, 6, 29, 12, 10, 0, 0, DateTimeKind.Utc), new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeee2"), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") });
        }
    }
}
