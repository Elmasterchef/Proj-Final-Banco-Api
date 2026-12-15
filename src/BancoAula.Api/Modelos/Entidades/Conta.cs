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

    // controle de concorrência: o SQL Server muda esse valor a cada UPDATE da linha
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    public Cliente Cliente { get; set; } = null!;
    public Agencia Agencia { get; set; } = null!;
    public List<Transacao> Transacoes { get; set; } = new();

    // Creditar e Debitar mexem no saldo e registram a transação juntos, então não dá para esquecer um dos dois.
    // As validações (conta ativa, saldo suficiente, valor > 0) ficam nos serviços.
    public Transacao Creditar(decimal valor, TipoTransacao tipo, string descricao)
    {
        Saldo += valor;
        return RegistrarTransacao(valor, tipo, descricao);
    }

    public Transacao Debitar(decimal valor, TipoTransacao tipo, string descricao)
    {
        Saldo -= valor;
        return RegistrarTransacao(valor, tipo, descricao);
    }

    private Transacao RegistrarTransacao(decimal valor, TipoTransacao tipo, string descricao)
    {
        var transacao = new Transacao
        {
            Descricao = descricao,
            Tipo = tipo,
            Valor = valor,
            DataHora = DateTime.Now
        };

        // a conta está sendo rastreada pelo EF: a transação nova é gravada no próximo SaveChanges
        Transacoes.Add(transacao);
        return transacao;
    }
}
