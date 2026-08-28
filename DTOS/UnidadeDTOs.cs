using System.ComponentModel.DataAnnotations;
using AulaBackend.Api.Models;

namespace AulaBackend.Api.DTOs;

public record CriarUnidadeDTO(
    [Required, MaxLength(150)] string NomeUnidade,
    [Required, MaxLength(18)] string CNPJ,
    [Required, MaxLength(100)] string ResponsavelFranqueado,
    [Required, EmailAddress] string Email,
    string Telefone,
    [Required] string Endereco,
    [Required] string Cidade,
    [Required, MaxLength(2)] string UF,
    int FranqueadoraId
);

public record AtualizarUnidadeDTO(
    string NomeUnidade,
    string ResponsavelFranqueado,
    string Email,
    string Telefone,
    string Endereco,
    string Cidade,
    string UF,
    StatusUnidade Status
);

public record UnidadeResponseDTO(
    int Id,
    string NomeUnidade,
    string CNPJ,
    string ResponsavelFranqueado,
    string Email,
    string Telefone,
    string Cidade,
    string UF,
    StatusUnidade Status,
    DateTime DataInicioContrato
);