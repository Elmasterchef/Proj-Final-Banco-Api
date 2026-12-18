using System.ComponentModel.DataAnnotations;

namespace BancoAula.Api.Dtos;

public class ClienteRequisicao
{
    [Required(ErrorMessage = "O nome do cliente é obrigatório.")]
    [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "O CPF é obrigatório.")]
    [RegularExpression(@"^\d{11}$", ErrorMessage = "O CPF deve ter 11 dígitos, somente números.")]
    public string Cpf { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "E-mail em formato inválido.")]
    [StringLength(100, ErrorMessage = "O e-mail deve ter no máximo 100 caracteres.")]
    public string? Email { get; set; }

    [StringLength(60, ErrorMessage = "A cidade deve ter no máximo 60 caracteres.")]
    public string? Cidade { get; set; }
}
