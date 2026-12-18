namespace BancoAula.Api.Excecoes;

public class ExcecaoRegraNegocio : ExcecaoApi
{
    public ExcecaoRegraNegocio(string mensagem)
        : base(mensagem, StatusCodes.Status422UnprocessableEntity)
    {
    }
}
