using BancoAula.Api.Dados;
using BancoAula.Api.Modelos.Entidades;
using BancoAula.Api.Modelos.Enumeradores;
using BancoAula.Api.Repositorios.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Repositorios;

public class EmprestimoRepositorio : IEmprestimoRepositorio
{
    private readonly BancoContexto _contexto;

    public EmprestimoRepositorio(BancoContexto contexto)
    {
        _contexto = contexto;
    }

    public Task<List<Emprestimo>> Listar(int? clienteId, StatusEmprestimo? status)
    {
        var consulta = _contexto.Emprestimos.AsQueryable();

        if (clienteId.HasValue)
            consulta = consulta.Where(e => e.ClienteId == clienteId);

        if (status.HasValue)
            consulta = consulta.Where(e => e.Status == status);

        return consulta.OrderBy(e => e.Id).ToListAsync();
    }

    public Task<Emprestimo?> ObterComParcelas(int id)
    {
        return _contexto.Emprestimos
            .Include(e => e.Parcelas)
            .Include(e => e.Conta)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public Task<bool> PossuiEmprestimoEmAberto(int clienteId)
    {
        return _contexto.Emprestimos
            .AnyAsync(e => e.ClienteId == clienteId && e.Status == StatusEmprestimo.Aprovado);
    }

    public void Adicionar(Emprestimo emprestimo)
    {
        // as parcelas que estiverem na lista entram junto no mesmo SaveChanges
        _contexto.Emprestimos.Add(emprestimo);
    }

    public Task Salvar()
    {
        return _contexto.SaveChangesAsync();
    }
}
