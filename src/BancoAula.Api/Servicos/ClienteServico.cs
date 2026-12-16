using BancoAula.Api.Dtos;
using BancoAula.Api.Excecoes;
using BancoAula.Api.Modelos.Entidades;
using BancoAula.Api.Repositorios.Interfaces;
using BancoAula.Api.Servicos.Interfaces;

namespace BancoAula.Api.Servicos;

public class ClienteServico : IClienteServico
{
    private readonly IClienteRepositorio _clienteRepositorio;

    public ClienteServico(IClienteRepositorio clienteRepositorio)
    {
        _clienteRepositorio = clienteRepositorio;
    }

    public async Task<List<ClienteResposta>> Listar()
    {
        var clientes = await _clienteRepositorio.Listar();
        return clientes.Select(ClienteResposta.De).ToList();
    }

    public async Task<ClienteResposta> ObterPorId(int id)
    {
        var cliente = await BuscarCliente(id);
        return ClienteResposta.De(cliente);
    }

    public async Task<ClienteResposta> Criar(ClienteRequisicao requisicao)
    {
        // checar antes dá um 409 com mensagem clara; o índice único do banco fica como última barreira
        if (await _clienteRepositorio.CpfExiste(requisicao.Cpf))
            throw new ExcecaoConflito("Já existe um cliente cadastrado com esse CPF.");

        var cliente = new Cliente();
        PreencherDados(cliente, requisicao);

        _clienteRepositorio.Adicionar(cliente);
        await _clienteRepositorio.Salvar();

        return ClienteResposta.De(cliente);
    }

    public async Task<ClienteResposta> Atualizar(int id, ClienteRequisicao requisicao)
    {
        var cliente = await BuscarCliente(id);

        if (await _clienteRepositorio.CpfExiste(requisicao.Cpf, id))
            throw new ExcecaoConflito("Já existe outro cliente cadastrado com esse CPF.");

        PreencherDados(cliente, requisicao);
        await _clienteRepositorio.Salvar();

        return ClienteResposta.De(cliente);
    }

    public async Task Remover(int id)
    {
        var cliente = await BuscarCliente(id);

        if (await _clienteRepositorio.PossuiContas(id))
            throw new ExcecaoConflito("Não é possível remover o cliente porque ele possui contas vinculadas.");

        // protege o histórico: sem isso o Restrict do banco viraria um 500 em vez de uma mensagem clara
        if (await _clienteRepositorio.PossuiEmprestimos(id))
            throw new ExcecaoConflito("Não é possível remover o cliente porque ele possui empréstimos.");

        _clienteRepositorio.Remover(cliente);
        await _clienteRepositorio.Salvar();
    }

    private async Task<Cliente> BuscarCliente(int id)
    {
        return await _clienteRepositorio.ObterPorId(id)
            ?? throw new ExcecaoNaoEncontrado($"Cliente {id} não encontrado.");
    }

    private static void PreencherDados(Cliente cliente, ClienteRequisicao requisicao)
    {
        cliente.Nome = requisicao.Nome.Trim();
        cliente.Cpf = requisicao.Cpf;
        cliente.Email = requisicao.Email?.Trim();
        cliente.Cidade = requisicao.Cidade?.Trim();
    }
}
