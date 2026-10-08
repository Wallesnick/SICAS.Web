using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SICAS.Migrations
{
    /// <inheritdoc />
    public partial class CriacaoEstruturaInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Sinistros",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NumeroProcesso = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Placa = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    ModeloVeiculo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NomeEnvolvido = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    OficinaNome = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    DataAbertura = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    TipoFornecimento = table.Column<int>(type: "int", nullable: false),
                    ValorMaoDeObra = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MaoDeObraAprovada = table.Column<bool>(type: "bit", nullable: false),
                    DataAprovacaoMO = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AprovadoPorMO = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ValorTotalPecasAprovadas = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PecasAprovadas = table.Column<bool>(type: "bit", nullable: false),
                    DataAprovacaoPecas = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AprovadoPorPecas = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MotivoRecusa = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sinistros", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AnexosSinistros",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SinistroId = table.Column<int>(type: "int", nullable: false),
                    NomeArquivo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UrlAcesso = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TipoArquivo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DataUpload = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnexosSinistros", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AnexosSinistros_Sinistros_SinistroId",
                        column: x => x.SinistroId,
                        principalTable: "Sinistros",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PecasCotacoes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SinistroId = table.Column<int>(type: "int", nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Quantidade = table.Column<int>(type: "int", nullable: false),
                    Fornecedor1Nome = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Fornecedor1Valor = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Fornecedor2Nome = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Fornecedor2Valor = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Fornecedor3Nome = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Fornecedor3Valor = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MenorValor = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FornecedorVencedor = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PecasCotacoes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PecasCotacoes_Sinistros_SinistroId",
                        column: x => x.SinistroId,
                        principalTable: "Sinistros",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AnexosSinistros_SinistroId",
                table: "AnexosSinistros",
                column: "SinistroId");

            migrationBuilder.CreateIndex(
                name: "IX_PecasCotacoes_SinistroId",
                table: "PecasCotacoes",
                column: "SinistroId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AnexosSinistros");

            migrationBuilder.DropTable(
                name: "PecasCotacoes");

            migrationBuilder.DropTable(
                name: "Sinistros");
        }
    }
}
