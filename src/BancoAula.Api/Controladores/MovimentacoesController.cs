using BancoAula.Api.Dtos;
using BancoAula.Api.Modelos.Enumeradores;
using BancoAula.Api.Servicos.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BancoAula.Api.Controladores;

// sem rota base: cada operação tem a sua rota completa
[ApiController]
[Produces("application/json")]
public class MovimentacoesController : ControllerBase
{
    private readonly IMovimentacaoServico _movimentacaoServico;

    public MovimentacoesController(IMovimentacaoServico movimentacaoServico)
    {
        _movimentacaoServico = movimentacaoServico;
    }

    // 201: cada depósito cria uma transação nova
    [HttpPost("api/contas/{id:int}/depositos")]
    [ProducesResponseType(typeof(OperacaoResposta), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<OperacaoResposta>> Depositar(int id, ValorRequisicao requisicao)
    {
        var operacao = await _movimentacaoServico.Depositar(id, requisicao.Valor);
        return StatusCode(StatusCodes.Status201Created, operacao);
    }

    [HttpPost("api/contas/{id:int}/saques")]
    [ProducesResponseType(typeof(OperacaoResposta), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<OperacaoResposta>> Sacar(int id, ValorRequisicao requisicao)
    {
        var operacao = await _movimentacaoServico.Sacar(id, requisicao.Valor);
        return StatusCode(StatusCodes.Status201Created, operacao);
    }

    // rota própria: a transferência envolve duas contas, não pertence a nenhuma delas
    [HttpPost("api/transferencias")]
    [ProducesResponseType(typeof(TransferenciaResposta), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<TransferenciaResposta>> Transferir(TransferenciaRequisicao requisicao)
    {
        var transferencia = await _movimentacaoServico.Transferir(requisicao);
        return StatusCode(StatusCodes.Status201Created, transferencia);
    }

    [HttpGet("api/contas/{id:int}/extrato")]
    [ProducesResponseType(typeof(ExtratoResposta), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ExtratoResposta>> ObterExtrato(
        int id,
        [FromQuery] DateTime? de,
        [FromQuery] DateTime? ate,
        [FromQuery] TipoTransacao? tipo)
    {
        return Ok(await _movimentacaoServico.ObterExtrato(id, de, ate, tipo));
    }
}
