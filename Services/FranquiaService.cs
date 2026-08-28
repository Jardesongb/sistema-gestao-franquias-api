using AulaBackend.Api.Data;
using AulaBackend.Api.DTOs;
using AulaBackend.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AulaBackend.Api.Services;

public class FranquiaService : IFranquiaService
{
    private readonly AppDbContext _context;

    public FranquiaService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<UnidadeResponseDTO>> ListarUnidadesAsync(StatusUnidade? status = null, string? termoBusca = null)
    {
        var query = _context.UnidadesFranqueadas.AsNoTracking().AsQueryable();

        if (status.HasValue)
            query = query.Where(u => u.Status == status.Value);

        if (!string.IsNullOrWhiteSpace(termoBusca))
        {
            string termo = termoBusca.ToLower();
            query = query.Where(u => u.NomeUnidade.ToLower().Contains(termo) ||
                                     u.Cidade.ToLower().Contains(termo) ||
                                     u.CNPJ.Contains(termo) ||
                                     u.ResponsavelFranqueado.ToLower().Contains(termo));
        }

        return await query.Select(u => new UnidadeResponseDTO(
            u.Id, u.NomeUnidade, u.CNPJ, u.ResponsavelFranqueado, u.Email, u.Telefone, u.Cidade, u.UF, u.Status, u.DataInicioContrato
        )).ToListAsync();
    }

    public async Task<UnidadeResponseDTO?> ObterUnidadePorIdAsync(int id)
    {
        var u = await _context.UnidadesFranqueadas.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return u == null ? null : new UnidadeResponseDTO(
            u.Id, u.NomeUnidade, u.CNPJ, u.ResponsavelFranqueado, u.Email, u.Telefone, u.Cidade, u.UF, u.Status, u.DataInicioContrato
        );
    }

    public async Task<UnidadeResponseDTO> CriarUnidadeAsync(CriarUnidadeDTO dto)
    {
        // Regra de Negócio: Não permitir CNPJ duplicado
        if (await _context.UnidadesFranqueadas.AnyAsync(u => u.CNPJ == dto.CNPJ))
            throw new InvalidOperationException($"Já existe uma unidade cadastrada com o CNPJ {dto.CNPJ}.");

        var unidade = new UnidadeFranqueada
        {
            NomeUnidade = dto.NomeUnidade,
            CNPJ = dto.CNPJ,
            ResponsavelFranqueado = dto.ResponsavelFranqueado,
            Email = dto.Email,
            Telefone = dto.Telefone,
            Endereco = dto.Endereco,
            Cidade = dto.Cidade,
            UF = dto.UF.ToUpper(),
            FranqueadoraId = dto.FranqueadoraId,
            Status = StatusUnidade.Ativa,
            DataInicioContrato = DateTime.UtcNow
        };

        _context.UnidadesFranqueadas.Add(unidade);
        await _context.SaveChangesAsync();

        return new UnidadeResponseDTO(
            unidade.Id, unidade.NomeUnidade, unidade.CNPJ, unidade.ResponsavelFranqueado,
            unidade.Email, unidade.Telefone, unidade.Cidade, unidade.UF, unidade.Status, unidade.DataInicioContrato
        );
    }

    public async Task<bool> AtualizarUnidadeAsync(int id, AtualizarUnidadeDTO dto)
    {
        var unidade = await _context.UnidadesFranqueadas.FindAsync(id);
        if (unidade == null) return false;

        unidade.NomeUnidade = dto.NomeUnidade;
        unidade.ResponsavelFranqueado = dto.ResponsavelFranqueado;
        unidade.Email = dto.Email;
        unidade.Telefone = dto.Telefone;
        unidade.Endereco = dto.Endereco;
        unidade.Cidade = dto.Cidade;
        unidade.UF = dto.UF.ToUpper();
        unidade.Status = dto.Status;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<Produto>> ListarProdutosAsync(string? categoria = null, StatusProduto? status = null)
    {
        var query = _context.Produtos.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(categoria))
            query = query.Where(p => p.Categoria.ToLower() == categoria.ToLower());
        if (status.HasValue)
            query = query.Where(p => p.Status == status.Value);

        return await query.ToListAsync();
    }

