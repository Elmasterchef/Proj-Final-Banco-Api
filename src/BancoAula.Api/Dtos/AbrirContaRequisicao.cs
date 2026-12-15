using System.ComponentModel.DataAnnotations;
using BancoAula.Api.Modelos.Enumeradores;

namespace BancoAula.Api.Dtos;

// não tem Saldo: toda conta nasce zerada e o dinheiro só entra por depósito
public class AbrirContaRequisicao
{
    [Range(1, int.MaxValue, ErrorMessage = "Informe um cliente válido.")]
    public int ClienteId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Informe uma agência válida.")]
    public int AgenciaId { get; set; }

    // anulável para o [Required] perceber quando o tipo não foi enviado (senão viria 0 = Corrente)
    [Required(ErrorMessage = "O tipo da conta é obrigatório (Corrente, Poupanca ou Salario).")]
    [EnumDataType(typeof(TipoConta), ErrorMessage = "Tipo de conta inválido.")]
    public TipoConta? Tipo { get; set; }

    [Required(ErrorMessage = "O número da conta é obrigatório.")]
    [StringLength(20, ErrorMessage = "O número deve ter no máximo 20 caracteres.")]
    public string Numero { get; set; } = string.Empty;
}
