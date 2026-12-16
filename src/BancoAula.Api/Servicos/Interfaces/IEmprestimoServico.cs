using BancoAula.Api.Dtos;
using BancoAula.Api.Modelos.Enumeradores;

namespace BancoAula.Api.Servicos.Interfaces;

public interface IEmprestimoServico
{
    Task<List<EmprestimoResposta>> Listar(int? clienteId, StatusEmprestimo? status);
    Task<EmprestimoDetalheResposta> ObterPorId(int id);
    Task<EmprestimoDetalheResposta> Solicitar(SolicitarEmprestimoRequisicao requisicao);
    Task<PagamentoParcelaResposta> PagarParcela(int emprestimoId, int numeroParcela);
}