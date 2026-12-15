using BancoAula.Api.Modelos.Enumeradores;

namespace BancoAula.Api.Modelos.Entidades;

public class Transacao
{
    public int Id { get; set; }
    public int ContaId { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public TipoTransacao Tipo { get; set; }

    // sempre positivo: quem diz se entrou ou saiu dinheiro é o Tipo
    public decimal Valor { get; set; }

    public DateTime DataHora { get; set; }

    public Conta Conta { get; set; } = null!;
}
