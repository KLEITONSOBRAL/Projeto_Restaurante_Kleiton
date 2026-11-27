using ProjetoMVC.Data;
using ProjetoMVC.Models;
using ProjetoMVC.Repositories.Interfaces;
namespace ProjetoMVC.Repositories;
public class Repository<T> : IRepository<T> where T : Entidade
{
    private readonly ApplicationDbContext _context;
    public Repository(ApplicationDbContext context) { _context = context; }
    public IQueryable<T> Consultar() => _context.Set<T>();
    public T? Buscar(int id) => _context.Set<T>().Find(id);
    public void Adicionar(T entidade) => _context.Set<T>().Add(entidade);
    public void Remover(T entidade) => _context.Set<T>().Remove(entidade);
    public void Salvar() => _context.SaveChanges();
}
