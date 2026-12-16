using BancoAula.Api.Dtos;
using BancoAula.Api.Excecoes;
using BancoAula.Api.Modelos.Entidades;
using BancoAula.Api.Modelos.Enumeradores;
using BancoAula.Api.Repositorios.Interfaces;
using BancoAula.Api.Servicos.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Servicos;

public class EmprestimoServico : IEmprestimoServico
{
    public const decimal TaxaJurosMensal = 0.02m;
    public const decimal ValorMinimo = 500m;
    public const decimal ValorMaximo = 50_000m;
    public const int ParcelasMinimo = 6;
    public const int ParcelasMaximo = 48;
    public const decimal PercentualSaldoMinimo = 0.10m;

    private readonly IEmprestimoRepositorio _emprestimoRepositorio;
    private readonly IContaRepositorio _contaRepositorio;
    private readonly IClienteRepositorio _clienteRepositorio;

    public EmprestimoServico(
        IEmprestimoRepositorio emprestimoRepositorio,
        IContaRepositorio contaRepositorio,
        IClienteRepositorio clienteRepositorio)
    {
        _emprestimoRepositorio = emprestimoRepositorio;
        _contaRepositorio = contaRepositorio;
        _clienteRepositorio = clienteRepositorio;
    }

    public async Task<List<EmprestimoResposta>> Listar(int? clienteId, StatusEmprestimo? status)
    {
        var emprestimos = await _emprestimoRepositorio.Listar(clienteId, status);
        return emprestimos.Select(e => new EmprestimoResposta(e)).ToList();
    }

    public async Task<EmprestimoDetalheResposta> ObterPorId(int id)
    {
        var emprestimo = await BuscarEmprestimo(id);
        return new EmprestimoDetalheResposta(emprestimo);
    }

    public async Task<EmprestimoDetalheResposta> Solicitar(SolicitarEmprestimoRequisicao requisicao)
    {
        ValidarValorEParcelas(requisicao.ValorSolicitado, requisicao.QuantidadeParcelas);

        if (!await _clienteRepositorio.Existe(requisicao.ClienteId))
            throw new ExcecaoNaoEncontrado($"Cliente {requisicao.ClienteId} não encontrado.");

        var conta = await _contaRepositorio.ObterPorId(requisicao.ContaId)
            ?? throw new ExcecaoNaoEncontrado($"Conta {requisicao.ContaId} não encontrada.");

        // o dinheiro só pode cair numa conta do próprio cliente
        if (conta.ClienteId != requisicao.ClienteId)
            throw new ExcecaoRegraNegocio("A conta informada não pertence a esse cliente.");

        if (!conta.Ativa)
            throw new ExcecaoRegraNegocio("A conta informada está inativa.");

        // sem isso, o dinheiro de um empréstimo contaria como saldo para aprovar o próximo
        if (await _emprestimoRepositorio.PossuiEmprestimoEmAberto(requisicao.ClienteId))
            throw new ExcecaoRegraNegocio("O cliente já possui um empréstimo em aberto.");

        var emprestimo = new Emprestimo
        {
            ClienteId = requisicao.ClienteId,
            ContaId = requisicao.ContaId,
            ValorSolicitado = requisicao.ValorSolicitado,
            TaxaJurosMensal = TaxaJurosMensal,
            QuantidadeParcelas = requisicao.QuantidadeParcelas,
            DataSolicitacao = DateTime.Now
        };

        // análise automática: soma dos saldos das contas ativas >= 10% do valor pedido
        var saldoTotal = await _contaRepositorio.SomarSaldoContasAtivas(requisicao.ClienteId);
        var saldoExigido = requisicao.ValorSolicitado * PercentualSaldoMinimo;

        if (saldoTotal < saldoExigido)
        {
            // recusa não é erro: a solicitação foi processada e fica registrada com o motivo
            emprestimo.Status = StatusEmprestimo.Recusado;
            emprestimo.MotivoRecusa =
                $"O saldo somado das contas ativas (R$ {saldoTotal:N2}) é menor que 10% do valor solicitado (R$ {saldoExigido:N2}).";
        }
        else
        {
            emprestimo.Status = StatusEmprestimo.Aprovado;
            GerarParcelas(emprestimo);
            conta.Creditar(requisicao.ValorSolicitado, TipoTransacao.Emprestimo, "Crédito de empréstimo aprovado");
        }

        // empréstimo, parcelas, saldo da conta e transação vão juntos no mesmo SaveChanges
        _emprestimoRepositorio.Adicionar(emprestimo);

        try
        {
            await _emprestimoRepositorio.Salvar();
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            // dois pedidos ao mesmo tempo passaram na checagem acima; o índice único barrou o segundo
            throw new ExcecaoConflito("O cliente já possui um empréstimo em aberto.");
        }

        return new EmprestimoDetalheResposta(emprestimo);
    }

