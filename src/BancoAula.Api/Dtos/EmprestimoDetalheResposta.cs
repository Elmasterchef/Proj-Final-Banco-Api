using System.Text.Json.Serialization;
using BancoAula.Api.Modelos.Entidades;
using BancoAula.Api.Modelos.Enumeradores;

namespace BancoAula.Api.Dtos;

// herda os dados do empréstimo e acrescenta os totais e as parcelas
public class EmprestimoDetalheResposta : EmprestimoResposta
{
    // JsonPropertyOrder joga esses campos para o fim do JSON, depois dos dados herdados
    [JsonPropertyOrder(1)]
    public decimal ValorTotal { get; set; }

    [JsonPropertyOrder(1)]
    public decimal SaldoDevedor { get; set; }

    [JsonPropertyOrder(2)]
    public List<ParcelaResposta> Parcelas { get; set; }

    public EmprestimoDetalheResposta(Emprestimo emprestimo) : base(emprestimo)
    {
        Parcelas = emprestimo.Parcelas
            .OrderBy(p => p.Numero)
            .Select(ParcelaResposta.De)
            .ToList();

        ValorTotal = emprestimo.Parcelas.Sum(p => p.Valor);
        SaldoDevedor = emprestimo.Parcelas
            .Where(p => p.Status == StatusParcela.Pendente)
            .Sum(p => p.Valor);
    }
}