using BancoAula.Api.Modelos.Entidades;
using BancoAula.Api.Modelos.Enumeradores;

namespace BancoAula.Api.Dtos;

// detalhe de uma conta: em vez dos ids, traz o cliente e a agência completos
public class ContaDetalheResposta
{
    public int Id { get; set; }
    public string Numero { get; set; } = string.Empty;
    public TipoConta Tipo { get; set; }
    public decimal Saldo { get; set; }
    public bool Ativa { get; set; }
    public ClienteResposta Cliente { get; set; } = null!;
    public AgenciaResposta Agencia { get; set; } = null!;

    // a conta precisa vir com Include de Cliente e Agencia
    public static ContaDetalheResposta De(Conta conta)
    {
        return new ContaDetalheResposta
        {
            Id = conta.Id,
            Numero = conta.Numero,
            Tipo = conta.Tipo,
            Saldo = conta.Saldo,
            Ativa = conta.Ativa,
            Cliente = ClienteResposta.De(conta.Cliente),
            Agencia = AgenciaResposta.De(conta.Agencia)
        };
    }
}
