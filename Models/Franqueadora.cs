using System.ComponentModel.DataAnnotations;

namespace AulaBackend.Api.Models;

public class Franqueadora
{
    public int Id { get; set; }

    [Required, MaxLength(150)]
    public string RazaoSocial { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string NomeFantasia { get; set; } = string.Empty;

    [Required, MaxLength(18)]
    public string CNPJ { get; set; } = string.Empty;

    [Range(0, 100)]
    public decimal PercentualRoyaltyPadrao { get; set; } = 5.0m;

    public ICollection<UnidadeFranqueada> Unidades { get; set; } = new List<UnidadeFranqueada>();
}