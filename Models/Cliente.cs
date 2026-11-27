using System.ComponentModel.DataAnnotations;
namespace ProjetoMVC.Models;
public class Cliente : Entidade
{
    [Required(ErrorMessage = "Informe o nome."), StringLength(100)]
    public string Nome { get; set; } = "";
    [Required, Phone, StringLength(25)]
    public string Telefone { get; set; } = "";
}
