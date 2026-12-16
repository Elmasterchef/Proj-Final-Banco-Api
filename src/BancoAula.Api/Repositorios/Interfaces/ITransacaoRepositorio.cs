using BancoAula.Api.Modelos.Entidades;
using BancoAula.Api.Modelos.Enumeradores;

namespace BancoAula.Api.Repositorios.Interfaces;

public interface ITransacaoRepositorio
{
    Task<List<Transacao>> ListarPorConta(int contaId, DateTime? de, DateTime? ate, TipoTransacao? tipo);
}
