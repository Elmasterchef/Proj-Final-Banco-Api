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

## Endpoints

A documentação completa, com exemplos de requisição e resposta, fica no Swagger.

**Agências**: `api/agencias`

| Método | Rota | Descrição |
|---|---|---|
| GET | `/api/agencias` | Lista as agências |
| GET | `/api/agencias/{id}` | Busca uma agência |
| POST | `/api/agencias` | Cadastra uma agência |
| PUT | `/api/agencias/{id}` | Atualiza uma agência |
| DELETE | `/api/agencias/{id}` | Remove uma agência sem contas |

**Clientes**: `api/clientes`

| Método | Rota | Descrição |
|---|---|---|
| GET | `/api/clientes` | Lista os clientes |
| GET | `/api/clientes/{id}` | Busca um cliente |
| POST | `/api/clientes` | Cadastra um cliente |
| PUT | `/api/clientes/{id}` | Atualiza um cliente |
| DELETE | `/api/clientes/{id}` | Remove um cliente sem contas e sem empréstimos |

**Contas**: `api/contas`

| Método | Rota | Descrição |
|---|---|---|
| GET | `/api/contas?clienteId=&agenciaId=&tipo=&ativa=` | Lista as contas com filtros opcionais |
| GET | `/api/contas/{id}` | Busca uma conta com cliente e agência |
| POST | `/api/contas` | Abre uma conta (saldo inicial zero) |
| PATCH | `/api/contas/{id}/encerrar` | Encerra uma conta |

**Movimentações**

| Método | Rota | Descrição |
|---|---|---|
| POST | `/api/contas/{id}/depositos` | Depósito |
| POST | `/api/contas/{id}/saques` | Saque |
| POST | `/api/transferencias` | Transferência entre contas |
| GET | `/api/contas/{id}/extrato?de=&ate=&tipo=` | Extrato com filtros por período e tipo |

**Empréstimos**: `api/emprestimos`

| Método | Rota | Descrição |
|---|---|---|
| GET | `/api/emprestimos?clienteId=&status=` | Lista os empréstimos |
| GET | `/api/emprestimos/{id}` | Busca um empréstimo com as parcelas |
| POST | `/api/emprestimos` | Solicita um empréstimo (aprovado ou recusado na hora) |
| POST | `/api/emprestimos/{id}/parcelas/{numero}/pagamento` | Paga uma parcela |

**Cartões**: `api/cartoes`

| Método | Rota | Descrição |
|---|---|---|
| GET | `/api/cartoes/{id}` | Busca um cartão |
| POST | `/api/cartoes` | Emite um cartão |
| POST | `/api/cartoes/{id}/compras` | Registra uma compra |
| GET | `/api/cartoes/{id}/fatura?mes=&ano=` | Consulta a fatura do mês |
| POST | `/api/cartoes/{id}/faturas/pagamento` | Paga a fatura do mês |
| PATCH | `/api/cartoes/{id}/bloquear` | Bloqueia o cartão |
| PATCH | `/api/cartoes/{id}/desbloquear` | Desbloqueia o cartão |

## Regras de negócio

**Cadastros**
- O CPF tem 11 dígitos (só números) e não pode se repetir.
- Uma agência com contas não pode ser removida. Um cliente com contas ou empréstimos também não.

**Contas**
- Toda conta abre com saldo zero, e o número não pode se repetir.
- Contas não são apagadas, só encerradas.
- Para encerrar, a conta precisa estar com o saldo zerado e sem cartão ativo.

**Movimentações**
- Todo valor deve ser maior que zero, ter no máximo 2 casas decimais e ser de até R$ 1.000.000,00 por operação.
- Depósito, saque e transferência exigem conta ativa. Saque e transferência também exigem saldo suficiente.
- A transferência grava os dois saldos e as duas transações num único `SaveChanges`: ou tudo é gravado, ou nada é.
- Cada operação gera uma transação no extrato.

