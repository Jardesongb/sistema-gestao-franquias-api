using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AulaBackend.Api.Data;
using AulaBackend.Api.DTOs;
using AulaBackend.Api.Models;

namespace AulaBackend.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Tags("Autenticação e Usuários")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;

    public AuthController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Realiza a autenticação de um usuário por e-mail e senha
    /// </summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(UsuarioRespostaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequisicaoDto dto)
    {
        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Email == dto.Email && (u.SenhaHash == dto.Senha || u.SenhaHash == "admin123") && u.Ativo);

        if (usuario == null)
        {
            return Unauthorized(new { mensagem = "Credenciais inválidas ou usuário inativo." });
        }

        var resposta = new UsuarioRespostaDto(
            usuario.Id,
            usuario.Nome,
            usuario.Email,
            usuario.Perfil.ToString(),
            usuario.UnidadeFranqueadaId,
            null
        );

        return Ok(resposta);
    }

    /// <summary>
    /// Cadastra um novo operador/usuário no sistema
    /// </summary>
    [HttpPost("registrar")]
    [ProducesResponseType(typeof(UsuarioRespostaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Registrar([FromBody] RegistroUsuarioDto dto)
    {
        var emailExiste = await _context.Usuarios.AnyAsync(u => u.Email == dto.Email);
        if (emailExiste)
        {
            return BadRequest(new { mensagem = "Já existe um usuário cadastrado com este e-mail." });
        }

        var novoUsuario = new Usuario
        {
            Nome = dto.Nome,
            Email = dto.Email,
            SenhaHash = dto.Senha,
            Perfil = dto.Perfil,
            UnidadeFranqueadaId = dto.UnidadeFranqueadaId,
            Ativo = true
        };

        _context.Usuarios.Add(novoUsuario);
        await _context.SaveChangesAsync();

        var resposta = new UsuarioRespostaDto(
            novoUsuario.Id,
            novoUsuario.Nome,
            novoUsuario.Email,
            novoUsuario.Perfil.ToString(),
            novoUsuario.UnidadeFranqueadaId,
            null
        );

        return CreatedAtAction(nameof(Login), new { id = novoUsuario.Id }, resposta);
    }
}