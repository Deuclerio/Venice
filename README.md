# Venice Orders - Microserviço de Pedidos

## 📋 Descrição

Microserviço back-end desenvolvido em .NET 8 para gerenciamento de pedidos do sistema Venice Orders. A aplicação implementa uma arquitetura híbrida de armazenamento, utilizando SQL Server para dados principais e MongoDB para itens de pedido, além de integração com Redis para cache e RabbitMQ para mensageria assíncrona.

## 🏗️ Arquitetura

> 📖 Para uma explicação detalhada da arquitetura, consulte [ARQUITETURA_DETALHADA.md](ARQUITETURA_DETALHADA.md)

### Clean Architecture (Arquitetura Limpa)

A solução foi desenvolvida seguindo os princípios da **Clean Architecture**, também conhecida como Arquitetura Hexagonal ou Ports and Adapters. Esta escolha foi feita pelos seguintes motivos:

1. **Separação de Responsabilidades**: Cada camada tem uma responsabilidade bem definida, facilitando manutenção e testes.
2. **Independência de Frameworks**: A lógica de negócio não depende de frameworks externos.
3. **Testabilidade**: Facilita a criação de testes unitários através de injeção de dependência e mocks.
4. **Flexibilidade**: Permite trocar implementações (ex: trocar RabbitMQ por Kafka) sem impactar a lógica de negócio.

### Estrutura de Camadas

```
Venice.Orders/
├── src/
│   ├── Venice.Orders.Domain/          # Camada de Domínio (Core)
│   │   ├── Entities/                   # Entidades de negócio
│   │   ├── Interfaces/                 # Contratos (Ports)
│   │   └── Events/                     # Eventos de domínio
│   │
│   ├── Venice.Orders.Application/      # Camada de Aplicação
│   │   ├── Commands/                   # Comandos (CQRS)
│   │   ├── Queries/                    # Consultas (CQRS)
│   │   └── DTOs/                       # Data Transfer Objects
│   │
│   ├── Venice.Orders.Infrastructure/   # Camada de Infraestrutura (Adapters)
│   │   ├── Data/
│   │   │   ├── SqlServer/              # Implementação SQL Server
│   │   │   └── MongoDB/                # Implementação MongoDB
│   │   └── Services/                   # Serviços externos (Redis, RabbitMQ)
│   │
│   └── Venice.Orders.Api/              # Camada de Apresentação
│       └── Controllers/                # Endpoints REST
│
└── tests/
    └── Venice.Orders.Tests/            # Testes unitários
```

### Fluxo de Dados

1. **Criação de Pedido (POST /api/pedidos)**:
   - Controller recebe requisição → Command via MediatR → Handler processa
   - Handler salva pedido no SQL Server
   - Handler salva itens no MongoDB
   - Handler publica evento no RabbitMQ
   - Retorna resposta ao cliente

2. **Consulta de Pedido (GET /api/pedidos/{id})**:
   - Controller recebe requisição → Query via MediatR → Handler processa
   - Handler verifica cache no Redis
   - Se não encontrado, busca no SQL Server e MongoDB
   - Combina dados e armazena no cache (2 minutos)
   - Retorna resposta ao cliente

## 🎯 Padrões de Design Utilizados

### 1. Repository Pattern
**Justificativa**: Abstrai o acesso a dados, permitindo trocar implementações sem impactar a lógica de negócio. Facilita testes unitários através de mocks.

**Implementação**: Interfaces `IPedidoRepository` e `IItemPedidoRepository` definidas no Domain, implementadas na Infrastructure.

### 2. CQRS (Command Query Responsibility Segregation)
**Justificativa**: Separa operações de escrita (Commands) e leitura (Queries), permitindo otimizações independentes e melhor escalabilidade.

**Implementação**: Utilizando MediatR para desacoplar handlers de controllers.

### 3. Dependency Injection
**Justificativa**: Segue o princípio SOLID (Dependency Inversion), facilitando testes e manutenção.

**Implementação**: Utilizando o container nativo do .NET Core.

