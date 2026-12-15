using BancoAula.Api.Dtos;

namespace BancoAula.Api.Servicos.Interfaces;

public interface IClienteServico
{
    Task<List<ClienteResposta>> Listar();
    Task<ClienteResposta> ObterPorId(int id);
    Task<ClienteResposta> Criar(ClienteRequisicao requisicao);
    Task<ClienteResposta> Atualizar(int id, ClienteRequisicao requisicao);
    Task Remover(int id);
}
