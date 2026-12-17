using BancoAula.Api.Dtos;

namespace BancoAula.Api.Servicos.Interfaces;

public interface ICartaoServico
{
    Task<CartaoResposta> ObterPorId(int id);
    Task<CartaoResposta> Emitir(EmitirCartaoRequisicao requisicao);
    Task<RegistroCompraResposta> RegistrarCompra(int cartaoId, CompraRequisicao requisicao);
}