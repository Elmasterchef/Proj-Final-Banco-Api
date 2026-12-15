using System.ComponentModel.DataAnnotations;

namespace BancoAula.Api.Dtos;

// dados que o cliente da API envia para criar ou alterar uma agência
public class AgenciaRequisicao
{
    [Required(ErrorMessage = "O nome da agência é obrigatório.")]
    [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "A cidade é obrigatória.")]
    [StringLength(60, ErrorMessage = "A cidade deve ter no máximo 60 caracteres.")]
    public string Cidade { get; set; } = string.Empty;
}
