using BancoAula.Api.Dtos;
using BancoAula.Api.Modelos.Enumeradores;

namespace BancoAula.Api.Servicos.Interfaces;

public interface IContaServico
{
    Task<List<ContaResposta>> Listar(int? clienteId, int? agenciaId, TipoConta? tipo, bool? ativa);
    Task<ContaDetalheResposta> ObterPorId(int id);
    Task<ContaDetalheResposta> Abrir(AbrirContaRequisicao requisicao);
    Task<ContaResposta> Encerrar(int id);
}
