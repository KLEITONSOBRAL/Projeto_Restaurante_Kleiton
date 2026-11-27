using System.ComponentModel.DataAnnotations;
namespace ProjetoMVC.Models;
public class Pedido : Entidade
{
    [Range(1, int.MaxValue, ErrorMessage = "Selecione um cliente.")]
    [Display(Name = "Cliente")]
    public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }
    public DateTime Data { get; set; } = DateTime.Now;
    public decimal Total { get; set; }
    public List<ItemPedido> Itens { get; set; } = new();
}
