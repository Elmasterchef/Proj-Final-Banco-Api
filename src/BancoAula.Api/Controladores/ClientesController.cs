using BancoAula.Api.Dtos;
using BancoAula.Api.Servicos.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BancoAula.Api.Controladores;

[ApiController]
[Route("api/clientes")]
[Produces("application/json")]
public class ClientesController : ControllerBase
{
    private readonly IClienteServico _clienteServico;

    public ClientesController(IClienteServico clienteServico)
    {
        _clienteServico = clienteServico;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<ClienteResposta>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ClienteResposta>>> Listar()
    {
        return Ok(await _clienteServico.Listar());
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ClienteResposta), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClienteResposta>> ObterPorId(int id)
    {
        return Ok(await _clienteServico.ObterPorId(id));
    }

    [HttpPost]
    [ProducesResponseType(typeof(ClienteResposta), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ClienteResposta>> Criar(ClienteRequisicao requisicao)
    {
        var cliente = await _clienteServico.Criar(requisicao);
        return CreatedAtAction(nameof(ObterPorId), new { id = cliente.Id }, cliente);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ClienteResposta), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ClienteResposta>> Atualizar(int id, ClienteRequisicao requisicao)
    {
        return Ok(await _clienteServico.Atualizar(id, requisicao));
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Remover(int id)
    {
        await _clienteServico.Remover(id);
        return NoContent();
    }
}
