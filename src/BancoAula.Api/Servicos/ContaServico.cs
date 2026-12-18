using BancoAula.Api.Dtos;
using BancoAula.Api.Excecoes;
using BancoAula.Api.Modelos.Entidades;
using BancoAula.Api.Modelos.Enumeradores;
using BancoAula.Api.Repositorios.Interfaces;
using BancoAula.Api.Servicos.Interfaces;

namespace BancoAula.Api.Servicos;

public class ContaServico : IContaServico
{
    private readonly IContaRepositorio _contaRepositorio;
    private readonly IClienteRepositorio _clienteRepositorio;
    private readonly IAgenciaRepositorio _agenciaRepositorio;
    private readonly ICartaoRepositorio _cartaoRepositorio;

    public ContaServico(
        IContaRepositorio contaRepositorio,
        IClienteRepositorio clienteRepositorio,
        IAgenciaRepositorio agenciaRepositorio,
        ICartaoRepositorio cartaoRepositorio)
    {
        _contaRepositorio = contaRepositorio;
        _clienteRepositorio = clienteRepositorio;
        _agenciaRepositorio = agenciaRepositorio;
        _cartaoRepositorio = cartaoRepositorio;
    }

    public async Task<List<ContaResposta>> Listar(int? clienteId, int? agenciaId, TipoConta? tipo, bool? ativa)
    {
        var contas = await _contaRepositorio.Listar(clienteId, agenciaId, tipo, ativa);
        return contas.Select(ContaResposta.De).ToList();
    }

    public async Task<ContaDetalheResposta> ObterPorId(int id)
    {
        var conta = await _contaRepositorio.ObterComClienteEAgencia(id)
            ?? throw new ExcecaoNaoEncontrado($"Conta {id} não encontrada.");

        return ContaDetalheResposta.De(conta);
    }

    public async Task<ContaDetalheResposta> Abrir(AbrirContaRequisicao requisicao)
    {
        // 404: o cliente ou a agência informados não existem
        if (!await _clienteRepositorio.Existe(requisicao.ClienteId))
            throw new ExcecaoNaoEncontrado($"Cliente {requisicao.ClienteId} não encontrado.");

        if (!await _agenciaRepositorio.Existe(requisicao.AgenciaId))
            throw new ExcecaoNaoEncontrado($"Agência {requisicao.AgenciaId} não encontrada.");

        var numero = requisicao.Numero.Trim();
        if (await _contaRepositorio.NumeroExiste(numero))
            throw new ExcecaoConflito($"Já existe uma conta com o número {numero}.");

        var conta = new Conta
        {
            ClienteId = requisicao.ClienteId,
            AgenciaId = requisicao.AgenciaId,
            Numero = numero,
            Tipo = requisicao.Tipo!.Value,
            Saldo = 0,
            Ativa = true
        };

        _contaRepositorio.Adicionar(conta);
        await _contaRepositorio.Salvar();

        // busca de novo com cliente e agência para devolver o detalhe completo
        return await ObterPorId(conta.Id);
    }

    public async Task<ContaResposta> Encerrar(int id)
    {
        var conta = await _contaRepositorio.ObterPorId(id)
            ?? throw new ExcecaoNaoEncontrado($"Conta {id} não encontrada.");

        // 422: a conta existe, mas uma regra de negócio impede a operação
        if (!conta.Ativa)
            throw new ExcecaoRegraNegocio("A conta já está encerrada.");

        if (conta.Saldo != 0)
            throw new ExcecaoRegraNegocio("Para encerrar, a conta precisa estar com saldo zerado.");

        // cartão bloqueado não impede: depois de encerrada, nem compra nem desbloqueio são aceitos
        if (await _cartaoRepositorio.ContaPossuiCartaoAtivo(id))
            throw new ExcecaoRegraNegocio("Bloqueie o cartão da conta antes de encerrá-la.");

        conta.Ativa = false;
        await _contaRepositorio.Salvar();

        return ContaResposta.De(conta);
    }
}
