# Persistência dos serviços internos

Cada API registra exclusivamente seu próprio `DbContext` e repositório. As entidades de domínio ficam em `SalesRepresentative.Domain/Entities`; os contextos e configurações EF Core ficam em `Persistence/InternalServices`; contratos de repositório ficam em `Repositories/Interfaces`; e as implementações específicas ficam separadas por arquivo em `Repositories/InternalServices`. A infraestrutura cria as tabelas na inicialização; use migrations para evolução de schema em ambientes de produção.

| Serviço / API | Connection string | Autenticação usada pelo cliente |
| --- | --- | --- |
| Cards | `CardsDb` | Sem autenticação: cliente atual não envia credenciais |
| Eligibility | `EligibilityDb` | HTTP Basic (`EligibilityService:User` e `EligibilityService:Password`) |
| Enrollment | `EnrollmentDb` | HTTP Basic (`EnrollmentService:User` e `EnrollmentService:Password`) |
| Balance | `BalanceDb` | Cabeçalho `token` comparado com `SaldoService:Token` |
| Logistics | `LogisticsDb` | Sem autenticação: cliente atual não envia credenciais |
| Reissues | `ReissuesDb` | Cabeçalho `token` comparado com `ReemissaoService:Token` |

Configure uma connection string PostgreSQL exclusiva em User Secrets para cada projeto API. Exemplo:

```powershell
dotnet user-secrets set "ConnectionStrings:CardsDb" "Host=localhost;Port=5432;Database=sales_cards;Username=postgres;Password=local-password" --project backend/src/Presentation/SalesRepresentative.Cards.Api/SalesRepresentative.Cards.Api.csproj
```

Repita nos projetos correspondentes usando `EligibilityDb`, `EnrollmentDb`, `BalanceDb`, `LogisticsDb` e `ReissuesDb`, com bases PostgreSQL diferentes. Configure as URLs consumidas pela Infrastructure nos User Secrets do processo chamador:

- `ConsultaService:FullUrl` → Cards API `/api/internal/cards`
- `EligibilityService:FullUrl` → Eligibility API `/api/internal/eligibility`
- `EligibilityService:FullUrlCredenciamento` → Enrollment API `/api/internal/enrollments`
- `SaldoService:FullUrl` → Balance API `/api/internal/balances`
- `LogisticaService:FullUrl` → Logistics API `/api/internal/deliveries`
- `ReemissaoService:FullUrl` → Reissues API `/api/internal/reissues`

Credenciamento usa `EnrollmentService:User` e `EnrollmentService:Password`; configure o mesmo par de credenciais no User Secrets do host Enrollment e do processo chamador. Exemplo para o host:

```powershell
dotnet user-secrets set "EnrollmentService:User" "<usuario>" --project backend/src/Presentation/SalesRepresentative.Enrollment.Api/SalesRepresentative.Enrollment.Api.csproj
dotnet user-secrets set "EnrollmentService:Password" "<senha>" --project backend/src/Presentation/SalesRepresentative.Enrollment.Api/SalesRepresentative.Enrollment.Api.csproj
```

Repita os comandos para o projeto do processo chamador, que envia as credenciais Basic. Eligibility usa separadamente `EligibilityService:User` e `EligibilityService:Password`; Balance e Reissues validam os tokens configurados em `SaldoService:Token` e `ReemissaoService:Token`, respectivamente. Os projetos Cards e Logistics não exigem autenticação para manter compatibilidade com os clientes existentes, que não enviam credenciais.

As rotas CRUD ficam em `/records`: `GET /records`, `GET /records/{id}`, `POST /records`, `PUT /records/{id}` e `DELETE /records/{id}`. Elas usam o mesmo requisito de autorização da rota operacional em cada host.
