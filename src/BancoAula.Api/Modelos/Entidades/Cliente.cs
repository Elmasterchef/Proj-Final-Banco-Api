namespace BancoAula.Api.Modelos.Entidades;

public class Cliente
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;

    // texto e não número: CPF pode começar com zero e não entra em cálculo
    public string Cpf { get; set; } = string.Empty;

    public string? Email { get; set; }
    public string? Cidade { get; set; }

    public List<Conta> Contas { get; set; } = new();
    public List<Emprestimo> Emprestimos { get; set; } = new();
}
