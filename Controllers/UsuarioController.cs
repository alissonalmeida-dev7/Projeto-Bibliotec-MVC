
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto_Bibliotec_MVC.Data;
using Projeto_Bibliotec_MVC.Models;
using Projeto_Bibliotec_MVC.ViewModels;

namespace Projeto_Bibliotec_MVC.Controllers;

[Authorize (Roles = "Administrador")]
public class UsuarioController : Controller
{
    private readonly AppDbContext _context; 

    // Permite acessar as informações do ambiente da aplicação, como o caminho da pasta wwwroot
    private readonly IWebHostEnvironment _environment;
    private readonly IPasswordHasher<Usuario> _passwordHasher;

    public UsuarioController(AppDbContext context,
    IWebHostEnvironment environment,
    IPasswordHasher<Usuario> passwordHasher)
    {
        _context = context;
        _environment = environment;
        _passwordHasher = passwordHasher;
    }

    // Carrega os cursos cadastrados no banco de dados
    // ViewBag -> utiliza tipagem dinâmica, permitindo criar e acessar as propiedades sem precisar realizar uma conversão explicita de tipo.
    private async Task CarregarCursos()
    {
        ViewBag.Cursos = await _context.Curso
            .OrderBy(c => c.Nome)
            .ToListAsync();
    }

    [HttpGet]
    public async Task<IActionResult> Cadastrar()
    {
        // carrega os cursos cadastrados
        await CarregarCursos();
        
        // retorna a view com uma viewmodel vazia
        // por boas práticas, é legal retornar a view model para garantir que o model seja inicializado
        // instanciando o objeto CadastrarUsuarioViewModel
        return View(new CadastrarUsuarioViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Cadastrar(CadastrarUsuarioViewModel model)
    {
        if(model.TipoUsuario != "Aluno" && model.TipoUsuario != "Administrador")
        {
            ModelState.AddModelError("TipoUsuario", "Tipo de usuário invalido.");
        }

        bool emailExiste = await _context.Usuario.AnyAsync(u => u.Email == model.Email);

        if(emailExiste)
        {
            ModelState.AddModelError("Email", "Este e-mail já está cadastrado.");
        }

        // valida campos específicos de aluno
        if(model.TipoUsuario == "Aluno")
        {
            // valida se o campo está vazio ou se possui espaços em brancos
            if(string.IsNullOrWhiteSpace(model.Matricula))
            {
                ModelState.AddModelError("Matricula", "Informe a matricula.");
            }

            else
            {
                bool matriculaExiste = await _context.Aluno.AnyAsync(a => a.Matricula == model.Matricula);

                if(matriculaExiste)
                {
                    ModelState.AddModelError("Matricula", "Esta matricula ja está cadastrada.");
                }
            }

            if(!model.DataNascimento.HasValue)
            {
                ModelState.AddModelError("DataNascimento", "Informa a data de nascimento.");
            }

            else if(model.DataNascimento.Value >= DateOnly.FromDateTime(DateTime.Today))
            {
                ModelState.AddModelError("DataNascimento", "Data de nascimento inválida.");
            }

            bool cursoExiste = await _context.Curso.AnyAsync(c => c.IdCurso == model.IdCurso);

            if(!cursoExiste)
            {
                ModelState.AddModelError("IdCurso", "Selecione um curso válido.");
            }
        }
    }
}