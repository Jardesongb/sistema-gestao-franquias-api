using AulaBackend.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AulaBackend.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Franqueadora> Franqueadoras => Set<Franqueadora>();
    public DbSet<UnidadeFranqueada> UnidadesFranqueadas => Set<UnidadeFranqueada>();
    public DbSet<Produto> Produtos => Set<Produto>();
    public DbSet<Fornecedor> Fornecedores => Set<Fornecedor>();
    public DbSet<Estoque> Estoques => Set<Estoque>();
    public DbSet<Venda> Vendas => Set<Venda>();
    public DbSet<ItemVenda> ItensVenda => Set<ItemVenda>();
    public DbSet<Royalty> Royalties => Set<Royalty>();
    public DbSet<ChamadoSuporte> ChamadosSuporte => Set<ChamadoSuporte>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Regra de Negócio: Não permitir CNPJ duplicado em Unidades
        modelBuilder.Entity<UnidadeFranqueada>()
            .HasIndex(u => u.CNPJ)
            .IsUnique();

        // Regra de Negócio: Não permitir E-mail duplicado em Usuários[cite: 5]
        modelBuilder.Entity<Usuario>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // Relacionamentos e precisão decimal
        modelBuilder.Entity<Franqueadora>()
            .Property(f => f.PercentualRoyaltyPadrao)
            .HasColumnType("decimal(5,2)");

        modelBuilder.Entity<Produto>()
            .Property(p => p.PrecoBase)
            .HasColumnType("decimal(10,2)");

        modelBuilder.Entity<Venda>()
            .Property(v => v.ValorTotal)
            .HasColumnType("decimal(10,2)");

        modelBuilder.Entity<ItemVenda>()
            .Property(i => i.PrecoUnitario)
            .HasColumnType("decimal(10,2)");

        modelBuilder.Entity<Royalty>()
            .Property(r => r.FaturamentoPeriodo)
            .HasColumnType("decimal(10,2)");

        modelBuilder.Entity<Royalty>()
            .Property(r => r.PercentualAplicado)
            .HasColumnType("decimal(5,2)");

        modelBuilder.Entity<Royalty>()
            .Property(r => r.ValorDevido)
            .HasColumnType("decimal(10,2)");

        // Seed inicial para testes no Swagger[cite: 5]
        modelBuilder.Entity<Franqueadora>().HasData(
            new Franqueadora
            {
                Id = 1,
                RazaoSocial = "CodeFactory Franquias S.A.",
                NomeFantasia = "CodeFactory Express",
                CNPJ = "12.345.678/0001-90",
                PercentualRoyaltyPadrao = 5.0m
            }
        );

        modelBuilder.Entity<Fornecedor>().HasData(
            new Fornecedor
            {
                Id = 1,
                RazaoSocial = "Suprimentos Tech Ltda",
                CNPJ = "98.765.432/0001-10",
                Contato = "Carlos Distribuidor",
                Telefone = "(31) 3333-4444",
                Email = "contato@suprimentostech.com",
                Ativo = true
            }
        );

        modelBuilder.Entity<UnidadeFranqueada>().HasData(
            new UnidadeFranqueada
            {
                Id = 1,
                FranqueadoraId = 1,
                NomeUnidade = "Unidade Centro - BH",
                CNPJ = "11.222.333/0001-44",
                ResponsavelFranqueado = "Jardeson Gabriel",
                Email = "gestor.bh@codefactory.com",
                Telefone = "(31) 98888-7777",
                Endereco = "Av. Afonso Pena, 1500",
                Cidade = "Belo Horizonte",
                UF = "MG",
                Status = StatusUnidade.Ativa,
                DataInicioContrato = new DateTime(2026, 1, 15, 0, 0, 0, DateTimeKind.Utc)
            }
        );

        modelBuilder.Entity<Produto>().HasData(
            new Produto
            {
                Id = 1,
                FornecedorId = 1,
                Nome = "Kit Teclado e Mouse Sem Fio",
                Descricao = "Periféricos padrão para estações de atendimento",
                Categoria = "Informática",
                PrecoBase = 150.00m,
                Status = StatusProduto.Ativo
            }
        );

        modelBuilder.Entity<Estoque>().HasData(
            new Estoque
            {
                Id = 1,
                UnidadeFranqueadaId = 1,
                ProdutoId = 1,
                QuantidadeAtual = 25,
                QuantidadeMinima = 5,
                UltimaAtualizacao = new DateTime(2026, 8, 28, 0, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}