**Empréstimos**
- O valor vai de R$ 500,00 a R$ 50.000,00, em 6 a 48 parcelas, com taxa de 2% ao mês.
- O dinheiro só pode cair numa conta ativa do próprio cliente.
- **Análise de crédito automática**: a soma dos saldos das contas ativas do cliente precisa ser de pelo menos 10% do valor pedido.
  - Se aprovado, as parcelas são geradas e o valor é creditado na conta.
  - Se recusado, o pedido fica registrado com o motivo.
- Cada cliente pode ter só um empréstimo em aberto.
- As parcelas são pagas em ordem, com débito na conta do empréstimo. Quando a última é paga, o empréstimo fica quitado.

**Cartão de crédito**
- O cartão só é emitido para conta corrente ativa, com limite de R$ 500,00 a R$ 20.000,00. Cada conta pode ter um cartão ativo por vez.
- O número tem 16 dígitos e é gerado pelo sistema. Nas respostas ele aparece mascarado (`**** **** **** 1234`).
- A compra reduz o limite disponível e não mexe no saldo da conta.
- A fatura reúne as compras do mês. O pagamento debita da conta o total em aberto e devolve esse valor ao limite.
- **Bloqueio (RF20)**: o cartão bloqueado não aceita compras, mas a fatura dele continua podendo ser paga.
- O desbloqueio é recusado se a conta estiver encerrada ou se já tiver outro cartão ativo.

## Tabela Price

As parcelas dos empréstimos têm valor fixo, calculado pela Tabela Price:

```
Parcela = V × i / (1 − (1 + i)^−n)
```

Na fórmula, `V` é o valor do empréstimo, `i` é a taxa mensal e `n` é a quantidade de parcelas. Exemplo: um empréstimo de **R$ 10.000,00** a **2% ao mês** em **12 parcelas** tem parcelas de **R$ 945,60**.

A potência é calculada com multiplicações em `decimal`, e não com `Math.Pow`, que só trabalha com `double` e perde precisão em valores de dinheiro. O resultado é arredondado para 2 casas, com 0,005 arredondado para cima.

## Concorrência

Duas requisições ao mesmo tempo não podem deixar os dados errados.

- **`RowVersion` na conta e no cartão** (concorrência otimista)
  - O SQL Server muda esse valor a cada alteração da linha.
  - Se duas operações alterarem a mesma conta ou o mesmo cartão ao mesmo tempo, a segunda recebe **409** e nada é gravado.
  - Com isso, o saldo e o limite nunca ficam negativos e nenhuma atualização se perde.
- **Índices únicos filtrados**
  - `IX_Emprestimos_UmEmAbertoPorCliente` e `IX_Cartoes_UmAtivoPorConta` garantem no próprio banco as regras de "um empréstimo em aberto por cliente" e de "um cartão ativo por conta".
  - Eles valem mesmo quando dois pedidos passam juntos pela checagem do serviço.

## Possíveis melhorias

- **Autenticação e autorização**: hoje qualquer pessoa com acesso à API consegue operar qualquer conta. O próximo passo seria:
  - adicionar autenticação JWT;
  - fazer cada cliente ver e movimentar só as próprias contas, empréstimos e cartões;
  - deixar o cadastro de agências e o encerramento de contas apenas para perfis de funcionário.
- **Número do cartão**: o número completo fica gravado no banco. Ele só aparece mascarado nas respostas, mas num sistema real deveria ser criptografado ou trocado por um token, com um hash para checar duplicidade.
- **Ambiente de produção**:
  - deixar o Swagger disponível só em desenvolvimento;
  - usar HTTPS obrigatório;
  - não incluir o saldo do cliente no motivo de recusa do empréstimo.
- **Fatura**: permitir pagamento parcial ou do valor mínimo, com juros sobre o restante.
- **Testes automatizados**: testes de unidade (xUnit) para as regras de negócio e para a Tabela Price, e testes de integração para os endpoints.

## Autor

Desenvolvido por **Elmasterchef**: [github.com/Elmasterchef/Proj-Final-Banco-Api](https://github.com/Elmasterchef/Proj-Final-Banco-Api)