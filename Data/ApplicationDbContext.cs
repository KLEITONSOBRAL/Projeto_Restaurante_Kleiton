using Microsoft.EntityFrameworkCore;
using ProjetoMVC.Models;
namespace ProjetoMVC.Data;
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Produto> Produtos => Set<Produto>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<ItemPedido> ItensPedido => Set<ItemPedido>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Categoria>().HasBaseType((Type?)null);
        modelBuilder.Entity<Cliente>().HasBaseType((Type?)null);
        modelBuilder.Entity<Produto>().HasBaseType((Type?)null);
        modelBuilder.Entity<Pedido>().HasBaseType((Type?)null);
        modelBuilder.Entity<ItemPedido>().HasBaseType((Type?)null);
        modelBuilder.Entity<Produto>().HasOne(p => p.Categoria).WithMany().HasForeignKey(p => p.CategoriaId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Pedido>().HasOne(p => p.Cliente).WithMany().HasForeignKey(p => p.ClienteId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ItemPedido>().HasOne(i => i.Pedido).WithMany(p => p.Itens).HasForeignKey(i => i.PedidoId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<ItemPedido>().HasOne(i => i.Produto).WithMany().HasForeignKey(i => i.ProdutoId).OnDelete(DeleteBehavior.Restrict);
    }
}
