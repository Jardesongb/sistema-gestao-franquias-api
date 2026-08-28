using System.ComponentModel.DataAnnotations;
using AulaBackend.Api.Models;

namespace AulaBackend.Api.DTOs;

public record LoginRequestDTO(
    [Required, EmailAddress] string Email,
    [Required] string Senha
);

public record LoginResponseDTO(
    int Id,
    string Nome,
    string Email,
    PerfilUsuario Perfil,
    int? UnidadeFranqueadaId,
    string TokenSimulado
);

public record CriarUsuarioDTO(
    [Required, MaxLength(100)] string Nome,
    [Required, EmailAddress, MaxLength(150)] string Email,
    [Required, MinLength(6)] string Senha,
    PerfilUsuario Perfil,
    int? UnidadeFranqueadaId
);