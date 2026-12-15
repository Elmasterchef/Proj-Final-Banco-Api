using BancoAula.Api.Modelos.Entidades;

namespace BancoAula.Api.Dtos;

// o que a API devolve sobre uma agência (sem a lista de contas)
public class AgenciaResposta
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Cidade { get; set; } = string.Empty;

    public static AgenciaResposta De(Agencia agencia)
    {
        return new AgenciaResposta
        {
            Id = agencia.Id,
            Nome = agencia.Nome,
            Cidade = agencia.Cidade
        };
    }
}
