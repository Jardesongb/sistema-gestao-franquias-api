using System.ComponentModel.DataAnnotations;

namespace AulaBackend.Api.Models;

public class Fornecedor
{
    public int Id { get; set; }

    [Required, MaxLength(150)]
    public string RazaoSocial { get; set; } = string.Empty;

    [Required, MaxLength(18)]
    public string CNPJ { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Contato { get; set; } = string.Empty;

    [MaxLength(20)]
    public string Telefone { get; set; } = string.Empty;

    [EmailAddress, MaxLength(120)]
    public string Email { get; set; } = string.Empty;

    public bool Ativo { get; set; } = true;

    public ICollection<Produto> Produtos { get; set; } = new List<Produto>();
}