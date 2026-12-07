using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Ouvilivro.Migrations;

/// <inheritdoc />
public partial class _20261207021530_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Capitulo",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                LivroID = table.Column<int>(type: "integer", nullable: false),
                Ordem = table.Column<int>(type: "integer", nullable: false),
                ArquivoAudio = table.Column<string>(type: "text", nullable: true),
                Duracao = table.Column<int>(type: "integer", nullable: false),
                ConteudoTexto = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Capitulo", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Livro",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Titulo = table.Column<string>(type: "text", nullable: false),
                Autor = table.Column<string>(type: "text", nullable: false),
                URLCapa = table.Column<string>(type: "text", nullable: false),
                Descricao = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Livro", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Capitulo");

        migrationBuilder.DropTable(
            name: "Livro");
    }
}
