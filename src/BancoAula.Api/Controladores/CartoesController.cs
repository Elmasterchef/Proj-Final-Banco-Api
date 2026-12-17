using BancoAula.Api.Dtos;
using BancoAula.Api.Servicos.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BancoAula.Api.Controladores;

[ApiController]
[Route("api/cartoes")]
[Produces("application/json")]
public class CartoesController : ControllerBase
{
    private readonly ICartaoServico _cartaoServico;

    public CartoesController(ICartaoServico cartaoServico)
    {
        _cartaoServico = cartaoServico;
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(CartaoResposta), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CartaoResposta>> ObterPorId(int id)
    {
        return Ok(await _cartaoServico.ObterPorId(id));
    }

    [HttpPost]
    [ProducesResponseType(typeof(CartaoResposta), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<CartaoResposta>> Emitir(EmitirCartaoRequisicao requisicao)
    {
        var cartao = await _cartaoServico.Emitir(requisicao);
        return CreatedAtAction(nameof(ObterPorId), new { id = cartao.Id }, cartao);
    }

    [HttpPost("{id:int}/compras")]
    [ProducesResponseType(typeof(RegistroCompraResposta), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<RegistroCompraResposta>> RegistrarCompra(int id, CompraRequisicao requisicao)
    {
        var registro = await _cartaoServico.RegistrarCompra(id, requisicao);
        return StatusCode(StatusCodes.Status201Created, registro);
    }

    [HttpGet("{id:int}/fatura")]
    [ProducesResponseType(typeof(FaturaResposta), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FaturaResposta>> ObterFatura(int id, [FromQuery] int mes, [FromQuery] int ano)
    {
        return Ok(await _cartaoServico.ObterFatura(id, mes, ano));
    }

    [HttpPost("{id:int}/faturas/pagamento")]
    [ProducesResponseType(typeof(PagamentoFaturaResposta), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<PagamentoFaturaResposta>> PagarFatura(int id, PagarFaturaRequisicao requisicao)
    {
        return Ok(await _cartaoServico.PagarFatura(id, requisicao));
    }

    // PATCH: só o status do cartão muda
    [HttpPatch("{id:int}/bloquear")]
    [ProducesResponseType(typeof(CartaoResposta), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<CartaoResposta>> Bloquear(int id)
    {
        return Ok(await _cartaoServico.Bloquear(id));
    }

    [HttpPatch("{id:int}/desbloquear")]
    [ProducesResponseType(typeof(CartaoResposta), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<CartaoResposta>> Desbloquear(int id)
    {
        return Ok(await _cartaoServico.Desbloquear(id));
    }
}
