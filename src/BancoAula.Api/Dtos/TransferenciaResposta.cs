namespace BancoAula.Api.Dtos;

// mostra os saldos das duas contas depois da transferência
public class TransferenciaResposta
{
    public int ContaOrigemId { get; set; }
    public int ContaDestinoId { get; set; }
    public decimal Valor { get; set; }
    public DateTime DataHora { get; set; }
    public decimal SaldoOrigem { get; set; }
    public decimal SaldoDestino { get; set; }
}
