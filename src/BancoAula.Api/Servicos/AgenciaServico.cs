using BancoAula.Api.Dtos;
using BancoAula.Api.Excecoes;
using BancoAula.Api.Modelos.Entidades;
using BancoAula.Api.Repositorios.Interfaces;
using BancoAula.Api.Servicos.Interfaces;

namespace BancoAula.Api.Servicos;

public class AgenciaServico : IAgenciaServico
{
    private readonly IAgenciaRepositorio _agenciaRepositorio;

    public AgenciaServico(IAgenciaRepositorio agenciaRepositorio)
    {
        _agenciaRepositorio = agenciaRepositorio;
    }

    public async Task<List<AgenciaResposta>> Listar()
    {
        var agencias = await _agenciaRepositorio.Listar();
        return agencias.Select(AgenciaResposta.De).ToList();
    }

    public async Task<AgenciaResposta> ObterPorId(int id)
    {
        var agencia = await BuscarAgencia(id);
        return AgenciaResposta.De(agencia);
    }

    public async Task<AgenciaResposta> Criar(AgenciaRequisicao requisicao)
    {
        var agencia = new Agencia
        {
            Nome = requisicao.Nome.Trim(),
            Cidade = requisicao.Cidade.Trim()
        };

        _agenciaRepositorio.Adicionar(agencia);
        await _agenciaRepositorio.Salvar();

        return AgenciaResposta.De(agencia);
    }

    public async Task<AgenciaResposta> Atualizar(int id, AgenciaRequisicao requisicao)
    {
        var agencia = await BuscarAgencia(id);

        // a entidade está sendo rastreada pelo EF: basta alterar e salvar
        agencia.Nome = requisicao.Nome.Trim();
        agencia.Cidade = requisicao.Cidade.Trim();
        await _agenciaRepositorio.Salvar();

        return AgenciaResposta.De(agencia);
    }

    public async Task Remover(int id)
    {
        var agencia = await BuscarAgencia(id);

        if (await _agenciaRepositorio.PossuiContas(id))
            throw new ExcecaoConflito("Não é possível remover a agência porque ela possui contas vinculadas.");

        _agenciaRepositorio.Remover(agencia);
        await _agenciaRepositorio.Salvar();
    }

    private async Task<Agencia> BuscarAgencia(int id)
    {
        return await _agenciaRepositorio.ObterPorId(id)
            ?? throw new ExcecaoNaoEncontrado($"Agência {id} não encontrada.");
    }
}
