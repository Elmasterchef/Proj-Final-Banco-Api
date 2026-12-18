using System.ComponentModel.DataAnnotations;

namespace BancoAula.Api.Dtos;

public class CompraRequisicao
{
    [Required(ErrorMessage = "A descrição da compra é obrigatória.")]
    [StringLength(200, ErrorMessage = "A descrição deve ter no máximo 200 caracteres.")]
    public string Descricao { get; set; } = string.Empty;

    [Range(0.01, 1000000, ErrorMessage = "O valor deve ser maior que zero e no máximo R$ 1.000.000,00.")]
    public decimal Valor { get; set; }
}
