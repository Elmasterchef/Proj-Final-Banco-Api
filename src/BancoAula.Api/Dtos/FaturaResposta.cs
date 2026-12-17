namespace BancoAula.Api.Dtos;

public class FaturaResposta
{
    public int CartaoId { get; set; }
    public int Mes { get; set; }
    public int Ano { get; set; }
    public decimal Total { get; set; }
    public decimal TotalPago { get; set; }
    public decimal TotalEmAberto { get; set; }
    public List<CompraResposta> Compras { get; set; } = new();
}