### 4. Strategy Pattern (implícito)
**Justificativa**: Diferentes estratégias de armazenamento (SQL Server, MongoDB) implementadas através de interfaces.

## 🔐 Autenticação

A API utiliza autenticação JWT (JSON Web Token). Todos os endpoints, exceto `/api/auth/login`, exigem o header:

```
Authorization: Bearer {token}
```

### Obter Token

```bash
POST /api/auth/login
Content-Type: application/json

{
  "username": "usuario",
  "password": "senha"
}
```

**Nota**: Para o teste, a autenticação é simplificada. Em produção, deve validar credenciais contra banco de dados.

## 🚀 Como Executar

### Pré-requisitos

- Docker e Docker Compose instalados
- .NET 8 SDK (opcional, para desenvolvimento local)

### Executar com Docker Compose

1. Clone o repositório:
```bash
git clone <repository-url>
cd Venice
```

2. Execute o docker-compose:
```bash
docker compose up -d
```

3. Aguarde todos os serviços iniciarem (pode levar alguns minutos na primeira execução).

4. A API estará disponível em:
   - HTTP: `http://localhost:5000`
   - HTTPS: `https://localhost:5001`
   - Swagger UI: `http://localhost:5000/swagger`

### Executar Localmente (Desenvolvimento)

A aplicação foi configurada para ser **tolerante a falhas** em modo desenvolvimento, permitindo executar mesmo sem todos os serviços disponíveis.

#### Passo 1: Iniciar os serviços Docker

```bash
docker compose up -d
```

Isso iniciará todos os serviços necessários:
- SQL Server (porta 1433)
- MongoDB (porta 27017)
- Redis (porta 6379)
- RabbitMQ (portas 5672 e 15672)

Aguarde alguns segundos para que todos os serviços estejam prontos. Você pode verificar o status com:

```bash
docker compose ps
```

#### Passo 2: Executar as migrations (opcional)

Se for a primeira vez executando ou se houver novas migrations:

```bash
cd src/Venice.Orders.Api
dotnet ef database update
```

#### Passo 3: Executar a API

```bash
cd src/Venice.Orders.Api
dotnet run
```

Ou no Visual Studio, simplesmente pressione F5.

#### Passo 4: Acessar a API

- HTTP: `http://localhost:5003/swagger`
- HTTPS: `https://localhost:5002/swagger`

> 📖 Para um guia completo de testes, consulte [GUIA_TESTES.md](GUIA_TESTES.md)

#### Alternativa: Script de Inicialização Automática

Se preferir usar um script que inicia o Docker e executa a aplicação automaticamente:

```powershell
.\scripts\start-with-docker.ps1
```

**Parâmetros opcionais:**
```powershell
# Para reconstruir as imagens Docker
.\scripts\start-with-docker.ps1 -Build

# Para executar apenas a aplicação (sem iniciar Docker)
.\scripts\start-with-docker.ps1 -NoDocker
```

**No Visual Studio:**
- Selecione o perfil **"Venice.Orders.Api (com Docker)"** no dropdown de execução
- O Docker será iniciado automaticamente antes da aplicação

**Nota:** Em modo desenvolvimento, a aplicação:
- Tenta conectar ao SQL Server até 10 vezes (com retry)
- Usa cache NoOp se Redis não estiver disponível
- Usa message publisher NoOp se RabbitMQ não estiver disponível
- Continua executando mesmo se alguns serviços falharem

Para mais detalhes, consulte [EXECUCAO_LOCAL.md](EXECUCAO_LOCAL.md).

## 📝 Endpoints

### POST /api/auth/login
Autentica e retorna token JWT.

**Request:**
```json
{
  "username": "usuario",
  "password": "senha"
}
```

**Response:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

### POST /api/pedidos
Cria um novo pedido.

**Headers:**
```
Authorization: Bearer {token}
Content-Type: application/json
```

**Request:**
```json
{
  "clienteId": "123e4567-e89b-12d3-a456-426614174000",
  "itens": [
    {
      "produto": "Produto A",
      "quantidade": 2,
      "precoUnitario": 10.50
    },
    {
      "produto": "Produto B",
      "quantidade": 1,
      "precoUnitario": 25.00
    }
  ]
}
```

