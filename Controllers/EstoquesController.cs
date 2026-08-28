using AulaBackend.Api.DTOs;
using AulaBackend.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AulaBackend.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Tags("Estoque")]
public class EstoquesController : ControllerBase
{
    private readonly IFranquiaService _service;

    public EstoquesController(IFranquiaService service)
    {
        _service = service;
    }

    [HttpGet("unidade/{unidadeId:int}")]
    public async Task<ActionResult<IEnumerable<EstoqueResponseDTO>>> ListarPorUnidade(int unidadeId, [FromQuery] bool apenasCritico = false)
    {
        var estoque = await _service.ListarEstoqueUnidadeAsync(unidadeId, apenasCritico);
        return Ok(estoque);
    }

    [HttpPost("movimentar")]
    public async Task<IActionResult> Movimentar([FromBody] MovimentarEstoqueDTO dto)
    {
        try
        {
            await _service.MovimentarEstoqueAsync(dto);
            return Ok(new { mensagem = "Movimentação de estoque realizada com sucesso." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}