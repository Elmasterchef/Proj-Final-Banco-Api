namespace BancoAula.Api.Excecoes;

public class ExcecaoNaoEncontrado : ExcecaoApi
{
    public ExcecaoNaoEncontrado(string mensagem)
        : base(mensagem, StatusCodes.Status404NotFound)
    {
    }
}
