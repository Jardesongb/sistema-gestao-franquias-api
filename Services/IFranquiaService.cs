using AulaBackend.Api.DTOs;
using AulaBackend.Api.Models;

namespace AulaBackend.Api.Services;

public interface IFranquiaService
{
    // Unidades
    Task<IEnumerable<UnidadeResponseDTO>> ListarUnidadesAsync(StatusUnidade? status = null, string? termoBusca = null);
    Task<UnidadeResponseDTO?> ObterUnidadePorIdAsync(int id);
    Task<UnidadeResponseDTO> CriarUnidadeAsync(CriarUnidadeDTO dto);
    Task<bool> AtualizarUnidadeAsync(int id, AtualizarUnidadeDTO dto);

    // Produtos & Estoque
    Task<IEnumerable<Produto>> ListarProdutosAsync(string? categoria = null, StatusProduto? status = null);
    Task<Produto> CriarProdutoAsync(CriarProdutoDTO dto);
    Task<IEnumerable<EstoqueResponseDTO>> ListarEstoqueUnidadeAsync(int unidadeId, bool apenasAbaixoMinimo = false);
    Task<bool> MovimentarEstoqueAsync(MovimentarEstoqueDTO dto);

    // Vendas (Regras de negócio principais)
    Task<VendaResponseDTO> RegistrarVendaAsync(RegistrarVendaDTO dto);
    Task<IEnumerable<VendaResponseDTO>> ListarVendasUnidadeAsync(int unidadeId, DateTime? inicio = null, DateTime? fim = null);

    // Relatórios e Royalties
    Task<IEnumerable<RankingFaturamentoDTO>> ObterRankingFaturamentoAsync();
    Task<RelatorioRoyaltiesDTO> CalcularRoyaltiesUnidadeAsync(int unidadeId, int mes, int ano);
}