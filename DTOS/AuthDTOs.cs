using System.ComponentModel.DataAnnotations;
using AulaBackend.Api.Models;

namespace AulaBackend.Api.DTOs;

public record LoginRequisicaoDto(
    [Required, EmailAddress] string Email,
    [Required] string Senha
);

public record RegistroUsuarioDto(
    [Required] string Nome,
    [Required, EmailAddress] string Email,
    [Required] string Senha,
    PerfilUsuario Perfil,
    int? UnidadeFranqueadaId
);

public record UsuarioRespostaDto(
    int Id,
    string Nome,
    string Email,
    string Perfil,
    int? UnidadeFranqueadaId,
    string? NomeUnidade
);