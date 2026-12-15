using System.ComponentModel.DataAnnotations;

namespace BancoAula.Api.Dtos;

// corpo usado no depósito e no saque
public class ValorRequisicao
{
    [Range(0.01, 1000000, ErrorMessage = "O valor deve ser maior que zero e no máximo R$ 1.000.000,00.")]
    public decimal Valor { get; set; }
}
