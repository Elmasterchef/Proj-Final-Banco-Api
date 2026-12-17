# BancoAula API

API REST de um banco didático, desenvolvida como projeto final do curso de desenvolvimento back-end.

A API cadastra agências, clientes e contas e faz depósitos, saques, transferências e extratos. Também cuida de empréstimos com parcelas pela Tabela Price e de cartão de crédito com fatura mensal.

## Tecnologias

- .NET 10 / ASP.NET Core Web API (controllers)
- Entity Framework Core 10 (provider SQL Server, migrations e Fluent API)
- SQL Server Express
- Swagger (Swashbuckle) para documentação e testes dos endpoints

## Arquitetura

As requisições passam por três camadas, cada uma com sua interface registrada na injeção de dependência:

```
Controller  →  Serviço  →  Repositório  →  BancoContexto (EF Core)  →  SQL Server
```

| Pasta | Papel |
|---|---|
| `Controladores` | Recebem as requisições HTTP e devolvem as respostas com o código de status correto |
| `Servicos` | Regras de negócio e validações (inclui o cálculo da Tabela Price) |
| `Repositorios` | Consultas e gravação no banco; os filtros viram `WHERE` no SQL |
| `Dados` | `BancoContexto`, mapeamento das tabelas, dados iniciais e migrations |
| `Modelos` | Entidades e enumeradores |
| `Dtos` | Objetos de entrada (`...Requisicao`) e de saída (`...Resposta`) da API |
| `Excecoes` | Exceções de negócio, cada uma com o seu código HTTP |
| `Intermediarios` | Middleware de tratamento de erros |

### Tratamento de erros

O middleware `TratamentoErros` é o primeiro da fila e captura as exceções de toda a aplicação. Todo erro volta no formato padrão **ProblemDetails** (`application/problem+json`):

| Situação | Código |
|---|---|
| Dados inválidos | 400 |
| Recurso não encontrado | 404 |
| Conflito (CPF ou número repetido, alteração simultânea) | 409 |
| Regra de negócio não atendida (saldo insuficiente, conta encerrada...) | 422 |
| Erro inesperado (registrado no log, sem detalhes internos na resposta) | 500 |

## Como rodar

### Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (Express ou superior)
- Ferramenta do EF Core: `dotnet tool install --global dotnet-ef`

### 1. Connection string

Em `src/BancoAula.Api/appsettings.json`, ajuste o servidor se necessário:

```json
"ConnectionStrings": {
  "Padrao": "Server=localhost\\SQLEXPRESS;Database=BancoAulaApi;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

### 2. Banco de dados

Escolha **uma** das opções.

**Opção A: migrations (recomendada)**

```bash
cd src/BancoAula.Api
dotnet ef database update
```

**Opção B: script SQL**

O arquivo `database/script.sql` contém todas as migrations e pode ser executado mais de uma vez sem erro (script idempotente). Crie um banco vazio chamado `BancoAulaApi` e execute o script nele pelo SSMS ou pelo `sqlcmd`:

```bash
sqlcmd -S localhost\SQLEXPRESS -E -C -I -d BancoAulaApi -i database/script.sql
```

> A opção `-I` é obrigatória no `sqlcmd`: ela liga o `QUOTED_IDENTIFIER`, exigido pelos índices filtrados do projeto. No SSMS essa opção já vem ligada.

### 3. Executar a API

```bash
cd src/BancoAula.Api
dotnet run
```

O Swagger abre em **http://localhost:5000/swagger**.

## Dados iniciais

O banco já é criado com dados para testes.

**Agências**

| Id | Nome | Cidade |
|---|---|---|
| 1 | Centro | Campo Grande |
| 2 | Moreninhas | Campo Grande |

**Clientes e contas**

| Cliente (Id) | CPF | Conta (Id) | Número | Tipo | Agência | Saldo inicial |
|---|---|---|---|---|---|---|
| João da Silva (1) | 11111111111 | 1 | 10001-1 | Corrente | Centro | R$ 2.500,00 |
| João da Silva (1) | 11111111111 | 2 | 10001-2 | Poupança | Centro | R$ 8.000,00 |
| Maria Oliveira (2) | 22222222222 | 3 | 20001-1 | Corrente | Moreninhas | R$ 1.200,00 |
| Carla Mendes (3) | 34567890123 | 4 | 20002-1 | Salário | Moreninhas | R$ 3.200,00 |
| Diego Rocha (4) | 45678901234 | 5 | 30001-1 | Corrente | Centro | R$ 450,00 |
| Eduarda Alves (5) | 56789012345 | 6 | 30002-1 | Corrente | Moreninhas | R$ 0,00 |

Os saldos iniciais vêm acompanhados das transações que os formam, então o extrato de cada conta fecha com o saldo.
