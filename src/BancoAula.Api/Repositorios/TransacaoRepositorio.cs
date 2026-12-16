using BancoAula.Api.Dados;
using BancoAula.Api.Modelos.Entidades;
using BancoAula.Api.Modelos.Enumeradores;
using BancoAula.Api.Repositorios.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Repositorios;

public class TransacaoRepositorio : ITransacaoRepositorio
{
    private readonly BancoContexto _contexto;

    public TransacaoRepositorio(BancoContexto contexto)
    {
        _contexto = contexto;
    }

    public Task<List<Transacao>> ListarPorConta(int contaId, DateTime? de, DateTime? ate, TipoTransacao? tipo)
    {
        // o filtro vira WHERE no SQL: só as transações pedidas saem do banco
        var consulta = _contexto.Transacoes.Where(t => t.ContaId == contaId);

        if (de.HasValue)
            consulta = consulta.Where(t => t.DataHora >= de.Value.Date);

        // período inclusivo: "até 15/12" pega tudo antes da meia-noite do dia 16
        if (ate.HasValue)
        {
            var fim = ate.Value.Date.AddDays(1);
            consulta = consulta.Where(t => t.DataHora < fim);
        }

        if (tipo.HasValue)
            consulta = consulta.Where(t => t.Tipo == tipo);

        // a mais recente primeiro, como num extrato de banco
        return consulta
            .OrderByDescending(t => t.DataHora)
            .ThenByDescending(t => t.Id)
            .ToListAsync();
    }
}
