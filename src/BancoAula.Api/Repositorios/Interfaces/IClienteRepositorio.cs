using BancoAula.Api.Modelos.Entidades;

namespace BancoAula.Api.Repositorios.Interfaces;

public interface IClienteRepositorio
{
    Task<List<Cliente>> Listar();
    Task<Cliente?> ObterPorId(int id);
    Task<bool> Existe(int id);

    // ignorarClienteId: no PUT, o CPF do próprio cliente não conta como duplicado
    Task<bool> CpfExiste(string cpf, int? ignorarClienteId = null);

    Task<bool> PossuiContas(int id);
    Task<bool> PossuiEmprestimos(int id);
    void Adicionar(Cliente cliente);
    void Remover(Cliente cliente);
    Task Salvar();
}
