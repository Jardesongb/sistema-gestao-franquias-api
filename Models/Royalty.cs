using System.ComponentModel.DataAnnotations;

namespace AulaBackend.Api.Models;

public class Royalty
{
    public int Id { get; set; }

    public int UnidadeFranqueadaId { get; set; }
    public UnidadeFranqueada? UnidadeFranqueada { get; set; }

    public int MesReferencia { get; set; }
    public int AnoReferencia { get; set; }

    public decimal FaturamentoPeriodo { get; set; }
    public decimal PercentualAplicado { get; set; }
    public decimal ValorDevido { get; set; }

    public StatusPagamentoRoyalty Status { get; set; } = StatusPagamentoRoyalty.Pendente;
    public DateTime? DataPagamento { get; set; }
    public DateTime DataGeracao { get; set; } = DateTime.UtcNow;
}