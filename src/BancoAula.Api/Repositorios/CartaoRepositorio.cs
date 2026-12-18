using BancoAula.Api.Dados;
using BancoAula.Api.Modelos.Entidades;
using BancoAula.Api.Modelos.Enumeradores;
using BancoAula.Api.Repositorios.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Repositorios;

public class CartaoRepositorio : ICartaoRepositorio
{
    private readonly BancoContexto _contexto;

    public CartaoRepositorio(BancoContexto contexto)
    {
        _contexto = contexto;
    }

    public Task<Cartao?> ObterPorId(int id)
    {
        return _contexto.Cartoes.FirstOrDefaultAsync(c => c.Id == id);
    }

    public Task<Cartao?> ObterComConta(int id)
    {
        return _contexto.Cartoes
            .Include(c => c.Conta)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public Task<bool> NumeroExiste(string numero)
    {
        return _contexto.Cartoes.AnyAsync(c => c.Numero == numero);
    }

    public Task<bool> ContaPossuiCartaoAtivo(int contaId)
    {
        return _contexto.Cartoes.AnyAsync(c => c.ContaId == contaId && c.Status == StatusCartao.Ativo);
    }

    public Task<List<CompraCartao>> ListarComprasDoMes(int cartaoId, int mes, int ano)
    {
        // de 1º do mês até antes do 1º do mês seguinte: funciona para meses de 28, 30 ou 31 dias
        var inicio = new DateTime(ano, mes, 1);
        var fim = inicio.AddMonths(1);

        return _contexto.ComprasCartao
            .Where(c => c.CartaoId == cartaoId && c.DataCompra >= inicio && c.DataCompra < fim)
            .OrderBy(c => c.DataCompra)
            .ToListAsync();
    }

    public void Adicionar(Cartao cartao)
    {
        _contexto.Cartoes.Add(cartao);
    }

    public void AdicionarCompra(CompraCartao compra)
    {
        _contexto.ComprasCartao.Add(compra);
    }

    public Task Salvar()
    {
        return _contexto.SaveChangesAsync();
    }
}