namespace BancoAula.Api.Modelos.Entidades;

public class Agencia
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Cidade { get; set; } = string.Empty;

    // navegação: as contas que pertencem a esta agência (não vira coluna)
    public List<Conta> Contas { get; set; } = new();
}
