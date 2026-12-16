using BancoAula.Api.Modelos.Entidades;
using BancoAula.Api.Modelos.Enumeradores;

namespace BancoAula.Api.Dtos;

// retorno de depósito e saque: a transação gerada e o saldo da conta depois da operação
public class OperacaoResposta
{
    public int TransacaoId { get; set; }
    public int ContaId { get; set; }
    public TipoTransacao Tipo { get; set; }
    public decimal Valor { get; set; }
    public DateTime DataHora { get; set; }
    public decimal SaldoAtual { get; set; }

    public static OperacaoResposta De(Transacao transacao, Conta conta)
    {
        return new OperacaoResposta
        {
            TransacaoId = transacao.Id,
            ContaId = conta.Id,
            Tipo = transacao.Tipo,
            Valor = transacao.Valor,
            DataHora = transacao.DataHora,
            SaldoAtual = conta.Saldo
        };
    }
}
