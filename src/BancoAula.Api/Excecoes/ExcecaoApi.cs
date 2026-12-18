namespace BancoAula.Api.Excecoes;

// Classe base das exceções de negócio: cada uma já sabe qual Status Code o middleware deve devolver
public abstract class ExcecaoApi : Exception
{
    public int CodigoStatus { get; }

    protected ExcecaoApi(string mensagem, int codigoStatus) : base(mensagem)
    {
        CodigoStatus = codigoStatus;
    }
}
