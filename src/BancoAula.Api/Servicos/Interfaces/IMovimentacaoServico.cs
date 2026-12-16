using BancoAula.Api.Dtos;
using BancoAula.Api.Modelos.Enumeradores;

namespace BancoAula.Api.Servicos.Interfaces;

public interface IMovimentacaoServico
{
    Task<OperacaoResposta> Depositar(int contaId, decimal valor);
    Task<OperacaoResposta> Sacar(int contaId, decimal valor);
    Task<TransferenciaResposta> Transferir(TransferenciaRequisicao requisicao);
    Task<ExtratoResposta> ObterExtrato(int contaId, DateTime? de, DateTime? ate, TipoTransacao? tipo);
}
