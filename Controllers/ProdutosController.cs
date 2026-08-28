using AulaBackend.Api.DTOs;
using AulaBackend.Api.Models;
using AulaBackend.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AulaBackend.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Tags("Produtos e Serviços")]
public class ProdutosController : ControllerBase
{
    private readonly IFranquiaService _service;

    public ProdutosController(IFranquiaService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Produto>>> Listar([FromQuery] string? categoria, [FromQuery] StatusProduto? status)
    {
        var produtos = await _service.ListarProdutosAsync(categoria, status);
        return Ok(produtos);
    }

    [HttpPost]
    public async Task<ActionResult<Produto>> Criar([FromBody] CriarProdutoDTO dto)
    {
        var produto = await _service.CriarProdutoAsync(dto);
        return Created($"api/produtos/{produto.Id}", produto);
    }
}