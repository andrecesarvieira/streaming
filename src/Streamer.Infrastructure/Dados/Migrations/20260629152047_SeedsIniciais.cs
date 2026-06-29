using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Streamer.Infrastructure.Dados.Migrations
{
    /// <inheritdoc />
    public partial class SeedsIniciais : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Usuarios",
                columns: new[] { "Id", "Nome", "Email", "Senha", "CriadoEm" },
                values: new object[]
                {
                    new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                    "Aluno Demo",
                    "aluno@demo.com",
                    "123456",
                    new DateTime(2026, 6, 29, 12, 0, 0, DateTimeKind.Utc)
                });

            migrationBuilder.InsertData(
                table: "Bandas",
                columns: new[] { "Id", "Nome", "Descricao" },
                values: new object[,]
                {
                    { new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb1"), "The Byte Tones", "Rock alternativo para noites de codigo." },
                    { new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb2"), "Null Reference", "Synth pop com riffs de terminal." },
                    { new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb3"), "Banda Horizonte", "MPB independente com arranjos modernos." }
                });

            migrationBuilder.InsertData(
                table: "Albuns",
                columns: new[] { "Id", "Titulo", "AnoLancamento", "BandaId" },
                values: new object[,]
                {
                    { new Guid("cccccccc-cccc-cccc-cccc-ccccccccccc1"), "Compile Again", 2024, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb1") },
                    { new Guid("cccccccc-cccc-cccc-cccc-ccccccccccc2"), "Stack Trace Love", 2025, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb2") },
                    { new Guid("cccccccc-cccc-cccc-cccc-ccccccccccc3"), "Cidade Solar", 2023, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb3") }
                });

            migrationBuilder.InsertData(
                table: "Musicas",
                columns: new[] { "Id", "Titulo", "DuracaoEmSegundos", "BandaId", "AlbumId" },
                values: new object[,]
                {
                    { new Guid("dddddddd-dddd-dddd-dddd-ddddddddddd1"), "Build Verde", 184, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb1"), new Guid("cccccccc-cccc-cccc-cccc-ccccccccccc1") },
                    { new Guid("dddddddd-dddd-dddd-dddd-ddddddddddd2"), "Hot Reload", 201, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb1"), new Guid("cccccccc-cccc-cccc-cccc-ccccccccccc1") },
                    { new Guid("dddddddd-dddd-dddd-dddd-ddddddddddd3"), "Objeto Perdido", 223, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb2"), new Guid("cccccccc-cccc-cccc-cccc-ccccccccccc2") },
                    { new Guid("dddddddd-dddd-dddd-dddd-ddddddddddd4"), "Noite Assincrona", 198, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb2"), new Guid("cccccccc-cccc-cccc-cccc-ccccccccccc2") },
                    { new Guid("dddddddd-dddd-dddd-dddd-ddddddddddd5"), "Manha de Domingo", 216, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb3"), new Guid("cccccccc-cccc-cccc-cccc-ccccccccccc3") }
                });

            migrationBuilder.InsertData(
                table: "PlanosAssinatura",
                columns: new[] { "Id", "Nome", "Preco", "Descricao" },
                values: new object[,]
                {
                    { new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeee2"), "Individual", 19.90m, "Pagamento aprovado na simulacao." },
                    { new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeee3"), "Premium", 29.90m, "Pagamento negado na simulacao." }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Musicas",
                keyColumn: "Id",
                keyValues: new object[]
                {
                    new Guid("dddddddd-dddd-dddd-dddd-ddddddddddd1"),
                    new Guid("dddddddd-dddd-dddd-dddd-ddddddddddd2"),
                    new Guid("dddddddd-dddd-dddd-dddd-ddddddddddd3"),
                    new Guid("dddddddd-dddd-dddd-dddd-ddddddddddd4"),
                    new Guid("dddddddd-dddd-dddd-dddd-ddddddddddd5")
                });

            migrationBuilder.DeleteData(
                table: "Albuns",
                keyColumn: "Id",
                keyValues: new object[]
                {
                    new Guid("cccccccc-cccc-cccc-cccc-ccccccccccc1"),
                    new Guid("cccccccc-cccc-cccc-cccc-ccccccccccc2"),
                    new Guid("cccccccc-cccc-cccc-cccc-ccccccccccc3")
                });

            migrationBuilder.DeleteData(
                table: "Bandas",
                keyColumn: "Id",
                keyValues: new object[]
                {
                    new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb1"),
                    new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb2"),
                    new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb3")
                });

            migrationBuilder.DeleteData(
                table: "PlanosAssinatura",
                keyColumn: "Id",
                keyValues: new object[]
                {
                    new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeee2"),
                    new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeee3")
                });

            migrationBuilder.DeleteData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"));
        }
    }
}
