using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using ProjetoMVC.Data;
namespace ProjetoMVC.Migrations;
[DbContext(typeof(ApplicationDbContext))]
[Migration("20261124000000_Inicial")]
public class Inicial : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable("Categorias", table => new { Id = table.Column<int>("INTEGER", nullable: false).Annotation("Sqlite:Autoincrement", true), Nome = table.Column<string>("TEXT", maxLength: 80, nullable: false) }, constraints: table => table.PrimaryKey("PK_Categorias", x => x.Id));
        migrationBuilder.CreateTable("Clientes", table => new { Id = table.Column<int>("INTEGER", nullable: false).Annotation("Sqlite:Autoincrement", true), Nome = table.Column<string>("TEXT", maxLength: 100, nullable: false), Telefone = table.Column<string>("TEXT", maxLength: 25, nullable: false) }, constraints: table => table.PrimaryKey("PK_Clientes", x => x.Id));
        migrationBuilder.CreateTable("Produtos", table => new { Id = table.Column<int>("INTEGER", nullable: false).Annotation("Sqlite:Autoincrement", true), Nome = table.Column<string>("TEXT", maxLength: 100, nullable: false), Preco = table.Column<decimal>("TEXT", nullable: false), CategoriaId = table.Column<int>("INTEGER", nullable: false) }, constraints: table => { table.PrimaryKey("PK_Produtos", x => x.Id); table.ForeignKey("FK_Produtos_Categorias_CategoriaId", x => x.CategoriaId, "Categorias", "Id", onDelete: ReferentialAction.Restrict); });
        migrationBuilder.CreateTable("Pedidos", table => new { Id = table.Column<int>("INTEGER", nullable: false).Annotation("Sqlite:Autoincrement", true), ClienteId = table.Column<int>("INTEGER", nullable: false), Data = table.Column<DateTime>("TEXT", nullable: false), Total = table.Column<decimal>("TEXT", nullable: false) }, constraints: table => { table.PrimaryKey("PK_Pedidos", x => x.Id); table.ForeignKey("FK_Pedidos_Clientes_ClienteId", x => x.ClienteId, "Clientes", "Id", onDelete: ReferentialAction.Restrict); });
        migrationBuilder.CreateTable("ItensPedido", table => new { Id = table.Column<int>("INTEGER", nullable: false).Annotation("Sqlite:Autoincrement", true), PedidoId = table.Column<int>("INTEGER", nullable: false), ProdutoId = table.Column<int>("INTEGER", nullable: false), Quantidade = table.Column<int>("INTEGER", nullable: false), PrecoUnitario = table.Column<decimal>("TEXT", nullable: false) }, constraints: table => { table.PrimaryKey("PK_ItensPedido", x => x.Id); table.ForeignKey("FK_ItensPedido_Pedidos_PedidoId", x => x.PedidoId, "Pedidos", "Id", onDelete: ReferentialAction.Cascade); table.ForeignKey("FK_ItensPedido_Produtos_ProdutoId", x => x.ProdutoId, "Produtos", "Id", onDelete: ReferentialAction.Restrict); });
        migrationBuilder.CreateIndex("IX_Produtos_CategoriaId", "Produtos", "CategoriaId");
        migrationBuilder.CreateIndex("IX_Pedidos_ClienteId", "Pedidos", "ClienteId");
        migrationBuilder.CreateIndex("IX_ItensPedido_PedidoId", "ItensPedido", "PedidoId");
        migrationBuilder.CreateIndex("IX_ItensPedido_ProdutoId", "ItensPedido", "ProdutoId");
    }
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("ItensPedido");
        migrationBuilder.DropTable("Pedidos");
        migrationBuilder.DropTable("Produtos");
        migrationBuilder.DropTable("Clientes");
        migrationBuilder.DropTable("Categorias");
    }
    protected override void BuildTargetModel(ModelBuilder modelBuilder) => ApplicationDbContextModelSnapshot.Configurar(modelBuilder);
}
