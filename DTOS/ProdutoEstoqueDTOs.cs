using System.ComponentModel.DataAnnotations;
using AulaBackend.Api.Models;

namespace AulaBackend.Api.DTOs;

public record CriarProdutoDTO(
    [Required, MaxLength(120)] string Nome,
    string Descricao,
    [Required, MaxLength(60)] string Categoria,
    [Range(0.01, 1000000.0)] decimal PrecoBase,
    int? FornecedorId
);

public record MovimentarEstoqueDTO(
    [Required] int UnidadeFranqueadaId,
    [Required] int ProdutoId,
    [Range(1, 100000)] int Quantidade,
    TipoMovimentacaoEstoque Tipo
);

public record EstoqueResponseDTO(
    int Id,
    int UnidadeFranqueadaId,
    string NomeUnidade,
    int ProdutoId,
    string NomeProduto,
    int QuantidadeAtual,
    int QuantidadeMinima,
    bool AbaixoDoMinimo,
    DateTime UltimaAtualizacao
);