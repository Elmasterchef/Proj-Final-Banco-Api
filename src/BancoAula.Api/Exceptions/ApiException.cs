namespace BancoAula.Api.Exceptions;

// Classe base das exceções de negócio: cada uma já sabe qual Status Code o middleware deve devolver
public abstract class ApiException : Exception
{
    public int StatusCode { get; }

    protected ApiException(string mensagem, int statusCode) : base(mensagem)
    {
        StatusCode = statusCode;
    }
}
