using AulaBackend.Api.DTOs;
using AulaBackend.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AulaBackend.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Tags("Vendas")]
public class VendasController : ControllerBase
{
    private readonly IFranquiaService _service;

    public VendasController(IFranquiaService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<ActionResult<VendaResponseDTO>> RegistrarVenda([FromBody] RegistrarVendaDTO dto)
    {
        try
        {
            var venda = await _service.RegistrarVendaAsync(dto);
            return Created($"api/vendas/{venda.Id}", venda);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpGet("unidade/{unidadeId:int}")]
    public async Task<ActionResult<IEnumerable<VendaResponseDTO>>> ListarPorUnidade(int unidadeId, [FromQuery] DateTime? inicio, [FromQuery] DateTime? fim)
    {
        var vendas = await _service.ListarVendasUnidadeAsync(unidadeId, inicio, fim);
        return Ok(vendas);
    }
}