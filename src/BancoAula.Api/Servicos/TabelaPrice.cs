namespace BancoAula.Api.Servicos;

// Tabela Price: todas as parcelas têm o mesmo valor
public static class TabelaPrice
{
    // Parcela = V × i / (1 − (1 + i)^−n), arredondada para 2 casas
    public static decimal CalcularParcela(decimal valor, decimal taxa, int quantidadeParcelas)
    {
        // (1 + i)^n multiplicado em decimal: Math.Pow só trabalha com double e perde precisão
        decimal fator = 1m;
        for (int i = 0; i < quantidadeParcelas; i++)
            fator *= 1 + taxa;

        // (1 + i)^−n é o mesmo que 1 / (1 + i)^n
        var parcela = valor * taxa / (1 - 1 / fator);

        // arredondamento "de escola": 0,005 vira 0,01
        return Math.Round(parcela, 2, MidpointRounding.AwayFromZero);
    }
}
