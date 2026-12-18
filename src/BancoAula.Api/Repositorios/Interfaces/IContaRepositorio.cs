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

    // usado na análise de crédito do empréstimo
    Task<decimal> SomarSaldoContasAtivas(int clienteId);

    // conta não é apagada, só encerrada (Ativa = false); por isso não há Remover
    void Adicionar(Conta conta);
    Task Salvar();
}
