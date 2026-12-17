using System.ComponentModel.DataAnnotations;

namespace BancoAula.Api.Dtos;

public class EmitirCartaoRequisicao
{
    [Range(1, int.MaxValue, ErrorMessage = "Informe a conta do cartão.")]
    public int ContaId { get; set; }

    [Required(ErrorMessage = "O nome impresso é obrigatório.")]
    [StringLength(60, ErrorMessage = "O nome impresso deve ter no máximo 60 caracteres.")]
    public string NomeImpresso { get; set; } = string.Empty;

    // a faixa de R$ 500 a R$ 20.000 é validada no CartaoServico
    public decimal Limite { get; set; }
}
