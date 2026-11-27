using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using ProjetoMVC.Models;
using ProjetoMVC.Services.Interfaces;
namespace ProjetoMVC.Controllers;
public class ClientesController : Controller
{
    private readonly ICadastroService<Cliente> _service;
    public ClientesController(ICadastroService<Cliente> service) { _service = service; }
    private void Preparar(int selecionado = 0) { }
    public IActionResult Index() => View(_service.Listar());
    public IActionResult Details(int id) { var entidade = _service.Buscar(id); return entidade == null ? NotFound() : View(entidade); }
    public IActionResult Create() { Preparar(); return View(new Cliente()); }
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Create([Bind("Nome,Telefone")] Cliente entidade)
    {
        if (ModelState.IsValid)
        {
            try { _service.Criar(entidade); return RedirectToAction(nameof(Index)); }
            catch (Exception ex) when (ex is InvalidOperationException or ValidationException) { ModelState.AddModelError("", ex.Message); }
        }
        Preparar(0); return View(entidade);
    }
    public IActionResult Edit(int id)
    {
        var entidade = _service.Buscar(id);
        if (entidade == null) return NotFound();
        Preparar(0); return View(entidade);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Edit(int id, [Bind("Nome,Telefone")] Cliente entidade)
    {
        entidade.Id = id;
        if (ModelState.IsValid)
        {
            try { _service.Editar(id, entidade); return RedirectToAction(nameof(Index)); }
            catch (Exception ex) when (ex is InvalidOperationException or ValidationException) { ModelState.AddModelError("", ex.Message); }
        }
        Preparar(0); return View(entidade);
    }
    public IActionResult Delete(int id) { var entidade = _service.Buscar(id); return entidade == null ? NotFound() : View(entidade); }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        try { _service.Excluir(id); return RedirectToAction(nameof(Index)); }
        catch (InvalidOperationException ex) { ModelState.AddModelError("", ex.Message); return View("Delete", _service.Buscar(id)); }
    }
}
