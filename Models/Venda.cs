using System.ComponentModel.DataAnnotations;

namespace AulaBackend.Api.Models;

public class Venda
{
    public int Id { get; set; }

    public int UnidadeFranqueadaId { get; set; }
    public UnidadeFranqueada? UnidadeFranqueada { get; set; }

    public DateTime DataVenda { get; set; } = DateTime.UtcNow;

    public decimal ValorTotal { get; set; }

    public ICollection<ItemVenda> Itens { get; set; } = new List<ItemVenda>();
}

public class ItemVenda
{
    public int Id { get; set; }

    public int VendaId { get; set; }
    public Venda? Venda { get; set; }

    public int ProdutoId { get; set; }
    public Produto? Produto { get; set; }

    [Range(1, 10000)]
    public int Quantidade { get; set; }

    public decimal PrecoUnitario { get; set; }

    public decimal Subtotal => Quantidade * PrecoUnitario;
}