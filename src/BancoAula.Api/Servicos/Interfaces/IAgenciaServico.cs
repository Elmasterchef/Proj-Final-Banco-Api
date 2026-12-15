using BancoAula.Api.Dtos;

namespace BancoAula.Api.Servicos.Interfaces;

public interface IAgenciaServico
{
    Task<List<AgenciaResposta>> Listar();
    Task<AgenciaResposta> ObterPorId(int id);
    Task<AgenciaResposta> Criar(AgenciaRequisicao requisicao);
    Task<AgenciaResposta> Atualizar(int id, AgenciaRequisicao requisicao);
    Task Remover(int id);
}
