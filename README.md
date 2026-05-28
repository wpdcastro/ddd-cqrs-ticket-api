# 🎟️ ddd-cqrs-ticket-api

[![.NET 9](https://img.shields.io/badge/.NET-9.0-blueviolet?style=for-the-badge&logo=dotnet)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-Developer-239120?style=for-the-badge&logo=csharp)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-Database-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/sql-server)
[![RabbitMQ](https://img.shields.io/badge/RabbitMQ-Messaging-FF6600?style=for-the-badge&logo=rabbitmq&logoColor=white)](https://www.rabbitmq.com/)
[![Docker](https://img.shields.io/badge/Docker-Container-2496ED?style=for-the-badge&logo=docker&logoColor=white)](https://www.docker.com/)
[![Status: Portfólio](https://img.shields.io/badge/Status-Portfólio-green?style=for-the-badge)](https://github.com/wpdcastro)

API REST de venda de ingressos desenvolvida em **.NET 9** como projeto de **portfólio**, aplicando conceitos avançados de arquitetura de software.

O objetivo é demonstrar:

- **Domain-Driven Design (DDD)** com Bounded Contexts
- **CQRS** com separação clara de Commands e Queries
- **Mensageria assíncrona** com RabbitMQ e MassTransit
- **Clean Architecture** com camadas bem definidas
- **Boas práticas** de segurança, observabilidade e testes

---

## 🧱 Tecnologias Utilizadas

| Categoria | Tecnologia |
|---|---|
| Runtime | .NET 9 / ASP.NET Core |
| ORM | Entity Framework Core 9 |
| Banco de dados | SQL Server |
| CQRS | MediatR 9 |
| Mensageria | RabbitMQ + MassTransit 9 |
| Autenticação | JWT Bearer |
| Hash de senha | BCrypt.Net |
| Logging | Serilog |
| Containerização | Docker + Docker Compose |
| Testes | xUnit + Moq + FluentAssertions |

---

## 📂 Estrutura do Projeto

```
ddd-cqrs-ticket-api/
├── Tickets/                         # API principal
│   ├── Contexts/
│   │   ├── Auth/                    # Bounded Context: autenticação
│   │   │   ├── Application/
│   │   │   │   └── UseCases/        # RegisterUser, Authenticate
│   │   │   └── Domain/
│   │   │       ├── Entities/        # User
│   │   │       └── Interfaces/      # IUserRepository
│   │   ├── Events/                  # Bounded Context: eventos
│   │   │   ├── Application/
│   │   │   │   └── UseCases/        # CreateEvent, PaginateEvents
│   │   │   └── Domain/
│   │   │       ├── Entities/        # Event, TicketLot
│   │   │       └── Interfaces/      # IEventRepository
│   │   └── Orders/                  # Bounded Context: pedidos
│   │       ├── Application/
│   │       │   ├── Messaging/       # OrderPlacedEvent, OrderPlacedConsumer
│   │       │   └── UseCases/        # PlaceOrder
│   │       └── Domain/
│   │           ├── Entities/        # Order, Ticket
│   │           ├── Enums/           # OrderStatus
│   │           └── Interfaces/      # IOrderRepository
│   ├── Controllers/                 # EventController, OrderController, AuthController
│   ├── Infrastructure/
│   │   └── Persistence/
│   │       ├── Migrations/
│   │       └── Repositories/        # EventRepository, OrderRepository, UserRepository
│   ├── Middleware/                   # ExceptionMiddleware
│   └── Shared/                      # Paginate<T>
└── Tickets.Tests/                   # Projeto de testes
    ├── Domain/                      # Testes de entidades
    └── Handlers/                    # Testes de handlers com Moq
```

---

## 🔍 Sobre a Arquitetura

### Bounded Contexts (DDD)
O domínio é dividido em três contextos isolados: **Auth**, **Events** e **Orders**. Cada contexto tem suas próprias entidades, interfaces e casos de uso, evitando acoplamento entre domínios.

### CQRS com MediatR
Commands (escrita) e Queries (leitura) são classes separadas. O MediatR resolve o handler correto sem injeção direta nas controllers — a controller só conhece o `IMediator`.

### Mensageria assíncrona
Ao criar um pedido, o `PlaceOrderHandler` persiste a `Order` com status `Pending` e publica um `OrderPlacedEvent` no RabbitMQ. O `OrderPlacedConsumer` consome esse evento em background e atualiza o status para `Confirmed`.

```
POST /orders
  → salva Order (Pending)
  → publica OrderPlacedEvent no RabbitMQ
  → retorna resposta ao cliente

[background]
  → OrderPlacedConsumer consome evento
  → Order.Status = Confirmed
```

### Regras de domínio
- Evento não pode ter data no passado
- TicketLot não pode ter quantidade zero
- Order é bloqueada se `AvailableTickets == 0`
- Criação de Order decrementa `AvailableTickets` no TicketLot

---

## 🔌 Como Executar

### Pré-requisitos
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)

### Subindo o ambiente completo

```bash
docker compose up --build
```

Isso sobe automaticamente:
- **SQL Server** com as migrations aplicadas no startup
- **RabbitMQ** com management UI
- **API** na porta 8080

| Serviço | URL |
|---|---|
| Swagger | http://localhost:8080/swagger |
| RabbitMQ UI | http://localhost:15672 (guest/guest) |

---

## 🧪 Testes

```bash
dotnet test
```

Cobertura atual: **13 testes** — domínio e handlers.

---

## 🔐 Autenticação

A API usa **JWT Bearer**. Para acessar endpoints protegidos:

1. `POST /auth/register` — cria um usuário
2. `POST /auth/login` — obtém o token
3. Adiciona o token no header: `Authorization: Bearer {token}`

---

## 🧩 Status do Projeto

- [x] Clean Architecture com Bounded Contexts
- [x] CQRS com MediatR
- [x] JWT Authentication
- [x] SQL Server + EF Core Migrations
- [x] Mensageria com RabbitMQ + MassTransit
- [x] Docker + Docker Compose
- [x] Global Exception Middleware
- [x] Serilog structured logging
- [x] Testes unitários (xUnit + Moq)
- [ ] GraphQL (Hot Chocolate)
- [ ] Kubernetes (Helm chart)

---

## 👨‍💻 Autor

**William Pires de Castro**  
Developer • Professor • Músico  
🦇 Kisses and Bats 4 Everyone 🦇
