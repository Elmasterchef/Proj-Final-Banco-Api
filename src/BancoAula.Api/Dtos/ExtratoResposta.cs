namespace BancoAula.Api.Dtos;

public class ExtratoResposta
{
    public int ContaId { get; set; }
    public string Numero { get; set; } = string.Empty;

    // saldo de agora, mesmo quando a lista de transações vem filtrada
    public decimal SaldoAtual { get; set; }

    public List<TransacaoResposta> Transacoes { get; set; } = new();
}
