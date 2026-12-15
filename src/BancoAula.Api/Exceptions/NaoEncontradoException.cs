namespace BancoAula.Api.Exceptions;

public class NaoEncontradoException : ApiException
{
    public NaoEncontradoException(string mensagem)
        : base(mensagem, StatusCodes.Status404NotFound)
    {
    }
}
