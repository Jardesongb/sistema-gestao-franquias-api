namespace AulaBackend.Api.Models;

public enum PerfilUsuario
{
    AdminFranqueadora = 1,
    GestorUnidade = 2,
    Operador = 3
}

public enum StatusUnidade
{
    Ativa = 1,
    Inativa = 2,
    EmImplantacao = 3
}

public enum StatusProduto
{
    Ativo = 1,
    Inativo = 2
}

public enum TipoMovimentacaoEstoque
{
    Entrada = 1,
    Saida = 2,
    Ajuste = 3,
    Venda = 4
}

public enum StatusPagamentoRoyalty
{
    Pendente = 1,
    Pago = 2,
    Cancelado = 3
}

public enum PrioridadeChamado
{
    Baixa = 1,
    Media = 2,
    Alta = 3,
    Urgente = 4
}

public enum StatusChamado
{
    Aberto = 1,
    EmAndamento = 2,
    Resolvido = 3,
    Cancelado = 4
}