namespace BancoAula.Api.Excecoes;

public class ExcecaoValidacao : ExcecaoApi
{
    public ExcecaoValidacao(string mensagem)
        : base(mensagem, StatusCodes.Status400BadRequest)
    {
    }
}
