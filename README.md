# 🏢 Sistema de Gestão de Franquias - Web API

Uma Web API RESTful desenvolvida em **.NET 10 (C#)** e **Entity Framework Core**, projetada para a gestão integrada, operacional e financeira de uma rede de franqueadoras e unidades franqueadas. A solução abrange desde o controle de inventário e vendas descentralizadas até a apuração de regras de negócio complexas, como o cálculo automatizado de *royalties* e prevenção de estoque negativo.

---

## 🎯 Objetivo do Projeto

O objetivo principal desta aplicação é centralizar a governança de franquias, oferecendo serviços padronizados de back-end com persistência relacional para:
- **Gestão Cadastral e de Integridade:** Controle centralizado de Franqueadoras, Unidades Franqueadas, Usuários e Fornecedores homologados, com validação de unicidade de dados (CNPJ e E-mail).
- **Catálogo e Estoque Descentralizado:** Manutenção de catálogo global de produtos com gestão individualizada de saldo e níveis mínimos por unidade.
- **Processamento de Vendas Transacional:** Registro atômico de pedidos de venda com cálculo automático de totais e baixa sincronizada em tempo real no estoque da filial correspondente.
- **Regras de Negócio e Financeiro:** Apuração automatizada de *royalties* mensais com base no faturamento bruto e percentual contratual da franqueadora, além de relatórios analíticos de faturamento por unidade.
- **Monitoramento e Auditoria:** Middleware customizado para rastreamento de requisições HTTP e endpoint de verificação de integridade operacional (*Health Check*).

---

## 🛠️ Tecnologias Utilizadas

- **Plataforma / Linguagem:** .NET 10 & C# 13
- **Framework Web:** ASP.NET Core Web API (Controllers Architecture)
- **Mapeamento Objeto-Relacional (ORM):** Entity Framework Core 10
- **Banco de Dados:** SQLite (com suporte a WAL - *Write-Ahead Logging*)
- **Documentação e Interface Interativa:** OpenAPI 3.1 & Swagger UI
- **Auditoria e Logs:** Middleware ASP.NET Core & Microsoft Extensions Logging
- **Versionamento:** Git com padronização de commits (Conventional Commits)

---

## 🏗️ Arquitetura do Sistema

O projeto adota uma arquitetura em camadas orientada a serviços e injeção de dependência:

```text
Projeto/
├── Controllers/         # Endpoints RESTful e roteamento HTTP
│   ├── EstoquesController.cs
│   ├── ProdutosController.cs
│   ├── RelatoriosController.cs
│   ├── UnidadesController.cs
│   └── VendasController.cs
├── Data/                # Contexto do banco de dados e mapeamento relacional
│   └── AppDbContext.cs
├── DTOs/                # Objetos de transferência de dados com validações semânticas
│   ├── AuthDTOs.cs
│   ├── ProdutoEstoqueDTOs.cs
│   ├── RelatorioDTOs.cs
│   ├── UnidadeDTOs.cs
│   └── VendaDTOs.cs
├── Middleware/          # Interceptadores de ciclo de vida HTTP
│   └── RequestLoggingMiddleware.cs
├── Migrations/          # Histórico versionado de migrações do banco de dados
├── Models/              # Entidades de domínio mapeadas para o banco
│   ├── ChamadoSuporte.cs
│   ├── Enums.cs
│   ├── Estoque.cs
│   ├── Fornecedor.cs
│   ├── Franqueadora.cs
│   ├── Produto.cs
│   ├── Royalty.cs
│   ├── UnidadeFranqueada.cs
│   ├── Usuario.cs
│   └── Venda.cs
├── Services/            # Camada de regras de negócio desacoplada
│   ├── IFranquiaService.cs
│   └── FranquiaService.cs
├── appsettings.json     # Configuração de ConnectionStrings e Logging
└── Program.cs           # Inicialização, injeção de dependências e pipeline HTTP

📋 Requisitos de Execução
Antes de executar a aplicação, certifique-se de possuir em seu ambiente:

.NET SDK 10.0 ou superior instalado:
dotnet --version


Ferramenta EF Core CLI instalada globalmente:
dotnet tool install --global dotnet-ef

Navegador web moderno para acesso ao Swagger UI.

🚀 Comandos para Iniciar a API

Siga os passos abaixo no terminal para clonar, preparar e executar a aplicação:
1. Clonar o Repositório

git clone [https://github.com/Jardesongb/sistema-gestao-franquias-api.git](https://github.com/Jardesongb/sistema-gestao-franquias-api.git)
cd sistema-gestao-franquias-api

2. Restaurar as Dependências do Projeto

dotnet restore

3. Aplicar as Migrations do Banco de Dados
O banco SQLite será criado automaticamente e populado com os dados iniciais de seed:

dotnet ef database update

4. Executar a Aplicação
dotnet run

🌐 Endpoints e Documentação
# Após inicializar a API, utilize as URLs abaixo:

# Documentação Interativa (Swagger UI): http://localhost:5206/swagger

# Especificação OpenAPI JSON: http://localhost:5206/openapi/v1.json

# Verificação de Saúde (Health Check): http://localhost:5206/health

🧪 Casos de Uso e Validações Principais

Módulo Método / RotaDescrição do Comportamento

Infraestrutura	GET /health	Retorna status de integridade do Kestrel e da aplicação.

Unidades	GET /api/Unidades	Lista todas as filiais ativas cadastradas.

Estoque	GET /api/Estoques/unidade/{id}	Retorna o inventário detalhado de uma filial e alerta de estoque crítico.

Vendas	POST /api/Vendas	Realiza venda de múltiplos itens, calcula o total e debita o estoque automaticamente.

Validação	POST /api/Vendas	Retorna 400 Bad Request caso a quantidade solicitada supere o saldo em estoque.

Royalties	GET /api/Relatorios/royalties/unidade/{id}	Consolida o faturamento mensal e calcula o repasse percentual à franqueadora.

Indicadores	GET /api/Relatorios/faturamento-unidades	Exibe o ranking comparativo de faturamento entre todas as unidades.

🔒 Regras de Integridade e Negócio
Consistência de Estoque: Transações de venda realizam a conferência prévia de saldo disponível. Tentativas de venda sem saldo suficiente são abortadas antes da escrita no banco.

Auditoria Automática: Todas as requisições que chegam à API são capturadas pelo RequestLoggingMiddleware, registrando método HTTP, caminho da rota e o código de status HTTP final gerado.

Chaves de Unicidade: O banco bloqueia duplicações de CNPJ para unidades/fornecedores e e-mails para operadores de sistema através de índices únicos no SQLite.