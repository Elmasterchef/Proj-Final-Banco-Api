using BancoAula.Api.Dtos;
using BancoAula.Api.Excecoes;
using BancoAula.Api.Modelos.Entidades;
using BancoAula.Api.Modelos.Enumeradores;
using BancoAula.Api.Repositorios.Interfaces;
using BancoAula.Api.Servicos.Interfaces;

namespace BancoAula.Api.Servicos;

public class MovimentacaoServico : IMovimentacaoServico
{
    private readonly IContaRepositorio _contaRepositorio;

    public MovimentacaoServico(IContaRepositorio contaRepositorio)
    {
        _contaRepositorio = contaRepositorio;
    }

    public async Task<OperacaoResposta> Depositar(int contaId, decimal valor)
    {
        // primeiro o que não precisa ir ao banco, depois a busca da conta
        ValidacaoValor.ValidarValorMonetario(valor);
        var conta = await BuscarContaAtiva(contaId);

        var transacao = conta.Creditar(valor, TipoTransacao.Deposito, "Depósito em conta");

        // um SaveChanges grava o saldo novo e a transação juntos
        await _contaRepositorio.Salvar();

        return OperacaoResposta.De(transacao, conta);
    }

    public async Task<OperacaoResposta> Sacar(int contaId, decimal valor)
    {
        ValidacaoValor.ValidarValorMonetario(valor);
        var conta = await BuscarContaAtiva(contaId);

        if (conta.Saldo < valor)
            throw new ExcecaoSaldoInsuficiente();

        var transacao = conta.Debitar(valor, TipoTransacao.Saque, "Saque em conta");
        await _contaRepositorio.Salvar();

        return OperacaoResposta.De(transacao, conta);
    }

    private async Task<Conta> BuscarContaAtiva(int contaId)
    {
        var conta = await _contaRepositorio.ObterPorId(contaId)
            ?? throw new ExcecaoNaoEncontrado($"Conta {contaId} não encontrada.");

        if (!conta.Ativa)
            throw new ExcecaoRegraNegocio($"A conta {conta.Numero} está inativa.");

        return conta;
    }
}
