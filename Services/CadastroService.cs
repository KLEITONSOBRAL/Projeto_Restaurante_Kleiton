using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using ProjetoMVC.Models;
using ProjetoMVC.Repositories.Interfaces;
using ProjetoMVC.Services.Interfaces;
namespace ProjetoMVC.Services;
public class CadastroService<T> : ICadastroService<T> where T : Entidade
{
    private readonly IRepository<T> _repository;
    private readonly IRepository<Categoria> _categorias;
    private readonly IRepository<Produto> _produtos;
    private readonly IRepository<Pedido> _pedidos;
    private readonly IRepository<ItemPedido> _itens;
    public CadastroService(IRepository<T> repository, IRepository<Categoria> categorias, IRepository<Produto> produtos, IRepository<Pedido> pedidos, IRepository<ItemPedido> itens)
    {
        _repository = repository; _categorias = categorias; _produtos = produtos; _pedidos = pedidos; _itens = itens;
    }
    private IQueryable<T> Consulta() => typeof(T) == typeof(Produto) ? _repository.Consultar().Include("Categoria") : _repository.Consultar();
    public List<T> Listar() => Consulta().OrderBy(x => x.Id).ToList();
    public T? Buscar(int id) => Consulta().FirstOrDefault(x => x.Id == id);
    private void Validar(T entidade)
    {
        Validator.ValidateObject(entidade, new ValidationContext(entidade), true);
        if (entidade is Produto produto)
        {
            if (produto.Preco <= 0 || decimal.Round(produto.Preco, 2) != produto.Preco) throw new InvalidOperationException("Informe um preço positivo com até duas casas decimais.");
            if (_categorias.Buscar(produto.CategoriaId) == null) throw new InvalidOperationException("Categoria inexistente.");
        }
    }
    public void Criar(T entidade)
    {
        Validar(entidade);
        entidade.Id = 0;
        _repository.Adicionar(entidade);
        _repository.Salvar();
    }
    public void Editar(int id, T entidade)
    {
        Validar(entidade);
        var atual = _repository.Buscar(id) ?? throw new InvalidOperationException("Registro não encontrado.");
        if (atual is Produto p && entidade is Produto novoP) { p.Nome = novoP.Nome; p.Preco = novoP.Preco; p.CategoriaId = novoP.CategoriaId; }
        if (atual is Categoria c && entidade is Categoria novoC) c.Nome = novoC.Nome;
        if (atual is Cliente cl && entidade is Cliente novoCl) { cl.Nome = novoCl.Nome; cl.Telefone = novoCl.Telefone; }
        _repository.Salvar();
    }
    public void Excluir(int id)
    {
        var entidade = _repository.Buscar(id) ?? throw new InvalidOperationException("Registro não encontrado.");
        if (entidade is Categoria && _produtos.Consultar().Any(p => p.CategoriaId == id)) throw new InvalidOperationException("A categoria possui produtos cadastrados.");
        if (entidade is Cliente && _pedidos.Consultar().Any(p => p.ClienteId == id)) throw new InvalidOperationException("O cliente possui pedidos registrados.");
        if (entidade is Produto && _itens.Consultar().Any(i => i.ProdutoId == id)) throw new InvalidOperationException("O produto está vinculado a um pedido.");
        _repository.Remover(entidade);
        _repository.Salvar();
    }
}
