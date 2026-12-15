namespace BancoAula.Api.Exceptions;

public class RegraNegocioException : ApiException
{
    public RegraNegocioException(string mensagem)
        : base(mensagem, StatusCodes.Status422UnprocessableEntity)
    {
    }
}
