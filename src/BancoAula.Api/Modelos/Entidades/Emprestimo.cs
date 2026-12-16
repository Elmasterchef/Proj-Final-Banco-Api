using BancoAula.Api.Modelos.Enumeradores;

namespace BancoAula.Api.Modelos.Entidades;

public class Emprestimo
{
    public int Id { get; set; }
    public int ClienteId { get; set; }

    // conta onde o dinheiro é creditado e de onde saem os pagamentos das parcelas
    public int ContaId { get; set; }

    public decimal ValorSolicitado { get; set; }

    // em fração: 0,02 significa 2% ao mês (entra direto na fórmula da Tabela Price)
    public decimal TaxaJurosMensal { get; set; }

    public int QuantidadeParcelas { get; set; }
    public StatusEmprestimo Status { get; set; }

    // só preenchido quando o empréstimo é recusado
    public string? MotivoRecusa { get; set; }

    public DateTime DataSolicitacao { get; set; }

    public Cliente Cliente { get; set; } = null!;
    public Conta Conta { get; set; } = null!;
    public List<Parcela> Parcelas { get; set; } = new();
}
