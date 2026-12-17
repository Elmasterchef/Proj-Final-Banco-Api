using BancoAula.Api.Dtos;

namespace BancoAula.Api.Servicos.Interfaces;

public interface ICartaoServico
{
    Task<CartaoResposta> ObterPorId(int id);
    Task<CartaoResposta> Emitir(EmitirCartaoRequisicao requisicao);
}