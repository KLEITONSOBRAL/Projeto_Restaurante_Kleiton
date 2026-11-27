using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using ProjetoMVC.Data;
namespace ProjetoMVC.Migrations;
[DbContext(typeof(ApplicationDbContext))]
public class ApplicationDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder) => Configurar(modelBuilder);
    internal static void Configurar(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "8.0.11");
        modelBuilder.Entity("ProjetoMVC.Models.Categoria", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
            b.Property<string>("Nome").IsRequired().HasMaxLength(80).HasColumnType("TEXT");
            b.HasKey("Id");
            b.ToTable("Categorias");
        });
        modelBuilder.Entity("ProjetoMVC.Models.Cliente", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
            b.Property<string>("Nome").IsRequired().HasMaxLength(100).HasColumnType("TEXT");
            b.Property<string>("Telefone").IsRequired().HasMaxLength(25).HasColumnType("TEXT");
            b.HasKey("Id");
            b.ToTable("Clientes");
        });
        modelBuilder.Entity("ProjetoMVC.Models.Produto", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
            b.Property<string>("Nome").IsRequired().HasMaxLength(100).HasColumnType("TEXT");
            b.Property<decimal>("Preco").HasColumnType("TEXT");
            b.Property<int>("CategoriaId").HasColumnType("INTEGER");
            b.HasKey("Id");
            b.HasIndex("CategoriaId");
            b.ToTable("Produtos");
        });
        modelBuilder.Entity("ProjetoMVC.Models.Pedido", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
            b.Property<int>("ClienteId").HasColumnType("INTEGER");
            b.Property<DateTime>("Data").HasColumnType("TEXT");
            b.Property<decimal>("Total").HasColumnType("TEXT");
            b.HasKey("Id");
            b.HasIndex("ClienteId");
            b.ToTable("Pedidos");
        });
        modelBuilder.Entity("ProjetoMVC.Models.ItemPedido", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
            b.Property<int>("PedidoId").HasColumnType("INTEGER");
            b.Property<int>("ProdutoId").HasColumnType("INTEGER");
            b.Property<int>("Quantidade").HasColumnType("INTEGER");
            b.Property<decimal>("PrecoUnitario").HasColumnType("TEXT");
            b.HasKey("Id");
            b.HasIndex("PedidoId");
            b.HasIndex("ProdutoId");
            b.ToTable("ItensPedido");
        });
        modelBuilder.Entity("ProjetoMVC.Models.Produto", b => b.HasOne("ProjetoMVC.Models.Categoria", "Categoria").WithMany().HasForeignKey("CategoriaId").OnDelete(DeleteBehavior.Restrict).IsRequired());
        modelBuilder.Entity("ProjetoMVC.Models.Pedido", b => b.HasOne("ProjetoMVC.Models.Cliente", "Cliente").WithMany().HasForeignKey("ClienteId").OnDelete(DeleteBehavior.Restrict).IsRequired());
        modelBuilder.Entity("ProjetoMVC.Models.ItemPedido", b => b.HasOne("ProjetoMVC.Models.Pedido", "Pedido").WithMany("Itens").HasForeignKey("PedidoId").OnDelete(DeleteBehavior.Cascade).IsRequired());
        modelBuilder.Entity("ProjetoMVC.Models.ItemPedido", b => b.HasOne("ProjetoMVC.Models.Produto", "Produto").WithMany().HasForeignKey("ProdutoId").OnDelete(DeleteBehavior.Restrict).IsRequired());
    }
}
