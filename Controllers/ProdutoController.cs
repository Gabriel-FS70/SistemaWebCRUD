using Microsoft.AspNetCore.Mvc;
using SistemaWebCRUD.Models;
using SistemaWebCRUD.Data;

namespace SistemaWebCRUD.Controllers;

public class ProdutoController : Controller
{
    private ProdutoDAO _produtoDAO = new ProdutoDAO();

    public IActionResult Index()
    {
        var listaDeProdutos = _produtoDAO.ListarTodos();
        return View(listaDeProdutos);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Produto produto)
    {
        produto.ValorTotal = produto.Preco * produto.Quantidade;

        _produtoDAO.Salvar(produto);
        return RedirectToAction("Index");
    }

    public IActionResult Edit(int id)
    {
        Produto produto = _produtoDAO.BuscarPorId(id);
        if (produto == null)
        {
            return RedirectToAction("Index");
        }
        return View(produto);
    }

    [HttpPost]
    public IActionResult Edit(Produto produto)
    {
        produto.ValorTotal = produto.Preco * produto.Quantidade;

        _produtoDAO.Atualizar(produto);
        return RedirectToAction("Index");
    }

    public IActionResult Delete(int id)
    {
        _produtoDAO.Excluir(id);
        return RedirectToAction("Index");
    }
}