using BancoAula.Api.Modelos.Entidades;

namespace BancoAula.Api.Dtos;

public class ClienteResposta
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Cidade { get; set; }

    public static ClienteResposta De(Cliente cliente)
    {
        return new ClienteResposta
        {
            Id = cliente.Id,
            Nome = cliente.Nome,
            Cpf = cliente.Cpf,
            Email = cliente.Email,
            Cidade = cliente.Cidade
        };
    }
}
