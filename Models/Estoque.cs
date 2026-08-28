using System.ComponentModel.DataAnnotations;

namespace AulaBackend.Api.Models;

public class Estoque
{
    public int Id { get; set; }

    public int UnidadeFranqueadaId { get; set; }
    public UnidadeFranqueada? UnidadeFranqueada { get; set; }

    public int ProdutoId { get; set; }
    public Produto? Produto { get; set; }

    public int QuantidadeAtual { get; set; } = 0;
    public int QuantidadeMinima { get; set; } = 5;

    public DateTime UltimaAtualizacao { get; set; } = DateTime.UtcNow;
}