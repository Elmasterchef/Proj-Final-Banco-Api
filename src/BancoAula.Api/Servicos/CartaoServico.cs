using BancoAula.Api.Dtos;
using BancoAula.Api.Excecoes;
using BancoAula.Api.Modelos.Entidades;
using BancoAula.Api.Modelos.Enumeradores;
using BancoAula.Api.Repositorios.Interfaces;
using BancoAula.Api.Servicos.Interfaces;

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
        await _cartaoRepositorio.Salvar();

        return CartaoResposta.De(cartao);
    }

    public async Task<RegistroCompraResposta> RegistrarCompra(int cartaoId, CompraRequisicao requisicao)
    {
        ValidacaoValor.ValidarValorMonetario(requisicao.Valor);
        var cartao = await BuscarCartao(cartaoId);

        if (cartao.Status != StatusCartao.Ativo)
            throw new ExcecaoRegraNegocio("O cartão está bloqueado e não pode registrar compras.");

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