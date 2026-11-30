using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto_Bibliotec_MVC.Data;
using Projeto_Bibliotec_MVC.Models;

namespace Projeto_Bibliotec_MVC.Controllers;

[Authorize(Roles = "Administrador, Aluno")]
public class LivroController : Controller
{
    private readonly AppDbContext _context;

    public LivroController(AppDbContext context)
    {
        _context = context;
    }

    // Lista os livros cadastrados no banco de dados.
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        List<Livro> livros = await _context.Livro
            // Quando temos navigation -> retornamos um objeto completo daquela classe
            // Ex: IdAutorNavigation -> retorna objeto de Autor (nome, id, nacionalidade)
            .Include(l => l.IdAutorNavigation)
            .Include(l => l.IdStatusNavigation)
            .Include(l => l.IdCategoria)
            .OrderBy(l => l.Titulo)
            .ToListAsync();
        
        if(User.IsInRole("Administrador"))
        {
            // Retorna a view de listagem de livros para ADM enviando as informações do livro
            return View("ListagemAdministrador", livros);
        }

        // Retorna a view de listagem de aluno enviando a lista de livros
        return View("ListagemAluno", livros);
    }
}