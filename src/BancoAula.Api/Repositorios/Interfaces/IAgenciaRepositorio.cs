using BancoAula.Api.Modelos.Entidades;

namespace BancoAula.Api.Repositorios.Interfaces;

public interface IAgenciaRepositorio
{
    Task<List<Agencia>> Listar();
    Task<Agencia?> ObterPorId(int id);
    Task<bool> Existe(int id);
    Task<bool> PossuiContas(int id);

    // Adicionar e Remover só marcam a alteração; quem grava é o Salvar
    void Adicionar(Agencia agencia);
    void Remover(Agencia agencia);
    Task Salvar();
}
