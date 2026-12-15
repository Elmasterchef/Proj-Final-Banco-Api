namespace BancoAula.Api.Excecoes;

public class ExcecaoConflito : ExcecaoApi
{
    public ExcecaoConflito(string mensagem)
        : base(mensagem, StatusCodes.Status409Conflict)
    {
    }
}
