using BancoAula.Api.Excecoes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Intermediarios;

// Middleware global: transforma qualquer exceção em uma resposta ProblemDetails
public class TratamentoErros
{
    private readonly RequestDelegate _proximo;
    private readonly ILogger<TratamentoErros> _registrador;

    public TratamentoErros(RequestDelegate proximo, ILogger<TratamentoErros> registrador)
    {
        _proximo = proximo;
        _registrador = registrador;
    }

    // nome exigido pelo ASP.NET para executar o middleware
    public async Task InvokeAsync(HttpContext contexto)
    {
        try
        {
            await _proximo(contexto);
        }
        catch (ExcecaoApi ex)
        {
            await EscreverErro(contexto, ex.CodigoStatus, ex.Message);
        }
        catch (DbUpdateConcurrencyException)
        {
            await EscreverErro(contexto, StatusCodes.Status409Conflict,
                "Os dados foram alterados por outra operação ao mesmo tempo. Tente novamente.");
        }
        catch (Exception ex)
        {
            // o detalhe fica só no log, o cliente da API não recebe stack trace
            _registrador.LogError(ex, "Erro não tratado em {Metodo} {Caminho}", contexto.Request.Method, contexto.Request.Path);
            await EscreverErro(contexto, StatusCodes.Status500InternalServerError,
                "Ocorreu um erro inesperado. Tente novamente mais tarde.");
        }
    }

    private static Task EscreverErro(HttpContext contexto, int codigoStatus, string detalhe)
    {
        var problema = new ProblemDetails
        {
            Status = codigoStatus,
            Title = ObterTitulo(codigoStatus),
            Detail = detalhe,
            Instance = contexto.Request.Path
        };

        contexto.Response.StatusCode = codigoStatus;
        return contexto.Response.WriteAsJsonAsync(problema, options: null, contentType: "application/problem+json");
    }

    private static string ObterTitulo(int codigoStatus)
    {
        return codigoStatus switch
        {
            StatusCodes.Status400BadRequest => "Requisição inválida",
            StatusCodes.Status404NotFound => "Recurso não encontrado",
            StatusCodes.Status409Conflict => "Conflito",
            StatusCodes.Status422UnprocessableEntity => "Regra de negócio não atendida",
            _ => "Erro interno no servidor"
        };
    }
}
