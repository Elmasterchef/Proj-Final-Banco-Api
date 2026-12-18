using BancoAula.Api.Dados;
using BancoAula.Api.Modelos.Entidades;
using BancoAula.Api.Modelos.Enumeradores;
using BancoAula.Api.Repositorios.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Repositorios;

public class ContaRepositorio : IContaRepositorio
{
    private readonly BancoContexto _contexto;

    public ContaRepositorio(BancoContexto contexto)
    {
        _contexto = contexto;
    }

    public Task<List<Conta>> Listar(int? clienteId, int? agenciaId, TipoConta? tipo, bool? ativa)
    {
        // o IQueryable só monta a consulta; o SQL é executado uma única vez no ToListAsync
        var consulta = _contexto.Contas.AsQueryable();

        if (clienteId.HasValue)
            consulta = consulta.Where(c => c.ClienteId == clienteId);

        if (agenciaId.HasValue)
            consulta = consulta.Where(c => c.AgenciaId == agenciaId);

        if (tipo.HasValue)
            consulta = consulta.Where(c => c.Tipo == tipo);

        if (ativa.HasValue)
            consulta = consulta.Where(c => c.Ativa == ativa);

        return consulta.OrderBy(c => c.Id).ToListAsync();
    }

    public Task<Conta?> ObterPorId(int id)
    {
        return _contexto.Contas.FirstOrDefaultAsync(c => c.Id == id);
    }

    public Task<Conta?> ObterComClienteEAgencia(int id)
    {
        return _contexto.Contas
            .Include(c => c.Cliente)
            .Include(c => c.Agencia)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public Task<bool> NumeroExiste(string numero)
    {
        return _contexto.Contas.AnyAsync(c => c.Numero == numero);
    }

    public Task<decimal> SomarSaldoContasAtivas(int clienteId)
    {
        // a soma é feita no SQL (SELECT SUM): as contas não são trazidas para a memória
        return _contexto.Contas
            .Where(c => c.ClienteId == clienteId && c.Ativa)
            .SumAsync(c => c.Saldo);
    }

    public void Adicionar(Conta conta)
    {
        _contexto.Contas.Add(conta);
    }

    public Task Salvar()
    {
        return _contexto.SaveChangesAsync();
    }
}