    public async Task<PagamentoParcelaResposta> PagarParcela(int emprestimoId, int numeroParcela)
    {
        var emprestimo = await BuscarEmprestimo(emprestimoId);

        if (emprestimo.Status == StatusEmprestimo.Recusado)
            throw new ExcecaoRegraNegocio("Empréstimo recusado não possui parcelas para pagar.");

        if (emprestimo.Status == StatusEmprestimo.Quitado)
            throw new ExcecaoRegraNegocio("Esse empréstimo já está quitado.");

        var parcela = emprestimo.Parcelas.FirstOrDefault(p => p.Numero == numeroParcela)
            ?? throw new ExcecaoNaoEncontrado($"Parcela {numeroParcela} não encontrada nesse empréstimo.");

        if (parcela.Status == StatusParcela.Paga)
            throw new ExcecaoRegraNegocio($"A parcela {numeroParcela} já foi paga.");

        // as parcelas precisam ser pagas em ordem (a lista já veio do banco pelo Include)
        var anteriorPendente = emprestimo.Parcelas
            .Where(p => p.Numero < numeroParcela && p.Status == StatusParcela.Pendente)
            .OrderBy(p => p.Numero)
            .FirstOrDefault();

        if (anteriorPendente != null)
            throw new ExcecaoRegraNegocio($"A parcela {anteriorPendente.Numero} ainda está pendente. Pague as parcelas em ordem.");

        var conta = emprestimo.Conta;
        if (!conta.Ativa)
            throw new ExcecaoRegraNegocio("A conta vinculada ao empréstimo está inativa.");

        if (conta.Saldo < parcela.Valor)
            throw new ExcecaoSaldoInsuficiente();

        conta.Debitar(parcela.Valor, TipoTransacao.PagamentoParcela,
            $"Pagamento da parcela {parcela.Numero}/{emprestimo.QuantidadeParcelas} do empréstimo {emprestimo.Id}");

        parcela.Status = StatusParcela.Paga;
        parcela.DataPagamento = DateTime.Now;

        var restantes = emprestimo.Parcelas.Count(p => p.Status == StatusParcela.Pendente);
        if (restantes == 0)
            emprestimo.Status = StatusEmprestimo.Quitado;

        // débito, transação, parcela e status do empréstimo num único SaveChanges (atômico)
        await _emprestimoRepositorio.Salvar();

        return new PagamentoParcelaResposta
        {
            EmprestimoId = emprestimo.Id,
            NumeroParcela = parcela.Numero,
            ValorPago = parcela.Valor,
            DataPagamento = parcela.DataPagamento.Value,
            ParcelasRestantes = restantes,
            StatusEmprestimo = emprestimo.Status,
            SaldoConta = conta.Saldo
        };
    }

    private static void GerarParcelas(Emprestimo emprestimo)
    {
        var valorParcela = TabelaPrice.CalcularParcela(
            emprestimo.ValorSolicitado, emprestimo.TaxaJurosMensal, emprestimo.QuantidadeParcelas);

        for (int numero = 1; numero <= emprestimo.QuantidadeParcelas; numero++)
        {
            emprestimo.Parcelas.Add(new Parcela
            {
                Numero = numero,
                Valor = valorParcela,
                DataVencimento = emprestimo.DataSolicitacao.Date.AddMonths(numero),
                Status = StatusParcela.Pendente
            });
        }
    }

    private static void ValidarValorEParcelas(decimal valor, int quantidadeParcelas)
    {
        if (valor < ValorMinimo || valor > ValorMaximo)
            throw new ExcecaoValidacao($"O valor solicitado deve estar entre R$ {ValorMinimo:N2} e R$ {ValorMaximo:N2}.");

        if (decimal.Round(valor, 2) != valor)
            throw new ExcecaoValidacao("O valor deve ter no máximo 2 casas decimais.");

        if (quantidadeParcelas < ParcelasMinimo || quantidadeParcelas > ParcelasMaximo)
            throw new ExcecaoValidacao($"A quantidade de parcelas deve estar entre {ParcelasMinimo} e {ParcelasMaximo}.");
    }

    private async Task<Emprestimo> BuscarEmprestimo(int id)
    {
        return await _emprestimoRepositorio.ObterComParcelas(id)
            ?? throw new ExcecaoNaoEncontrado($"Empréstimo {id} não encontrado.");
    }
}