using BancoAula.Api.Modelos.Enumeradores;

namespace BancoAula.Api.Modelos.Entidades;

public class Cartao
{
    public int Id { get; set; }

    // conta de onde sai o pagamento da fatura
    public int ContaId { get; set; }

    public string Numero { get; set; } = string.Empty;
    public string NomeImpresso { get; set; } = string.Empty;
    public decimal Limite { get; set; }

    // cai a cada compra e volta quando a fatura é paga
    public decimal LimiteDisponivel { get; set; }

    public StatusCartao Status { get; set; }
    public DateTime DataEmissao { get; set; }

    // mesmo controle de concorrência da conta: duas compras juntas não estouram o limite
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    public Conta Conta { get; set; } = null!;
    public List<CompraCartao> Compras { get; set; } = new();
}