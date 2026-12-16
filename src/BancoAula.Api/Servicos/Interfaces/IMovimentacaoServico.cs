using BancoAula.Api.Dtos;

namespace BancoAula.Api.Servicos.Interfaces;

public interface IMovimentacaoServico
{
    Task<OperacaoResposta> Depositar(int contaId, decimal valor);
    Task<OperacaoResposta> Sacar(int contaId, decimal valor);
    Task<TransferenciaResposta> Transferir(TransferenciaRequisicao requisicao);
}
