using System.ComponentModel.DataAnnotations;
namespace ProjetoMVC.Models;
public class Produto : Entidade
{
    [Required(ErrorMessage = "Informe o nome."), StringLength(100)]
    public string Nome { get; set; } = "";
    [Range(typeof(decimal), "0.01", "999999.99", ErrorMessage = "Informe um preço positivo.")]
    [Display(Name = "Preço")]
    public decimal Preco { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Selecione uma categoria.")]
    [Display(Name = "Categoria")]
    public int CategoriaId { get; set; }
    public Categoria? Categoria { get; set; }
}
