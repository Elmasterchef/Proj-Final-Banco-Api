using BancoAula.Api.Modelos.Entidades;
using BancoAula.Api.Modelos.Enumeradores;

namespace BancoAula.Api.Dtos;

public class ParcelaResposta
{
    public int Numero { get; set; }
    public decimal Valor { get; set; }
    public DateTime DataVencimento { get; set; }
    public StatusParcela Status { get; set; }
    public DateTime? DataPagamento { get; set; }

    public static ParcelaResposta De(Parcela parcela)
    {
        return new ParcelaResposta
        {
            Numero = parcela.Numero,
            Valor = parcela.Valor,
            DataVencimento = parcela.DataVencimento,
            Status = parcela.Status,
            DataPagamento = parcela.DataPagamento
        };
    }
}