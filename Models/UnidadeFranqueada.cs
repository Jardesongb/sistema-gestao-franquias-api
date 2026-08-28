using System.ComponentModel.DataAnnotations;

namespace AulaBackend.Api.Models;

public class UnidadeFranqueada
{
    public int Id { get; set; }

    [Required, MaxLength(150)]
    public string NomeUnidade { get; set; } = string.Empty;

    [Required, MaxLength(18)]
    public string CNPJ { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string ResponsavelFranqueado { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(20)]
    public string Telefone { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string Endereco { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Cidade { get; set; } = string.Empty;

    [Required, MaxLength(2)]
    public string UF { get; set; } = string.Empty;

    public StatusUnidade Status { get; set; } = StatusUnidade.Ativa;

    public DateTime DataInicioContrato { get; set; } = DateTime.UtcNow;

    public int FranqueadoraId { get; set; }
    public Franqueadora? Franqueadora { get; set; }

    public ICollection<Estoque> Estoques { get; set; } = new List<Estoque>();
    public ICollection<Venda> Vendas { get; set; } = new List<Venda>();
    public ICollection<Royalty> Royalties { get; set; } = new List<Royalty>();
    public ICollection<ChamadoSuporte> Chamados { get; set; } = new List<ChamadoSuporte>();
}