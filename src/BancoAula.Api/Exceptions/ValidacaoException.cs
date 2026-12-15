namespace BancoAula.Api.Exceptions;

public class ValidacaoException : ApiException
{
    public ValidacaoException(string mensagem)
        : base(mensagem, StatusCodes.Status400BadRequest)
    {
    }
}
