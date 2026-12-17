using BancoAula.Api.Modelos.Entidades;
using BancoAula.Api.Modelos.Enumeradores;

namespace BancoAula.Api.Dtos;

public class CartaoResposta
{
    public int Id { get; set; }
    public int ContaId { get; set; }
    public string NumeroMascarado { get; set; } = string.Empty;
    public string NomeImpresso { get; set; } = string.Empty;
    public decimal Limite { get; set; }
    public decimal LimiteDisponivel { get; set; }
    public StatusCartao Status { get; set; }
    public DateTime DataEmissao { get; set; }

    public static CartaoResposta De(Cartao cartao)
    {
        return new CartaoResposta
        {
            Id = cartao.Id,
            ContaId = cartao.ContaId,
            // o número completo nunca sai na resposta, só os 4 últimos dígitos
            NumeroMascarado = $"**** **** **** {cartao.Numero[^4..]}",
            NomeImpresso = cartao.NomeImpresso,
            Limite = cartao.Limite,
            LimiteDisponivel = cartao.LimiteDisponivel,
            Status = cartao.Status,
            DataEmissao = cartao.DataEmissao
        };
    }
}
