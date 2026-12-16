using BancoAula.Api.Modelos.Enumeradores;

namespace BancoAula.Api.Modelos.Entidades;

public class Parcela
{
    public int Id { get; set; }
    public int EmprestimoId { get; set; }
    public int Numero { get; set; }
    public decimal Valor { get; set; }
    public DateTime DataVencimento { get; set; }
    public StatusParcela Status { get; set; }

    // só preenchido quando a parcela é paga
    public DateTime? DataPagamento { get; set; }

    public Emprestimo Emprestimo { get; set; } = null!;
}
