using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using ProjetoMVC.Models;
using ProjetoMVC.Services.Interfaces;
namespace ProjetoMVC.Controllers;
public class ProdutosController : Controller
{
    private readonly ICadastroService<Produto> _service;
    private readonly ICadastroService<Categoria> _categorias;
    public ProdutosController(ICadastroService<Produto> service, ICadastroService<Categoria> categorias) { _service = service; _categorias = categorias; }
    private void Preparar(int selecionado = 0) { ViewBag.Categorias = new SelectList(_categorias.Listar(), "Id", "Nome", selecionado); }
    public IActionResult Index() => View(_service.Listar());
    public IActionResult Details(int id) { var entidade = _service.Buscar(id); return entidade == null ? NotFound() : View(entidade); }
    public IActionResult Create() { Preparar(); return View(new Produto()); }
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Create([Bind("Nome,Preco,CategoriaId")] Produto entidade)
    {
        if (ModelState.IsValid)
        {
            try { _service.Criar(entidade); return RedirectToAction(nameof(Index)); }
            catch (Exception ex) when (ex is InvalidOperationException or ValidationException) { ModelState.AddModelError("", ex.Message); }
        }
        Preparar(entidade.CategoriaId); return View(entidade);
    }
    public IActionResult Edit(int id)
    {
        var entidade = _service.Buscar(id);
        if (entidade == null) return NotFound();
        Preparar(entidade.CategoriaId); return View(entidade);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Edit(int id, [Bind("Nome,Preco,CategoriaId")] Produto entidade)
    {
        entidade.Id = id;
        if (ModelState.IsValid)
        {
            try { _service.Editar(id, entidade); return RedirectToAction(nameof(Index)); }
            catch (Exception ex) when (ex is InvalidOperationException or ValidationException) { ModelState.AddModelError("", ex.Message); }
        }
        Preparar(entidade.CategoriaId); return View(entidade);
    }
    public IActionResult Delete(int id) { var entidade = _service.Buscar(id); return entidade == null ? NotFound() : View(entidade); }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        try { _service.Excluir(id); return RedirectToAction(nameof(Index)); }
        catch (InvalidOperationException ex) { ModelState.AddModelError("", ex.Message); return View("Delete", _service.Buscar(id)); }
    }
}
