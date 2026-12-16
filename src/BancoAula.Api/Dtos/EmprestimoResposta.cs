using BancoAula.Api.Modelos.Entidades;
using BancoAula.Api.Modelos.Enumeradores;

namespace BancoAula.Api.Dtos;

public class EmprestimoResposta
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public int ContaId { get; set; }
    public decimal ValorSolicitado { get; set; }
    public decimal TaxaJurosMensal { get; set; }
    public int QuantidadeParcelas { get; set; }
    public StatusEmprestimo Status { get; set; }
    public string? MotivoRecusa { get; set; }
    public DateTime DataSolicitacao { get; set; }

    // construtor em vez de "static De": a classe filha precisa chamar : base(emprestimo)
    public EmprestimoResposta(Emprestimo emprestimo)
    {
        Id = emprestimo.Id;
        ClienteId = emprestimo.ClienteId;
        ContaId = emprestimo.ContaId;
        ValorSolicitado = emprestimo.ValorSolicitado;
        TaxaJurosMensal = emprestimo.TaxaJurosMensal;
        QuantidadeParcelas = emprestimo.QuantidadeParcelas;
        Status = emprestimo.Status;
        MotivoRecusa = emprestimo.MotivoRecusa;
        DataSolicitacao = emprestimo.DataSolicitacao;
    }
}