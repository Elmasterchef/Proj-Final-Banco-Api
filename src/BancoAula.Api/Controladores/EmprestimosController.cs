using BancoAula.Api.Dtos;
using BancoAula.Api.Modelos.Enumeradores;
using BancoAula.Api.Servicos.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BancoAula.Api.Controladores;

[ApiController]
[Route("api/emprestimos")]
[Produces("application/json")]
public class EmprestimosController : ControllerBase
{
    private readonly IEmprestimoServico _emprestimoServico;

    public EmprestimosController(IEmprestimoServico emprestimoServico)
    {
        _emprestimoServico = emprestimoServico;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<EmprestimoResposta>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<EmprestimoResposta>>> Listar(
        [FromQuery] int? clienteId,
        [FromQuery] StatusEmprestimo? status)
    {
        return Ok(await _emprestimoServico.Listar(clienteId, status));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(EmprestimoDetalheResposta), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EmprestimoDetalheResposta>> ObterPorId(int id)
    {
        return Ok(await _emprestimoServico.ObterPorId(id));
    }

    // 201 também quando recusado: a solicitação foi registrada com o resultado da análise
    [HttpPost]
    [ProducesResponseType(typeof(EmprestimoDetalheResposta), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<EmprestimoDetalheResposta>> Solicitar(SolicitarEmprestimoRequisicao requisicao)
    {
        var emprestimo = await _emprestimoServico.Solicitar(requisicao);
        return CreatedAtAction(nameof(ObterPorId), new { id = emprestimo.Id }, emprestimo);
    }

    // 200: o pagamento não cria recurso, muda o estado de uma parcela que já existe
    [HttpPost("{id:int}/parcelas/{numero:int}/pagamento")]
    [ProducesResponseType(typeof(PagamentoParcelaResposta), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<PagamentoParcelaResposta>> PagarParcela(int id, int numero)
    {
        return Ok(await _emprestimoServico.PagarParcela(id, numero));
    }
}
