using BancoAula.Api.Modelos.Entidades;
using BancoAula.Api.Modelos.Enumeradores;

namespace BancoAula.Api.Repositorios.Interfaces;

public interface IEmprestimoRepositorio
{
    Task<List<Emprestimo>> Listar(int? clienteId, StatusEmprestimo? status);

    // traz junto as parcelas e a conta: o pagamento precisa das duas
    Task<Emprestimo?> ObterComParcelas(int id);

    void Adicionar(Emprestimo emprestimo);
    Task Salvar();
}
