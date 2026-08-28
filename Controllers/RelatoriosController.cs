using AulaBackend.Api.DTOs;
using AulaBackend.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AulaBackend.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Tags("Relatórios e Indicadores")]
public class RelatoriosController : ControllerBase
{
    private readonly IFranquiaService _service;

    public RelatoriosController(IFranquiaService service)
    {
        _service = service;
    }

    [HttpGet("ranking-faturamento")]
    public async Task<ActionResult<IEnumerable<RankingFaturamentoDTO>>> RankingFaturamento()
    {
        var ranking = await _service.ObterRankingFaturamentoAsync();
        return Ok(ranking);
    }

    [HttpGet("royalties/unidade/{unidadeId:int}")]
    public async Task<ActionResult<RelatorioRoyaltiesDTO>> CalcularRoyalties(int unidadeId, [FromQuery] int mes, [FromQuery] int ano)
    {
        try
        {
            var relatorio = await _service.CalcularRoyaltiesUnidadeAsync(unidadeId, mes, ano);
            return Ok(relatorio);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}