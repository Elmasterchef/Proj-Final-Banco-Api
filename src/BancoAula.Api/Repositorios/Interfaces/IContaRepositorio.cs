using BancoAula.Api.Modelos.Entidades;
using BancoAula.Api.Modelos.Enumeradores;

namespace BancoAula.Api.Repositorios.Interfaces;

public interface IContaRepositorio
{
    // filtros opcionais: só é aplicado o que vier preenchido
    Task<List<Conta>> Listar(int? clienteId, int? agenciaId, TipoConta? tipo, bool? ativa);

    Task<Conta?> ObterPorId(int id);
    Task<Conta?> ObterComClienteEAgencia(int id);
    Task<bool> NumeroExiste(string numero);

    // conta não é apagada, só encerrada (Ativa = false); por isso não há Remover
    void Adicionar(Conta conta);
    Task Salvar();
}
