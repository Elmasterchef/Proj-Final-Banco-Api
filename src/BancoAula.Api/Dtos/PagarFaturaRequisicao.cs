using System.ComponentModel.DataAnnotations;

namespace BancoAula.Api.Dtos;

public class PagarFaturaRequisicao
{
    [Range(1, 12, ErrorMessage = "Informe um mês entre 1 e 12.")]
    public int Mes { get; set; }

    [Range(2000, 2100, ErrorMessage = "Informe um ano válido.")]
    public int Ano { get; set; }
}
