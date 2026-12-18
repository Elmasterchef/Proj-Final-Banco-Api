using BancoAula.Api.Modelos.Entidades;
using BancoAula.Api.Modelos.Enumeradores;

namespace BancoAula.Api.Dtos;

public class ContaResposta
{
    public int Id { get; set; }
    public string Numero { get; set; } = string.Empty;
    public TipoConta Tipo { get; set; }
    public decimal Saldo { get; set; }
    public bool Ativa { get; set; }
    public int ClienteId { get; set; }
    public int AgenciaId { get; set; }

    public static ContaResposta De(Conta conta)
    {
        return new ContaResposta
        {
            Id = conta.Id,
            Numero = conta.Numero,
            Tipo = conta.Tipo,
            Saldo = conta.Saldo,
            Ativa = conta.Ativa,
            ClienteId = conta.ClienteId,
            AgenciaId = conta.AgenciaId
        };
    }
}
