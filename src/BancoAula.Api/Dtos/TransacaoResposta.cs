using BancoAula.Api.Modelos.Entidades;
using BancoAula.Api.Modelos.Enumeradores;

namespace BancoAula.Api.Dtos;

// uma linha do extrato
public class TransacaoResposta
{
    public int Id { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public TipoTransacao Tipo { get; set; }
    public decimal Valor { get; set; }
    public DateTime DataHora { get; set; }

    public static TransacaoResposta De(Transacao transacao)
    {
        return new TransacaoResposta
        {
            Id = transacao.Id,
            Descricao = transacao.Descricao,
            Tipo = transacao.Tipo,
            Valor = transacao.Valor,
            DataHora = transacao.DataHora
        };
    }
}