    public async Task<Produto> CriarProdutoAsync(CriarProdutoDTO dto)
    {
        var produto = new Produto
        {
            Nome = dto.Nome,
            Descricao = dto.Descricao,
            Categoria = dto.Categoria,
            PrecoBase = dto.PrecoBase,
            FornecedorId = dto.FornecedorId,
            Status = StatusProduto.Ativo
        };

        _context.Produtos.Add(produto);
        await _context.SaveChangesAsync();
        return produto;
    }

    public async Task<IEnumerable<EstoqueResponseDTO>> ListarEstoqueUnidadeAsync(int unidadeId, bool apenasAbaixoMinimo = false)
    {
        var query = _context.Estoques
            .Include(e => e.Produto)
            .Include(e => e.UnidadeFranqueada)
            .Where(e => e.UnidadeFranqueadaId == unidadeId);

        if (apenasAbaixoMinimo)
            query = query.Where(e => e.QuantidadeAtual <= e.QuantidadeMinima);

        return await query.Select(e => new EstoqueResponseDTO(
            e.Id,
            e.UnidadeFranqueadaId,
            e.UnidadeFranqueada!.NomeUnidade,
            e.ProdutoId,
            e.Produto!.Nome,
            e.QuantidadeAtual,
            e.QuantidadeMinima,
            e.QuantidadeAtual <= e.QuantidadeMinima,
            e.UltimaAtualizacao
        )).ToListAsync();
    }

