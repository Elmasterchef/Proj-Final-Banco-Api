using System.ComponentModel.DataAnnotations;

namespace BancoAula.Api.Dtos;

public class TransferenciaRequisicao
{
    [Range(1, int.MaxValue, ErrorMessage = "Informe a conta de origem.")]
    public int ContaOrigemId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Informe a conta de destino.")]
    public int ContaDestinoId { get; set; }

    [Range(0.01, 1000000, ErrorMessage = "O valor deve ser maior que zero e no máximo R$ 1.000.000,00.")]
    public decimal Valor { get; set; }
}
