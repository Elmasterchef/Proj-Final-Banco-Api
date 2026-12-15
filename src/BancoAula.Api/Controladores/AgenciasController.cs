using BancoAula.Api.Dtos;
using BancoAula.Api.Servicos.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BancoAula.Api.Controladores;

[ApiController]
[Route("api/agencias")]
[Produces("application/json")]
public class AgenciasController : ControllerBase
{
    private readonly IAgenciaServico _agenciaServico;

    public AgenciasController(IAgenciaServico agenciaServico)
    {
        _agenciaServico = agenciaServico;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<AgenciaResposta>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<AgenciaResposta>>> Listar()
    {
        return Ok(await _agenciaServico.Listar());
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(AgenciaResposta), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AgenciaResposta>> ObterPorId(int id)
    {
        return Ok(await _agenciaServico.ObterPorId(id));
    }

    [HttpPost]
    [ProducesResponseType(typeof(AgenciaResposta), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AgenciaResposta>> Criar(AgenciaRequisicao requisicao)
    {
        var agencia = await _agenciaServico.Criar(requisicao);
        return CreatedAtAction(nameof(ObterPorId), new { id = agencia.Id }, agencia);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(AgenciaResposta), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AgenciaResposta>> Atualizar(int id, AgenciaRequisicao requisicao)
    {
        return Ok(await _agenciaServico.Atualizar(id, requisicao));
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Remover(int id)
    {
        await _agenciaServico.Remover(id);
        return NoContent();
    }
}
