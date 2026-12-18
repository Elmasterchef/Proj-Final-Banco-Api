using BancoAula.Api.Modelos.Entidades;

namespace BancoAula.Api.Repositorios.Interfaces;

public interface ICartaoRepositorio
{
    Task<Cartao?> ObterPorId(int id);

    // traz junto a conta: o pagamento da fatura debita dela e o desbloqueio confere se está ativa
    Task<Cartao?> ObterComConta(int id);

    Task<bool> NumeroExiste(string numero);
    Task<bool> ContaPossuiCartaoAtivo(int contaId);
    Task<List<CompraCartao>> ListarComprasDoMes(int cartaoId, int mes, int ano);

    void Adicionar(Cartao cartao);
    void AdicionarCompra(CompraCartao compra);
    Task Salvar();
}