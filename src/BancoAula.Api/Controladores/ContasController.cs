using BancoAula.Api.Dtos;
using BancoAula.Api.Modelos.Enumeradores;
using BancoAula.Api.Servicos.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BancoAula.Api.Controladores;

[ApiController]
[Route("api/contas")]
[Produces("application/json")]
public class ContasController : ControllerBase
{
    private readonly IContaServico _contaServico;

    public ContasController(IContaServico contaServico)
    {
        _contaServico = contaServico;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<ContaResposta>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ContaResposta>>> Listar(
        [FromQuery] int? clienteId,
        [FromQuery] int? agenciaId,
        [FromQuery] TipoConta? tipo,
        [FromQuery] bool? ativa)
    {
        return Ok(await _contaServico.Listar(clienteId, agenciaId, tipo, ativa));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ContaDetalheResposta), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ContaDetalheResposta>> ObterPorId(int id)
    {
        return Ok(await _contaServico.ObterPorId(id));
    }

    [HttpPost]
    [ProducesResponseType(typeof(ContaDetalheResposta), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ContaDetalheResposta>> Abrir(AbrirContaRequisicao requisicao)
    {
        var conta = await _contaServico.Abrir(requisicao);
        return CreatedAtAction(nameof(ObterPorId), new { id = conta.Id }, conta);
    }

    // PATCH: alteração parcial (só desativa a conta), não é remoção nem troca completa
    [HttpPatch("{id:int}/encerrar")]
    [ProducesResponseType(typeof(ContaResposta), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<ContaResposta>> Encerrar(int id)
    {
        return Ok(await _contaServico.Encerrar(id));
    }
}
