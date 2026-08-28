namespace AulaBackend.Api.DTOs;

public record RankingFaturamentoDTO(
    int UnidadeId,
    string NomeUnidade,
    decimal TotalFaturado,
    int TotalVendas
);

public record RelatorioRoyaltiesDTO(
    int UnidadeId,
    string NomeUnidade,
    int Mes,
    int Ano,
    decimal Faturamento,
    decimal Percentual,
    decimal ValorRoyaltyDevido
);