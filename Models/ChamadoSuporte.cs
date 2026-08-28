using System.ComponentModel.DataAnnotations;

namespace AulaBackend.Api.Models;

public class ChamadoSuporte
{
    public int Id { get; set; }

    public int UnidadeFranqueadaId { get; set; }
    public UnidadeFranqueada? UnidadeFranqueada { get; set; }

    [Required, MaxLength(150)]
    public string Titulo { get; set; } = string.Empty;

    [Required, MaxLength(1000)]
    public string Descricao { get; set; } = string.Empty;

    [MaxLength(80)]
    public string Categoria { get; set; } = "Operacional";

    public PrioridadeChamado Prioridade { get; set; } = PrioridadeChamado.Media;
    public StatusChamado Status { get; set; } = StatusChamado.Aberto;

    public DateTime DataAbertura { get; set; } = DateTime.UtcNow;
    public DateTime? DataEncerramento { get; set; }
}