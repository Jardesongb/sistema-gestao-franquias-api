using System.ComponentModel.DataAnnotations;

namespace AulaBackend.Api.DTOs;

public record ItemVendaInputDTO(
    [Required] int ProdutoId,
    [Range(1, 10000)] int Quantidade
);

public record RegistrarVendaDTO(
    [Required] int UnidadeFranqueadaId,
    [Required, MinLength(1, ErrorMessage = "A venda deve conter ao menos um item.")] 
    List<ItemVendaInputDTO> Itens
);

public record ItemVendaResponseDTO(
    int ProdutoId,
    string NomeProduto,
    int Quantidade,
    decimal PrecoUnitario,
    decimal Subtotal
);

public record VendaResponseDTO(
    int Id,
    int UnidadeFranqueadaId,
    string NomeUnidade,
    DateTime DataVenda,
    decimal ValorTotal,
    List<ItemVendaResponseDTO> Itens
);