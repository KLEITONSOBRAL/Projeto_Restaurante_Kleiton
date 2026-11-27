using System.ComponentModel.DataAnnotations;
namespace ProjetoMVC.Models;
public class ItemPedido : Entidade
{
    public int PedidoId { get; set; }
    public Pedido? Pedido { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Selecione um produto.")]
    [Display(Name = "Produto")]
    public int ProdutoId { get; set; }
    public Produto? Produto { get; set; }
    [Range(1, 10000, ErrorMessage = "A quantidade deve estar entre 1 e 10000.")]
    public int Quantidade { get; set; }
    public decimal PrecoUnitario { get; set; }
}
