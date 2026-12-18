namespace BancoAula.Api.Dtos;

public class PagamentoFaturaResposta
{
    public int CartaoId { get; set; }
    public int Mes { get; set; }
    public int Ano { get; set; }
    public decimal ValorPago { get; set; }
    public int ComprasPagas { get; set; }
    public decimal LimiteDisponivel { get; set; }
    public decimal SaldoConta { get; set; }
}
