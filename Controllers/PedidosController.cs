using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProjetoMVC.Models;
using ProjetoMVC.Services.Interfaces;
namespace ProjetoMVC.Controllers;
public class PedidosController : Controller
{
    private readonly IPedidoService _service;
    private readonly ICadastroService<Cliente> _clientes;
    private readonly ICadastroService<Produto> _produtos;
    public PedidosController(IPedidoService service, ICadastroService<Cliente> clientes, ICadastroService<Produto> produtos)
    { _service = service; _clientes = clientes; _produtos = produtos; }
    private void Preparar(int clienteId = 0) { ViewBag.Clientes = new SelectList(_clientes.Listar(), "Id", "Nome", clienteId); }
    public IActionResult Index() => View(_service.Listar());
    public IActionResult Details(int id)
    {
        var pedido = _service.Buscar(id);
        if (pedido == null) return NotFound();
        ViewBag.Produtos = new SelectList(_produtos.Listar(), "Id", "Nome");
        return View(pedido);
    }
    public IActionResult Create() { Preparar(); return View(new Pedido()); }
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Create([Bind("ClienteId")] Pedido pedido)
    {
        if (ModelState.IsValid)
        {
            try { _service.Criar(pedido.ClienteId); return RedirectToAction(nameof(Index)); }
            catch (InvalidOperationException ex) { ModelState.AddModelError("", ex.Message); }
        }
        Preparar(pedido.ClienteId); return View(pedido);
    }
    public IActionResult Edit(int id)
    {
        var pedido = _service.Buscar(id);
        if (pedido == null) return NotFound();
        Preparar(pedido.ClienteId); return View(pedido);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Edit(int id, [Bind("ClienteId")] Pedido pedido)
    {
        pedido.Id = id;
        if (ModelState.IsValid)
        {
            try { _service.Editar(id, pedido.ClienteId); return RedirectToAction(nameof(Index)); }
            catch (InvalidOperationException ex) { ModelState.AddModelError("", ex.Message); }
        }
        Preparar(pedido.ClienteId); return View(pedido);
    }
    public IActionResult Delete(int id) { var pedido = _service.Buscar(id); return pedido == null ? NotFound() : View(pedido); }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id) { _service.Excluir(id); return RedirectToAction(nameof(Index)); }
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult AdicionarItem(int id, [Bind("ProdutoId,Quantidade")] ItemPedido item)
    {
        if (!ModelState.IsValid) TempData["Erro"] = "Selecione um produto e uma quantidade válida.";
        else { try { _service.AdicionarItem(id, item.ProdutoId, item.Quantidade); } catch (InvalidOperationException ex) { TempData["Erro"] = ex.Message; } }
        return RedirectToAction(nameof(Details), new { id });
    }
    public IActionResult EditarItem(int id, int itemId)
    {
        var item = _service.Buscar(id)?.Itens.FirstOrDefault(i => i.Id == itemId);
        if (item == null) return NotFound();
        ViewBag.Produtos = new SelectList(_produtos.Listar(), "Id", "Nome", item.ProdutoId);
        return View(item);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult EditarItem(int id, int itemId, [Bind("ProdutoId,Quantidade")] ItemPedido item)
    {
        item.Id = itemId; item.PedidoId = id;
        if (ModelState.IsValid)
        {
            try { _service.EditarItem(id, itemId, item.ProdutoId, item.Quantidade); return RedirectToAction(nameof(Details), new { id }); }
            catch (InvalidOperationException ex) { ModelState.AddModelError("", ex.Message); }
        }
        ViewBag.Produtos = new SelectList(_produtos.Listar(), "Id", "Nome", item.ProdutoId); return View(item);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult RemoverItem(int id, int itemId)
    {
        try { _service.RemoverItem(id, itemId); } catch (InvalidOperationException ex) { TempData["Erro"] = ex.Message; }
        return RedirectToAction(nameof(Details), new { id });
    }
}
