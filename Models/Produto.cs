using System.ComponentModel.DataAnnotations;

namespace AulaBackend.Api.Models;

public class Produto
{
    public int Id { get; set; }

    [Required, MaxLength(120)]
    public string Nome { get; set; } = string.Empty;

    [MaxLength(250)]
    public string Descricao { get; set; } = string.Empty;

    [Required, MaxLength(60)]
    public string Categoria { get; set; } = string.Empty;

    [Range(0.01, 1000000.0)]
    public decimal PrecoBase { get; set; }

    public StatusProduto Status { get; set; } = StatusProduto.Ativo;

    public int? FornecedorId { get; set; }
    public Fornecedor? Fornecedor { get; set; }

    public ICollection<Estoque> Estoques { get; set; } = new List<Estoque>();
}