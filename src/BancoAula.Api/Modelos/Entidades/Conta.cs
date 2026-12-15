using BancoAula.Api.Modelos.Enumeradores;

namespace BancoAula.Api.Modelos.Entidades;

public class Conta
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public int AgenciaId { get; set; }
    public string Numero { get; set; } = string.Empty;
    public TipoConta Tipo { get; set; }

    // dinheiro sempre em decimal (double tem erro de arredondamento)
    public decimal Saldo { get; set; }

    // encerrar a conta só desativa, o histórico continua no banco
    public bool Ativa { get; set; } = true;

    public Cliente Cliente { get; set; } = null!;
    public Agencia Agencia { get; set; } = null!;
    public List<Transacao> Transacoes { get; set; } = new();
}
