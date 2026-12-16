using BancoAula.Api.Modelos.Enumeradores;

namespace BancoAula.Api.Dtos;

public class PagamentoParcelaResposta
{
    public int EmprestimoId { get; set; }
    public int NumeroParcela { get; set; }
    public decimal ValorPago { get; set; }
    public DateTime DataPagamento { get; set; }
    public int ParcelasRestantes { get; set; }
    public StatusEmprestimo StatusEmprestimo { get; set; }
    public decimal SaldoConta { get; set; }
}