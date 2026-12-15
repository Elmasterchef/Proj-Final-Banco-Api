namespace BancoAula.Api.Excecoes;

// é uma regra de negócio (422) com a mensagem já pronta
public class ExcecaoSaldoInsuficiente : ExcecaoRegraNegocio
{
    public ExcecaoSaldoInsuficiente()
        : base("Saldo insuficiente.")
    {
    }
}
