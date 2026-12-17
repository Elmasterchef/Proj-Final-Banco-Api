using BancoAula.Api.Dtos;

namespace BancoAula.Api.Servicos.Interfaces;

public interface ICartaoServico
{
    Task<CartaoResposta> ObterPorId(int id);
    Task<CartaoResposta> Emitir(EmitirCartaoRequisicao requisicao);
    Task<RegistroCompraResposta> RegistrarCompra(int cartaoId, CompraRequisicao requisicao);
    Task<FaturaResposta> ObterFatura(int cartaoId, int mes, int ano);
    Task<PagamentoFaturaResposta> PagarFatura(int cartaoId, PagarFaturaRequisicao requisicao);
}