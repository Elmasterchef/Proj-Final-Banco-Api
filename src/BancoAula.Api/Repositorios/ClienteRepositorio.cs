using BancoAula.Api.Dados;
using BancoAula.Api.Modelos.Entidades;
using BancoAula.Api.Repositorios.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Repositorios;

public class ClienteRepositorio : IClienteRepositorio
{
    private readonly BancoContexto _contexto;

    public ClienteRepositorio(BancoContexto contexto)
    {
        _contexto = contexto;
    }

    public Task<List<Cliente>> Listar()
    {
        return _contexto.Clientes.OrderBy(c => c.Id).ToListAsync();
    }

    public Task<Cliente?> ObterPorId(int id)
    {
        return _contexto.Clientes.FirstOrDefaultAsync(c => c.Id == id);
    }

    public Task<bool> Existe(int id)
    {
        return _contexto.Clientes.AnyAsync(c => c.Id == id);
    }

    public Task<bool> CpfExiste(string cpf, int? ignorarClienteId = null)
    {
        return _contexto.Clientes.AnyAsync(c => c.Cpf == cpf && c.Id != ignorarClienteId);
    }

    public Task<bool> PossuiContas(int id)
    {
        return _contexto.Contas.AnyAsync(c => c.ClienteId == id);
    }

    public Task<bool> PossuiEmprestimos(int id)
    {
        return _contexto.Emprestimos.AnyAsync(e => e.ClienteId == id);
    }

    public void Adicionar(Cliente cliente)
    {
        _contexto.Clientes.Add(cliente);
    }

    public void Remover(Cliente cliente)
    {
        _contexto.Clientes.Remove(cliente);
    }

    public Task Salvar()
    {
        return _contexto.SaveChangesAsync();
    }
}
