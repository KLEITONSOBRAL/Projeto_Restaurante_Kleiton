using Microsoft.EntityFrameworkCore;
using ProjetoMVC.Models;
using ProjetoMVC.Repositories.Interfaces;
using ProjetoMVC.Services.Interfaces;
namespace ProjetoMVC.Services;
public class PedidoService : IPedidoService
{
    private readonly IRepository<Pedido> _pedidos;
    private readonly IRepository<Cliente> _clientes;
    private readonly IRepository<Produto> _produtos;
    private readonly IRepository<ItemPedido> _itens;
    public PedidoService(IRepository<Pedido> pedidos, IRepository<Cliente> clientes, IRepository<Produto> produtos, IRepository<ItemPedido> itens)
    {
        _pedidos = pedidos; _clientes = clientes; _produtos = produtos; _itens = itens;
    }
    private IQueryable<Pedido> Consulta() => _pedidos.Consultar().Include(p => p.Cliente).Include(p => p.Itens).ThenInclude(i => i.Produto);
    public List<Pedido> Listar() => Consulta().OrderByDescending(p => p.Id).ToList();
    public Pedido? Buscar(int id) => Consulta().FirstOrDefault(p => p.Id == id);
    private Pedido Obter(int id) => Buscar(id) ?? throw new InvalidOperationException("Pedido não encontrado.");
    private void ValidarCliente(int id)
    {
        if (_clientes.Buscar(id) == null) throw new InvalidOperationException("Cliente inexistente.");
    }
    private Produto ValidarItem(int produtoId, int quantidade)
    {
        if (quantidade < 1 || quantidade > 10000) throw new InvalidOperationException("Quantidade inválida.");
        return _produtos.Buscar(produtoId) ?? throw new InvalidOperationException("Produto inexistente.");
    }
    private void AtualizarTotal(Pedido pedido)
    {
        pedido.Total = pedido.Itens.Sum(i => i.PrecoUnitario * i.Quantidade);
        _pedidos.Salvar();
    }
    public void Criar(int clienteId)
    {
        ValidarCliente(clienteId);
        _pedidos.Adicionar(new Pedido { ClienteId = clienteId, Data = DateTime.Now });
        _pedidos.Salvar();
    }
    public void Editar(int id, int clienteId)
    {
        ValidarCliente(clienteId);
        Obter(id).ClienteId = clienteId;
        _pedidos.Salvar();
    }
    public void Excluir(int id)
    {
        _pedidos.Remover(Obter(id));
        _pedidos.Salvar();
    }
    public void AdicionarItem(int pedidoId, int produtoId, int quantidade)
    {
        var pedido = Obter(pedidoId);
        var produto = ValidarItem(produtoId, quantidade);
        pedido.Itens.Add(new ItemPedido { PedidoId = pedidoId, ProdutoId = produtoId, Quantidade = quantidade, PrecoUnitario = produto.Preco });
        AtualizarTotal(pedido);
    }
    public void EditarItem(int pedidoId, int itemId, int produtoId, int quantidade)
    {
        var pedido = Obter(pedidoId);
        var item = pedido.Itens.FirstOrDefault(i => i.Id == itemId) ?? throw new InvalidOperationException("Item não encontrado.");
        var produto = ValidarItem(produtoId, quantidade);
        if (item.ProdutoId != produtoId) item.PrecoUnitario = produto.Preco;
        item.ProdutoId = produtoId;
        item.Quantidade = quantidade;
        AtualizarTotal(pedido);
    }
    public void RemoverItem(int pedidoId, int itemId)
    {
        var pedido = Obter(pedidoId);
        var item = pedido.Itens.FirstOrDefault(i => i.Id == itemId) ?? throw new InvalidOperationException("Item não encontrado.");
        pedido.Itens.Remove(item);
        _itens.Remover(item);
        AtualizarTotal(pedido);
    }
}
