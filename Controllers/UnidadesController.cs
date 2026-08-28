using AulaBackend.Api.DTOs;
using AulaBackend.Api.Models;
using AulaBackend.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AulaBackend.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Tags("Unidades Franqueadas")]
public class UnidadesController : ControllerBase
{
    private readonly IFranquiaService _service;

    public UnidadesController(IFranquiaService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UnidadeResponseDTO>>> Listar([FromQuery] StatusUnidade? status, [FromQuery] string? busca)
    {
        var unidades = await _service.ListarUnidadesAsync(status, busca);
        return Ok(unidades);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<UnidadeResponseDTO>> ObterPorId(int id)
    {
        var unidade = await _service.ObterUnidadePorIdAsync(id);
        if (unidade == null) return NotFound(new { mensagem = "Unidade franqueada não encontrada." });
        return Ok(unidade);
    }

    [HttpPost]
    public async Task<ActionResult<UnidadeResponseDTO>> Criar([FromBody] CriarUnidadeDTO dto)
    {
        try
        {
            var novaUnidade = await _service.CriarUnidadeAsync(dto);
            return CreatedAtAction(nameof(ObterPorId), new { id = novaUnidade.Id }, novaUnidade);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, [FromBody] AtualizarUnidadeDTO dto)
    {
        var atualizado = await _service.AtualizarUnidadeAsync(id, dto);
        if (!atualizado) return NotFound(new { mensagem = "Unidade franqueada não encontrada." });
        return NoContent();
    }
}