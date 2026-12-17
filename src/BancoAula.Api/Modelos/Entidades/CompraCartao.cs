namespace BancoAula.Api.Modelos.Entidades;

public class CompraCartao
{
    public int Id { get; set; }
    public int CartaoId { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public DateTime DataCompra { get; set; }

    // a fatura é o conjunto das compras ainda não pagas
    public bool Paga { get; set; }

    public Cartao Cartao { get; set; } = null!;
}