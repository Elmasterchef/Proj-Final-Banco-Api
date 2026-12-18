using BancoAula.Api.Dtos;
using BancoAula.Api.Excecoes;
using BancoAula.Api.Modelos.Entidades;
using BancoAula.Api.Modelos.Enumeradores;
using BancoAula.Api.Repositorios.Interfaces;
using BancoAula.Api.Servicos.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Servicos;

public class CartaoServico : ICartaoServico
{
    public const decimal LimiteMinimo = 500m;
    public const decimal LimiteMaximo = 20_000m;

    private readonly ICartaoRepositorio _cartaoRepositorio;
    private readonly IContaRepositorio _contaRepositorio;

    public CartaoServico(ICartaoRepositorio cartaoRepositorio, IContaRepositorio contaRepositorio)
    {
        _cartaoRepositorio = cartaoRepositorio;
        _contaRepositorio = contaRepositorio;
    }

    public async Task<CartaoResposta> ObterPorId(int id)
    {
        var cartao = await BuscarCartao(id);
        return CartaoResposta.De(cartao);
    }

    public async Task<CartaoResposta> Emitir(EmitirCartaoRequisicao requisicao)
    {
        if (requisicao.Limite < LimiteMinimo || requisicao.Limite > LimiteMaximo)
            throw new ExcecaoValidacao($"O limite deve estar entre R$ {LimiteMinimo:N2} e R$ {LimiteMaximo:N2}.");

        if (decimal.Round(requisicao.Limite, 2) != requisicao.Limite)
            throw new ExcecaoValidacao("O limite deve ter no máximo 2 casas decimais.");

        var conta = await _contaRepositorio.ObterPorId(requisicao.ContaId)
            ?? throw new ExcecaoNaoEncontrado($"Conta {requisicao.ContaId} não encontrada.");

        if (conta.Tipo != TipoConta.Corrente)
            throw new ExcecaoRegraNegocio("Cartão de crédito só pode ser emitido para conta corrente.");

        if (!conta.Ativa)
            throw new ExcecaoRegraNegocio("A conta informada está inativa.");

        if (await _cartaoRepositorio.ContaPossuiCartaoAtivo(conta.Id))
            throw new ExcecaoRegraNegocio("Essa conta já possui um cartão ativo.");

        var cartao = new Cartao
        {
            ContaId = conta.Id,
            Numero = await GerarNumeroUnico(),
            // ToUpperInvariant: o mesmo resultado em qualquer cultura configurada na máquina
            NomeImpresso = requisicao.NomeImpresso.Trim().ToUpperInvariant(),
            Limite = requisicao.Limite,
            LimiteDisponivel = requisicao.Limite,
            Status = StatusCartao.Ativo,
            DataEmissao = DateTime.Now
        };

        _cartaoRepositorio.Adicionar(cartao);
        await SalvarComUmCartaoAtivoPorConta();

        return CartaoResposta.De(cartao);
    }

    public async Task<RegistroCompraResposta> RegistrarCompra(int cartaoId, CompraRequisicao requisicao)
    {
        ValidacaoValor.ValidarValorMonetario(requisicao.Valor);
        var cartao = await _cartaoRepositorio.ObterComConta(cartaoId)
            ?? throw new ExcecaoNaoEncontrado($"Cartão {cartaoId} não encontrado.");

        if (cartao.Status != StatusCartao.Ativo)
            throw new ExcecaoRegraNegocio("O cartão está bloqueado e não pode registrar compras.");

        // segunda camada: o encerramento da conta já exige que não haja cartão ativo
        if (!cartao.Conta.Ativa)
            throw new ExcecaoRegraNegocio("A conta vinculada ao cartão está inativa.");

        if (requisicao.Valor > cartao.LimiteDisponivel)
            throw new ExcecaoRegraNegocio(
                $"Limite insuficiente. Limite disponível: R$ {cartao.LimiteDisponivel:N2}.");

        var compra = new CompraCartao
        {
            CartaoId = cartao.Id,
            Descricao = requisicao.Descricao.Trim(),
            Valor = requisicao.Valor,
            DataCompra = DateTime.Now,
            Paga = false
        };

        // crédito: a compra reduz o limite; o saldo da conta só muda quando a fatura é paga
        cartao.LimiteDisponivel -= requisicao.Valor;
        _cartaoRepositorio.AdicionarCompra(compra);

        // compra e limite no mesmo SaveChanges; o RowVersion do cartão barra compras simultâneas (409)
        await _cartaoRepositorio.Salvar();

        return new RegistroCompraResposta
        {
            Compra = CompraResposta.De(compra),
            LimiteDisponivel = cartao.LimiteDisponivel
        };
    }

    public async Task<FaturaResposta> ObterFatura(int cartaoId, int mes, int ano)
    {
        ValidarMesAno(mes, ano);
        var cartao = await BuscarCartao(cartaoId);

        var compras = await _cartaoRepositorio.ListarComprasDoMes(cartao.Id, mes, ano);
        var total = compras.Sum(c => c.Valor);
        var totalPago = compras.Where(c => c.Paga).Sum(c => c.Valor);

        return new FaturaResposta
        {
            CartaoId = cartao.Id,
            Mes = mes,
            Ano = ano,
            Total = total,
            TotalPago = totalPago,
            TotalEmAberto = total - totalPago,
            Compras = compras.Select(CompraResposta.De).ToList()
        };
    }

