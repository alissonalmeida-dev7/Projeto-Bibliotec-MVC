using System.ComponentModel.DataAnnotations;

namespace Projeto_Bibliotec_MVC.ViewModels;

public class CadastrarUsuarioViewModel
{
    [Required(ErrorMessage = "Informe o nome completo.")]
    [StringLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Selecione o tipo de usuário.")]
    public string TipoUsuario { get; set; } = string.Empty;

    [StringLength(20)]
    public string? Celular { get; set; }

    public DateOnly? DataNascimento { get; set; }

    public int? IdCurso { get; set; }

    [StringLength(20)]
    public string? Matricula { get; set; }

    [StringLength(20)]
    public string? NIF { get; set; }

    public IFormFile? Foto { get; set; }

    [Required(ErrorMessage = "Informe a senha.")]
    [MinLength(6, ErrorMessage = "A senha deve possuir pelo menos 6 caracteres.")]
    public string Senha { get; set; } = string.Empty;
}