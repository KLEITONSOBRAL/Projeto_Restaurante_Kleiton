using System.ComponentModel.DataAnnotations;
namespace ProjetoMVC.Models;
public class Categoria : Entidade
{
    [Required(ErrorMessage = "Informe o nome."), StringLength(80)]
    public string Nome { get; set; } = "";
}
