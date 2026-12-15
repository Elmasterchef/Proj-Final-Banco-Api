namespace BancoAula.Api.Exceptions;

public class ConflitoException : ApiException
{
    public ConflitoException(string mensagem)
        : base(mensagem, StatusCodes.Status409Conflict)
    {
    }
}