    // não confere o status: cartão bloqueado não compra, mas continua podendo pagar a dívida
    public async Task<PagamentoFaturaResposta> PagarFatura(int cartaoId, PagarFaturaRequisicao requisicao)
    {
        ValidarMesAno(requisicao.Mes, requisicao.Ano);

        var cartao = await _cartaoRepositorio.ObterComConta(cartaoId)
            ?? throw new ExcecaoNaoEncontrado($"Cartão {cartaoId} não encontrado.");

        var comprasEmAberto = (await _cartaoRepositorio.ListarComprasDoMes(cartao.Id, requisicao.Mes, requisicao.Ano))
            .Where(c => !c.Paga)
            .ToList();

        var total = comprasEmAberto.Sum(c => c.Valor);
        if (total == 0)
            throw new ExcecaoRegraNegocio("Essa fatura não tem valor em aberto.");

        var conta = cartao.Conta;
        if (!conta.Ativa)
            throw new ExcecaoRegraNegocio("A conta vinculada ao cartão está inativa.");

        if (conta.Saldo < total)
            throw new ExcecaoSaldoInsuficiente();

        // no extrato aparecem só os 4 últimos dígitos do cartão
        conta.Debitar(total, TipoTransacao.PagamentoFatura,
            $"Pagamento da fatura {requisicao.Mes:00}/{requisicao.Ano} do cartão final {cartao.Numero[^4..]}");

        foreach (var compra in comprasEmAberto)
            compra.Paga = true;

        // o valor pago volta para o limite disponível
        cartao.LimiteDisponivel += total;

        // débito, transação, compras e limite num único SaveChanges (atômico)
        await _cartaoRepositorio.Salvar();

        return new PagamentoFaturaResposta
        {
            CartaoId = cartao.Id,
            Mes = requisicao.Mes,
            Ano = requisicao.Ano,
            ValorPago = total,
            ComprasPagas = comprasEmAberto.Count,
            LimiteDisponivel = cartao.LimiteDisponivel,
            SaldoConta = conta.Saldo
        };
    }

    public async Task<CartaoResposta> Bloquear(int cartaoId)
    {
        var cartao = await BuscarCartao(cartaoId);

        if (cartao.Status == StatusCartao.Bloqueado)
            throw new ExcecaoRegraNegocio("O cartão já está bloqueado.");

        cartao.Status = StatusCartao.Bloqueado;
        await _cartaoRepositorio.Salvar();

        return CartaoResposta.De(cartao);
    }

    public async Task<CartaoResposta> Desbloquear(int cartaoId)
    {
        var cartao = await _cartaoRepositorio.ObterComConta(cartaoId)
            ?? throw new ExcecaoNaoEncontrado($"Cartão {cartaoId} não encontrado.");

        if (cartao.Status == StatusCartao.Ativo)
            throw new ExcecaoRegraNegocio("O cartão já está ativo.");

        if (!cartao.Conta.Ativa)
            throw new ExcecaoRegraNegocio("A conta do cartão está encerrada.");

        // enquanto este estava bloqueado, a conta pode ter recebido um cartão novo
        if (await _cartaoRepositorio.ContaPossuiCartaoAtivo(cartao.ContaId))
            throw new ExcecaoRegraNegocio("A conta já possui outro cartão ativo.");

        cartao.Status = StatusCartao.Ativo;
        await SalvarComUmCartaoAtivoPorConta();

        return CartaoResposta.De(cartao);
    }

    private async Task SalvarComUmCartaoAtivoPorConta()
    {
        try
        {
            await _cartaoRepositorio.Salvar();
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            // dois pedidos ao mesmo tempo passaram na checagem; o índice único barrou o segundo
            throw new ExcecaoConflito("A conta já possui um cartão ativo.");
        }
    }

    private static void ValidarMesAno(int mes, int ano)
    {
        if (mes < 1 || mes > 12)
            throw new ExcecaoValidacao("Informe um mês entre 1 e 12.");

        if (ano < 2000 || ano > 2100)
            throw new ExcecaoValidacao("Informe um ano válido.");
    }

    private async Task<string> GerarNumeroUnico()
    {
        string numero;
        do
        {
            // número fictício de 16 dígitos; sorteia de novo se já existir outro cartão com ele
            numero = "5" + string.Concat(Enumerable.Range(0, 15).Select(_ => Random.Shared.Next(0, 10)));
        }
        while (await _cartaoRepositorio.NumeroExiste(numero));

        return numero;
    }

    private async Task<Cartao> BuscarCartao(int id)
    {
        return await _cartaoRepositorio.ObterPorId(id)
            ?? throw new ExcecaoNaoEncontrado($"Cartão {id} não encontrado.");
    }
}