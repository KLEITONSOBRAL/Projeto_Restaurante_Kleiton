using ProjetoMVC.Models;
namespace ProjetoMVC.Repositories.Interfaces;
public interface IRepository<T> where T : Entidade
{
    IQueryable<T> Consultar();
    T? Buscar(int id);
    void Adicionar(T entidade);
    void Remover(T entidade);
    void Salvar();
}
