using BancoAula.Api.Modelos.Entidades;

namespace BancoAula.Api.Dtos;

public class CompraResposta
{
    public int Id { get; set; }
    public int CartaoId { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public DateTime DataCompra { get; set; }
    public bool Paga { get; set; }

    public static CompraResposta De(CompraCartao compra)
    {
        return new CompraResposta
        {
            Id = compra.Id,
            CartaoId = compra.CartaoId,
            Descricao = compra.Descricao,
            Valor = compra.Valor,
            DataCompra = compra.DataCompra,
            Paga = compra.Paga
        };
    }
}
