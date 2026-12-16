using BancoAula.Api.Excecoes;

namespace BancoAula.Api.Servicos;

// Regras comuns para qualquer valor em dinheiro que entra pela API
public static class ValidacaoValor
{
    public const decimal ValorMaximoPorOperacao = 1_000_000m;

    public static void ValidarValorMonetario(decimal valor)
    {
        if (valor <= 0)
            throw new ExcecaoValidacao("O valor deve ser maior que zero.");

        // o banco guarda DECIMAL(12,2): sem isso, 10,005 ficaria diferente na memória e no banco
        if (decimal.Round(valor, 2) != valor)
            throw new ExcecaoValidacao("O valor deve ter no máximo 2 casas decimais.");

        if (valor > ValorMaximoPorOperacao)
            throw new ExcecaoValidacao($"O valor máximo por operação é R$ {ValorMaximoPorOperacao:N2}.");
    }
}