    public async Task<bool> MovimentarEstoqueAsync(MovimentarEstoqueDTO dto)
    {
        var estoque = await _context.Estoques.FirstOrDefaultAsync(
            e => e.UnidadeFranqueadaId == dto.UnidadeFranqueadaId && e.ProdutoId == dto.ProdutoId
        );

        if (estoque == null)
        {
            if (dto.Tipo == TipoMovimentacaoEstoque.Saida || dto.Tipo == TipoMovimentacaoEstoque.Venda)
                throw new InvalidOperationException("Não é possível realizar saída de um produto sem registro de estoque.");

            estoque = new Estoque
            {
                UnidadeFranqueadaId = dto.UnidadeFranqueadaId,
                ProdutoId = dto.ProdutoId,
                QuantidadeAtual = 0,
                QuantidadeMinima = 5,
                UltimaAtualizacao = DateTime.UtcNow
            };
            _context.Estoques.Add(estoque);
        }

        if (dto.Tipo == TipoMovimentacaoEstoque.Entrada)
            estoque.QuantidadeAtual += dto.Quantidade;
        else if (dto.Tipo == TipoMovimentacaoEstoque.Saida || dto.Tipo == TipoMovimentacaoEstoque.Venda)
        {
            // Regra de Negócio: Impedir saldo negativo
            if (estoque.QuantidadeAtual < dto.Quantidade)
                throw new InvalidOperationException($"Estoque insuficiente. Saldo atual: {estoque.QuantidadeAtual}, solicitado: {dto.Quantidade}.");

            estoque.QuantidadeAtual -= dto.Quantidade;
        }
        else if (dto.Tipo == TipoMovimentacaoEstoque.Ajuste)
            estoque.QuantidadeAtual = dto.Quantidade;

        estoque.UltimaAtualizacao = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<VendaResponseDTO> RegistrarVendaAsync(RegistrarVendaDTO dto)
    {
        // Regra de Negócio: Unidade deve existir e estar Ativa
        var unidade = await _context.UnidadesFranqueadas.FindAsync(dto.UnidadeFranqueadaId)
            ?? throw new InvalidOperationException("Unidade franqueada não encontrada.");

        if (unidade.Status != StatusUnidade.Ativa)
            throw new InvalidOperationException("Unidade inativa ou em implantação não pode registrar vendas.");

        // Regra de Negócio: Pelo menos um item
        if (dto.Itens == null || !dto.Itens.Any())
            throw new InvalidOperationException("A venda deve conter pelo menos um item.");

        var venda = new Venda
        {
            UnidadeFranqueadaId = dto.UnidadeFranqueadaId,
            DataVenda = DateTime.UtcNow,
            ValorTotal = 0
        };

        decimal totalVenda = 0;
        var itensResponse = new List<ItemVendaResponseDTO>();

        foreach (var itemDto in dto.Itens)
        {
            var produto = await _context.Produtos.FindAsync(itemDto.ProdutoId)
                ?? throw new InvalidOperationException($"Produto ID {itemDto.ProdutoId} não encontrado.");

            if (produto.Status != StatusProduto.Ativo)
                throw new InvalidOperationException($"O produto '{produto.Nome}' está inativo para comercialização.");

            var estoque = await _context.Estoques.FirstOrDefaultAsync(
                e => e.UnidadeFranqueadaId == dto.UnidadeFranqueadaId && e.ProdutoId == itemDto.ProdutoId
            );

            // Regra de Negócio: Baixa no estoque e impedimento de saldo negativo
            if (estoque == null || estoque.QuantidadeAtual < itemDto.Quantidade)
            {
                int saldo = estoque?.QuantidadeAtual ?? 0;
                throw new InvalidOperationException($"Estoque insuficiente para o produto '{produto.Nome}'. Saldo disponível: {saldo}.");
            }

            estoque.QuantidadeAtual -= itemDto.Quantidade;
            estoque.UltimaAtualizacao = DateTime.UtcNow;

            decimal subtotal = itemDto.Quantidade * produto.PrecoBase;
            totalVenda += subtotal;

            var itemVenda = new ItemVenda
            {
                ProdutoId = itemDto.ProdutoId,
                Quantidade = itemDto.Quantidade,
                PrecoUnitario = produto.PrecoBase
            };
            venda.Itens.Add(itemVenda);

            itensResponse.Add(new ItemVendaResponseDTO(
                produto.Id, produto.Nome, itemDto.Quantidade, produto.PrecoBase, subtotal
            ));
        }

        venda.ValorTotal = totalVenda;
        _context.Vendas.Add(venda);
        await _context.SaveChangesAsync();

        return new VendaResponseDTO(
            venda.Id, unidade.Id, unidade.NomeUnidade, venda.DataVenda, venda.ValorTotal, itensResponse
        );
    }

    public async Task<IEnumerable<VendaResponseDTO>> ListarVendasUnidadeAsync(int unidadeId, DateTime? inicio = null, DateTime? fim = null)
    {
        var query = _context.Vendas
            .Include(v => v.UnidadeFranqueada)
            .Include(v => v.Itens).ThenInclude(i => i.Produto)
            .Where(v => v.UnidadeFranqueadaId == unidadeId);

        if (inicio.HasValue) query = query.Where(v => v.DataVenda >= inicio.Value);
        if (fim.HasValue) query = query.Where(v => v.DataVenda <= fim.Value);

        return await query.Select(v => new VendaResponseDTO(
            v.Id,
            v.UnidadeFranqueadaId,
            v.UnidadeFranqueada!.NomeUnidade,
            v.DataVenda,
            v.ValorTotal,
            v.Itens.Select(i => new ItemVendaResponseDTO(
                i.ProdutoId, i.Produto!.Nome, i.Quantidade, i.PrecoUnitario, i.Quantidade * i.PrecoUnitario
            )).ToList()
        )).ToListAsync();
    }

    public async Task<IEnumerable<RankingFaturamentoDTO>> ObterRankingFaturamentoAsync()
    {
        return await _context.Vendas
            .Include(v => v.UnidadeFranqueada)
            .GroupBy(v => new { v.UnidadeFranqueadaId, v.UnidadeFranqueada!.NomeUnidade })
            .Select(g => new RankingFaturamentoDTO(
                g.Key.UnidadeFranqueadaId,
                g.Key.NomeUnidade,
                g.Sum(v => v.ValorTotal),
                g.Count()
            ))
            .OrderByDescending(r => r.TotalFaturado)
            .ToListAsync();
    }

    public async Task<RelatorioRoyaltiesDTO> CalcularRoyaltiesUnidadeAsync(int unidadeId, int mes, int ano)
    {
        var unidade = await _context.UnidadesFranqueadas
            .Include(u => u.Franqueadora)
            .FirstOrDefaultAsync(u => u.Id == unidadeId)
            ?? throw new InvalidOperationException("Unidade não encontrada.");

        var totalFaturado = await _context.Vendas
            .Where(v => v.UnidadeFranqueadaId == unidadeId &&
                        v.DataVenda.Month == mes &&
                        v.DataVenda.Year == ano)
            .SumAsync(v => v.ValorTotal);

        decimal percentual = unidade.Franqueadora?.PercentualRoyaltyPadrao ?? 5.0m;
        decimal valorRoyalty = totalFaturado * (percentual / 100m);

        return new RelatorioRoyaltiesDTO(
            unidade.Id, unidade.NomeUnidade, mes, ano, totalFaturado, percentual, valorRoyalty
        );
    }
}