**Response:**
```json
{
  "id": "789e4567-e89b-12d3-a456-426614174000",
  "clienteId": "123e4567-e89b-12d3-a456-426614174000",
  "data": "2024-01-15T10:30:00Z",
  "status": "Pendente",
  "itens": [
    {
      "produto": "Produto A",
      "quantidade": 2,
      "precoUnitario": 10.50
    },
    {
      "produto": "Produto B",
      "quantidade": 1,
      "precoUnitario": 25.00
    }
  ]
}
```

### GET /api/pedidos/{id}
Retorna um pedido específico (com cache de 2 minutos).

**Headers:**
```
Authorization: Bearer {token}
```

**Response:**
```json
{
  "id": "789e4567-e89b-12d3-a456-426614174000",
  "clienteId": "123e4567-e89b-12d3-a456-426614174000",
  "data": "2024-01-15T10:30:00Z",
  "status": "Pendente",
  "itens": [...]
}
```

## 🧪 Testes

Execute os testes unitários:

```bash
cd tests/Venice.Orders.Tests
dotnet test
```

Os testes incluem:
- `CriarPedidoCommandHandlerTests`: Valida criação de pedidos
- `ObterPedidoPorIdQueryHandlerTests`: Valida consulta de pedidos

## 🛠️ Tecnologias Utilizadas

- **.NET 8**: Framework principal
- **Entity Framework Core 8**: ORM para SQL Server
- **MongoDB.Driver**: Driver para MongoDB
- **StackExchange.Redis**: Cliente Redis
- **RabbitMQ.Client**: Cliente RabbitMQ
- **MediatR**: Implementação de CQRS
- **FluentValidation**: Validação de comandos
- **JWT Bearer**: Autenticação
- **Swagger/OpenAPI**: Documentação da API
- **xUnit**: Framework de testes
- **Moq**: Framework de mocking
- **FluentAssertions**: Assertions expressivas

## 📦 Serviços Docker

- **SQL Server 2022**: Banco de dados relacional
- **MongoDB 7.0**: Banco de dados NoSQL
- **Redis 7.2**: Cache em memória
- **RabbitMQ 3.12**: Message broker
- **API .NET 8**: Aplicação principal

## 🔍 Princípios SOLID Aplicados

- **S**ingle Responsibility: Cada classe tem uma única responsabilidade
- **O**pen/Closed: Extensível através de interfaces, fechado para modificação
- **L**iskov Substitution: Interfaces permitem substituição de implementações
- **I**nterface Segregation: Interfaces específicas e coesas
- **D**ependency Inversion: Dependências através de abstrações

## 📚 DDD (Domain-Driven Design)

- **Entidades**: `Pedido`, `ItemPedido`
- **Value Objects**: Implícitos nos DTOs
- **Events**: `PedidoCriadoEvent`
- **Repositories**: Abstrações de acesso a dados

## 🎓 Decisões Técnicas

1. **Armazenamento Híbrido**: SQL Server para dados transacionais principais, MongoDB para documentos (itens) que podem crescer dinamicamente.

2. **Cache Redis**: Reduz carga no banco de dados para consultas frequentes, melhorando performance. Em desenvolvimento, usa `NoOpCacheService` se Redis não estiver disponível.

3. **RabbitMQ**: Escolhido por simplicidade e facilidade de setup. Em produção, Kafka pode ser mais adequado para alto volume. Em desenvolvimento, usa `NoOpMessagePublisher` se RabbitMQ não estiver disponível.

4. **MediatR**: Facilita implementação de CQRS sem complexidade adicional, mantendo código limpo.

5. **FluentValidation**: Validações declarativas e testáveis, separadas da lógica de negócio.

6. **Tolerância a Falhas em Desenvolvimento**: A aplicação foi projetada para ser resiliente em ambiente de desenvolvimento, permitindo executar mesmo sem todos os serviços disponíveis. Implementa retry policy para SQL Server e fallbacks (NoOp) para Redis e RabbitMQ.

## 📄 Licença

Este projeto foi desenvolvido como teste técnico.

