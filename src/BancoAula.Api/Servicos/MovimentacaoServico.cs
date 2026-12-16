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
    private readonly ITransacaoRepositorio _transacaoRepositorio;

    public MovimentacaoServico(IContaRepositorio contaRepositorio, ITransacaoRepositorio transacaoRepositorio)
    {
        _contaRepositorio = contaRepositorio;
        _transacaoRepositorio = transacaoRepositorio;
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

    public async Task<TransferenciaResposta> Transferir(TransferenciaRequisicao requisicao)
    {
        ValidacaoValor.ValidarValorMonetario(requisicao.Valor);

        if (requisicao.ContaOrigemId == requisicao.ContaDestinoId)
            throw new ExcecaoValidacao("A conta de origem e a conta de destino devem ser diferentes.");

        var origem = await BuscarContaAtiva(requisicao.ContaOrigemId);
        var destino = await BuscarContaAtiva(requisicao.ContaDestinoId);

        if (origem.Saldo < requisicao.Valor)
            throw new ExcecaoSaldoInsuficiente();

        var enviada = origem.Debitar(requisicao.Valor, TipoTransacao.TransferenciaEnviada,
            $"Transferência enviada para a conta {destino.Numero}");
        destino.Creditar(requisicao.Valor, TipoTransacao.TransferenciaRecebida,
            $"Transferência recebida da conta {origem.Numero}");

        // Um único SaveChanges grava as duas contas e as duas transações dentro da mesma
        // transação do banco: se qualquer parte falhar, nada é gravado (operação atômica).
        await _contaRepositorio.Salvar();

        return new TransferenciaResposta
        {
            ContaOrigemId = origem.Id,
            ContaDestinoId = destino.Id,
            Valor = requisicao.Valor,
            DataHora = enviada.DataHora,
            SaldoOrigem = origem.Saldo,
            SaldoDestino = destino.Saldo
        };
    }

    public async Task<ExtratoResposta> ObterExtrato(int contaId, DateTime? de, DateTime? ate, TipoTransacao? tipo)
    {
        // não exige conta ativa: conta encerrada continua tendo histórico
        var conta = await _contaRepositorio.ObterPorId(contaId)
            ?? throw new ExcecaoNaoEncontrado($"Conta {contaId} não encontrada.");

        if (de.HasValue && ate.HasValue && de.Value.Date > ate.Value.Date)
            throw new ExcecaoValidacao("A data inicial (de) não pode ser maior que a data final (ate).");

        var transacoes = await _transacaoRepositorio.ListarPorConta(contaId, de, ate, tipo);

        return new ExtratoResposta
        {
            ContaId = conta.Id,
            Numero = conta.Numero,
            SaldoAtual = conta.Saldo,
            Transacoes = transacoes.Select(TransacaoResposta.De).ToList()
        };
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
