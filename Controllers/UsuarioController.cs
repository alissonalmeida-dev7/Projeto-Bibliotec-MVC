
using System.Security.Claims;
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

    //* Permite acessar as informações do ambiente da aplicação, como o caminho da pasta wwwroot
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

    //* Carrega os cursos cadastrados no banco de dados
    // *ViewBag -> utiliza tipagem dinâmica, permitindo criar e acessar as propiedades sem precisar realizar uma conversão explicita de tipo.
    private async Task CarregarCursos()
    {
        ViewBag.Cursos = await _context.Curso
            .OrderBy(c => c.Nome)
            .ToListAsync();
    }

    [HttpGet]
    public async Task<IActionResult> Cadastrar()
    {
        // *Carrega os cursos cadastrados
        await CarregarCursos();
        
        // *Retorna a view com uma viewmodel vazia
        // *Por boas práticas, é legal retornar a view model para garantir que o model seja inicializado
        // *Instanciando o objeto CadastrarUsuarioViewModel
        return View(new CadastrarUsuarioViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Cadastrar(CadastrarUsuarioViewModel model)
    {
        //! SE DER ERRADO
        if(model.TipoUsuario != "Aluno" && model.TipoUsuario != "Administrador")
        {
            ModelState.AddModelError("TipoUsuario", "Tipo de usuário invalido.");
        }

        bool emailExiste = await _context.Usuario.AnyAsync(u => u.Email == model.Email);

        if(emailExiste)
        {
            ModelState.AddModelError("Email", "Este e-mail já está cadastrado.");
        }

        //* Valida campos específicos de aluno
        if(model.TipoUsuario == "Aluno")
        {
            //* Valida se o campo está vazio ou se possui espaços em brancos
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

        //* Valida os campos especificos do Administrador
        if(model.TipoUsuario == "Administrador")
        {
            if(string.IsNullOrWhiteSpace(model.NIF))
            {
                ModelState.AddModelError("NIF", "Informe o NIF");
            }

            else
            {
                bool nifExiste = await _context.Administrador.AnyAsync(a => a.NIF == model.NIF);

                if(nifExiste)
                {
                    ModelState.AddModelError("NIF", "Este NIF já está cadastrado.");
                }
            }
        }

        //* Verifica a extenção da imagem
        if(model.Foto != null)
        {
            //* obtém a extemsão do arquivo e converte para letras minusculas
            var extensao = Path.GetExtension(model.Foto.FileName).ToLower();

            string[] extensoesPermitidas = {".jpg", ".jpeg", ".png", ".webp"};  

            //* Verifica se a entesão do arquivo está entre as permitidas
            //* Contains(extensao) -> verifica se determinado valor está  dentro do array e vai 
            if(!extensoesPermitidas.Contains(extensao))
            {
                ModelState.AddModelError("Foto", "Formato de imagem inválido.");
            }
        }

        //* Verifica se existem erros de validação
        if(!ModelState.IsValid)
        {
            //* Temos que carregar os cursos novamente, pois o viewbag não mantém os dados entre as requisições
            //* Para preencehr o select novamente, precisamos chamar CarregarCursos()
            await CarregarCursos();
            return View(model);
        }

        //! SE DER CERTO
        Usuario usuario = new Usuario
        {
            Nome = model.Nome,
            Email = model.Email,
            DataCadastro = DateTime.Now,
            Excluido = false
        };

        //* Gera o hash da senha
        usuario.Senha = _passwordHasher.HashPassword(usuario, model.Senha);

        if(model.Foto != null)
        {
            //* Define a pasta onde as fotos serão armazenadas.
            //* _enviroment.WebRootPath: Retorna o caminho físico da pasta wwwroot.
            //* Path.Combine(): Combina as partes do caminho, utilizando separadores do sistema operacional.
            //* "imgs", "usuarios": São as subpastas onde as imagens serão armazenadas.
            //* wwwroot/imgs/usuarios
            var pasta = Path.Combine(_environment.WebRootPath, "imgs", "usuarios");

            //* Cria a pasta caso ela não exista.
            Directory.CreateDirectory(pasta);

            //* Obtém a extensão da imagem (que já validamos antes).
            var extensao = Path.GetExtension(model.Foto.FileName).ToLower();

            //* "ex: 123456.png"
            var nomeArquivo = Guid.NewGuid().ToString() + extensao;

            //* Monta o caminho completo do arquivo
            //* wwwroot/imgs/usuarios/123456.png
            var caminho = Path.Combine(pasta, nomeArquivo);

            //* Salva a imagem
            //* FileStream(): Classe utilizada para realizar operações de leitura e escrita em arquivos.
            //* FileMode.Create: Cria um nvo arquivo ou sobrescreve um arquivo existente.
            using(var stream = new FileStream(caminho, FileMode.Create))
            {   
                //* CopyToAsync: Copia o conteúdo da foto que o usuário enviou (model.Foto) enviado para o arquivo.
                await model.Foto.CopyToAsync(stream);
            }

            //* Define o caminho da foto no banco de dados
            usuario.CaminhoFoto = "/imgs/usuarios/" + nomeArquivo;
        }

        //* Adiciona o usuario ao contexto
        _context.Usuario.Add(usuario);

        //* Cria o registro especifico do aluno
        if(model.TipoUsuario == "Aluno")
        {
            Aluno aluno = new Aluno
            {
                IdAlunoNavigation = usuario,
                Matricula = model.Matricula!,
                Celular = model.Celular,
                DataNascimento = model.DataNascimento!.Value,
                IdCurso = model.IdCurso!.Value,                    
                EmailVerificado = false
            };

            _context.Aluno.Add(aluno);
        }

        if(model.TipoUsuario == "Administrador")
        {
            Administrador administrador = new Administrador
            {
                IdAdministradorNavigation = usuario,
                NIF = model.NIF!,
                NivelAcesso = 1
            };
                
            _context.Administrador.Add(administrador);
        }

        // Salva o usuário e seu respectivo perfil (ADM ou Aluno)
        await _context.SaveChangesAsync();

        // Armazena uma mensagem temporária de sucesso
        // Podemos estilizar depois
        TempData["Sucesso"] = "Usuário cadastrado com sucesso";

        return RedirectToAction("Index");
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? busca, int? IdCurso, string? tipoUsuario, bool? excluido)
    {
        // Cria a consulta dos usuários e seus relacionamentos (JOIN)
        var consulta = _context.Usuario
            // Carrega os dados do aluno e do curso associado a ele
            // Include: carrega um relacionamento direto da entidade principal (Usuario) 
            .Include(u => u.Aluno) //? Include = Join do C#
                // ThenInclude: carrega um relacionamento direto da entidade incluida anteriormente (Aluno)
                .ThenInclude(a => a!.IdCursoNavigation) //? Quando a ligação é indireta usa o ThenIncude
            .Include(u => u.Administrador)
            // AsQueryable(): Permite construir a consulta antes de executá-la
            // Possibilita adicionar filtros, ordernações e outras condições antes da busca no banco de dados
            .AsQueryable();

        // Se existir alguma coisa na busca vai procurar por email, nome ou curso 
        if(!string.IsNullOrWhiteSpace(busca))
        {
            consulta = consulta.Where(u =>
                u.Nome.Contains(busca) ||
                u.Email.Contains(busca) ||
                (u.Aluno != null &&
                    u.Aluno.IdCursoNavigation.Nome.Contains(busca))
            );
        }

        // Filtra pelo curso selecionado
        if(IdCurso.HasValue)
        {
            consulta = consulta.Where(u => 
                u.Aluno != null &&
                u.Aluno.IdCurso == IdCurso.Value
            );
        }

        // Filtra pelo tipo de usuário
        if(tipoUsuario == "Aluno")
        {
            consulta = consulta.Where(u => u.Aluno != null);
        }

        else if(tipoUsuario == "Administrador")
        {
            consulta = consulta.Where(u => u.Administrador != null);
        }

        // Filtra pelo status do usuário
        if(excluido.HasValue)
        {
            consulta = consulta.Where(u => u.Excluido == excluido.Value);
        }
        
        // Carrega os cursos disponiveis para o filtro
        await CarregarCursos();

        // Mantém os valores preenchidos nos campos de busca e filtros
        ViewBag.Busca = busca;
        ViewBag.IdCurso = IdCurso;
        ViewBag.TipoUsuario = tipoUsuario;
        ViewBag.Excluido = excluido;
        
        // Executa a consulta e ordena os usuarios pelo nome
        var usuarios = await consulta
            .OrderBy(u => u.Nome)
            .ToListAsync();

        // Retorna a visualização da index(listagem de usuários), com os usuários encontrados (com filtro ou não).
        return View(usuarios); 
    }

    [HttpPost]
    public async Task<IActionResult> Excluir(int id)
    {
        // 
        var idUsuarioLogado = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if(idUsuarioLogado == id.ToString())
        {
            TempData["Erro"] = "Você não pode excluir sua própia conta";
            return RedirectToAction("Index");
        }

        // Busca o usuário pelo ID
        var usuario = await _context.Usuario.FirstOrDefaultAsync(u => u.IdUsuario == id);

        // Verifica se o usuário existe
        if(usuario == null)
        {
            return NotFound();
        }
        
        // Realiza a exclusão lógica do usuário
        usuario.Excluido = true;

        // Salva a alteração no banco de dados
        await _context.SaveChangesAsync();

        // Define mensagem de sucesso
        TempData["Sucesso"] = "Usuário excluido com sucesso";

        // Redireciona para a listagem de usuários (atualizada)
        return RedirectToAction("Index");
    }

    // Carrega o formulario de edicção do usuário
    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var usuario = await _context.Usuario
            .Include(u => u.Aluno)
            .Include(u => u.Administrador)
            .FirstOrDefaultAsync(u => u.IdUsuario == id);
        
        if(usuario == null)
        {
            return NotFound();
        }

        // Carrega os cursos disponiveis
        await CarregarCursos();

        var model = new EditarUsuarioViewModel
        {
            IdUsuario = usuario.IdUsuario,
            Nome = usuario.Nome,
            Email = usuario.Email,
            CaminhoFoto = usuario.CaminhoFoto,

            TipoUsuario = usuario.Administrador != null
                ? "Administrador"
                : "Aluno",

            Celular = usuario.Aluno?.Celular,
            DataNascimento = usuario.Aluno?.DataNascimento,
            Matricula = usuario.Aluno?.Matricula,
            IdCurso = usuario.Aluno?.IdCurso,
            NIF = usuario.Administrador?.NIF
        };

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Editar(EditarUsuarioViewModel model)
    {
        var usuario = await _context.Usuario
            .Include(u => u.Aluno)
            .Include(u => u.Administrador)
            .FirstOrDefaultAsync(u => u.IdUsuario == model.IdUsuario);
        
        if(usuario == null)
        {
            return NotFound();
        }

        model.TipoUsuario = usuario.Administrador != null
            ? "Administrador"
            : "Aluno";

        // Mantém o caminho da foto atual
        model.CaminhoFoto = usuario.CaminhoFoto;

        // VErifica se o e-mail pertence a outro usuario
        bool emailExiste = await _context.Usuario
            .AnyAsync(u => 
                u.Email == model.Email &&
                u.IdUsuario != model.IdUsuario
            );

        if(emailExiste)
        {
            ModelState.AddModelError("Email", "Este e-mail já está cadastrado");
        }

        if(usuario.Aluno != null)
        {
            if(string.IsNullOrWhiteSpace(model.Matricula))
            {
                ModelState.AddModelError("Matricula", "Informe a matricula");
            }

            else
            {
                bool matriculaExiste = await _context.Aluno
                    .AnyAsync(a =>
                        a.Matricula == model.Matricula &&
                        a.IdAluno != model.IdUsuario
                    );

                if(matriculaExiste)
                {
                    ModelState.AddModelError("Matricula", "Esta matricula já está cadastrada.");
                }
            }

            if(!model.DataNascimento.HasValue)
            {
                ModelState.AddModelError("DataNascimento", "Data de nascimento inválida.");
            }
            
            else if(model.DataNascimento.Value >= DateOnly.FromDateTime(DateTime.Now))
            {
                ModelState.AddModelError("DataNascimento", "Data de nascimento inválida.");
            }

            bool cursoExiste = await _context.Curso.AnyAsync(c => c.IdCurso == model.IdCurso);

            if(!cursoExiste)
            {
                ModelState.AddModelError("IdCurso", "Selecione um curso válido.");
            }
        }

        if(usuario.Administrador != null)
        {
            if(string.IsNullOrWhiteSpace(model.NIF))
            {
                ModelState.AddModelError("NIF", "Informe o NIF.");
            }

            else
            {
                bool nifExiste = await _context.Administrador
                    .AnyAsync(a =>
                        a.NIF == model.NIF &&
                        a.IdAdministrador != model.IdUsuario 
                    );

                if(nifExiste)
                {
                    ModelState.AddModelError("NIF", "Este NIF já está cadastrado.");
                }
            }
        }

        if(model.Foto != null)
        {
            var extensao = Path.GetExtension(model.Foto.FileName).ToLower();

            string[] extensoesPermitidas = {".jpg", ".jpeg", ".png", ".webp"};  

            if(!extensoesPermitidas.Contains(extensao))
            {
                ModelState.AddModelError("Foto", "Formato de imagem inválido.");
            }
        }

        if(!ModelState.IsValid)
        {
            await CarregarCursos();
            return View(model);
        }

        // Atualiza os dados do usuario
        usuario.Nome = model.Nome;
        usuario.Email = model.Email;

        if(!string.IsNullOrWhiteSpace(model.Senha))
        {
            usuario.Senha = _passwordHasher.HashPassword(usuario, model.Senha);
        }

        if(usuario.Aluno != null)
        {
            usuario.Aluno.Celular = model.Celular;
            usuario.Aluno.DataNascimento = model.DataNascimento!.Value;
            usuario.Aluno.Matricula = model.Matricula!;
            usuario.Aluno.IdCurso = model.IdCurso!.Value;
        }

        if(usuario.Administrador != null)
        {
            usuario.Administrador.NIF = model.NIF!;
        }

        if(model.Foto != null)
        {
            var pasta = Path.Combine(_environment.WebRootPath, "imgs", "usuarios");

            Directory.CreateDirectory(pasta);

            var extensao = Path.GetExtension(model.Foto.FileName).ToLower();

            var nomeArquivo = Guid.NewGuid().ToString() + extensao;

            var caminho = Path.Combine(pasta, nomeArquivo);

            using(var stream = new FileStream(caminho, FileMode.Create))
            {   
                await model.Foto.CopyToAsync(stream);
            }

            usuario.CaminhoFoto = "/imgs/usuarios/" + nomeArquivo;
        }

        // Salva alterações no banco de dados
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Usuário atualizado com sucesso";

        return RedirectToAction("Index");
    }
}