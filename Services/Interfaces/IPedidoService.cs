using ProjetoMVC.Models;
namespace ProjetoMVC.Services.Interfaces;
public interface IPedidoService
{
    List<Pedido> Listar();
    Pedido? Buscar(int id);
    void Criar(int clienteId);
    void Editar(int id, int clienteId);
    void Excluir(int id);
    void AdicionarItem(int pedidoId, int produtoId, int quantidade);
    void EditarItem(int pedidoId, int itemId, int produtoId, int quantidade);
    void RemoverItem(int pedidoId, int itemId);
}
