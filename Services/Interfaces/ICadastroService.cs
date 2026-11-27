using ProjetoMVC.Models;
namespace ProjetoMVC.Services.Interfaces;
public interface ICadastroService<T> where T : Entidade
{
    List<T> Listar();
    T? Buscar(int id);
    void Criar(T entidade);
    void Editar(int id, T entidade);
    void Excluir(int id);
}
