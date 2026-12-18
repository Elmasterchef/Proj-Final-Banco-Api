using BancoAula.Api.Dados;
using BancoAula.Api.Modelos.Entidades;
using BancoAula.Api.Repositorios.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Repositorios;

public class AgenciaRepositorio : IAgenciaRepositorio
{
    private readonly BancoContexto _contexto;

    public AgenciaRepositorio(BancoContexto contexto)
    {
        _contexto = contexto;
    }

    public Task<List<Agencia>> Listar()
    {
        return _contexto.Agencias.OrderBy(a => a.Id).ToListAsync();
    }

    public Task<Agencia?> ObterPorId(int id)
    {
        return _contexto.Agencias.FirstOrDefaultAsync(a => a.Id == id);
    }

    public Task<bool> Existe(int id)
    {
        return _contexto.Agencias.AnyAsync(a => a.Id == id);
    }

    public Task<bool> PossuiContas(int id)
    {
        return _contexto.Contas.AnyAsync(c => c.AgenciaId == id);
    }

    public void Adicionar(Agencia agencia)
    {
        _contexto.Agencias.Add(agencia);
    }

    public void Remover(Agencia agencia)
    {
        _contexto.Agencias.Remove(agencia);
    }

    public Task Salvar()
    {
        return _contexto.SaveChangesAsync();
    }
}
