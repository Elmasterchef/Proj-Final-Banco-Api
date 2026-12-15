namespace BancoAula.Api.Exceptions;

// é uma regra de negócio (422) com a mensagem já pronta
public class SaldoInsuficienteException : RegraNegocioException
{
    public SaldoInsuficienteException()
        : base("Saldo insuficiente.")
    {
    }
}
