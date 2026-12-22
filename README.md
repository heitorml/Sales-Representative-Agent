# SalesRepresentative

## Descrição da solução

SalesRepresentative é uma solução de atendimento digital que auxilia representantes comerciais a consultar informações e conduzir operações relacionadas a cartões, elegibilidade, credenciamento, saldo, logística e reemissão. O usuário interage com um chat web; a API principal autentica as solicitações, coordena o agente de IA e aciona ferramentas e serviços para responder às demandas. O agente utiliza Azure OpenAI para interpretar a linguagem natural e formular respostas, enquanto as integrações de negócio são mantidas separadas da interface.

A solução também disponibiliza APIs independentes para os serviços internos. Cada API possui seus próprios controllers, autenticação quando aplicável e repositório, e persiste os dados em uma base PostgreSQL exclusiva. Essa separação permite configurar, executar e evoluir cada serviço com menor acoplamento, preservando contratos HTTP específicos. A arquitetura está organizada em camadas de domínio, aplicação, infraestrutura e apresentação, com testes unitários para apoiar a evolução do código.

## Arquitetura

```mermaid
graph TD
    F[Frontend React/Vite] -->|HTTP + JWT| A[SalesRepresentative.Api]
    A -->|Publica evento| M[MassTransit em memória]
    M --> C[MessageSentConsumer]
    C -->|Chat completion| O[Azure OpenAI]
    C --> R[Repositório de mensagens em memória]
    A --> R
    A -->|Ferramentas e serviços| I[APIs internas independentes]
    I --> P[(PostgreSQL: seis bancos separados)]
```

### Projetos

- `backend/src/SalesRepresentative.Domain`: entidades e conceitos do domínio.
- `backend/src/SalesRepresentative.Application`: agentes, ferramentas e casos de uso.
- `backend/src/SalesRepresentative.Infrastructure`: integrações externas e persistência/repositórios PostgreSQL dos serviços internos.
- `backend/src/Presentation/SalesRepresentative.Api`: API de chat, autenticação JWT e integração com IA.
- `backend/src/Presentation/SalesRepresentative.*.Api`: seis APIs internas independentes; cada uma mantém seus controllers, features e configuração de autenticação.
- `backend/tests/SalesRepresentative.UnitTests`: testes unitários xUnit.
- `frontend`: aplicação React e Vite.

A solution .NET fica em `backend/SalesRepresentative.slnx` e os projetos usam .NET 11. MassTransit está configurado com transporte em memória (não é necessário RabbitMQ). A persistência de mensagens da API principal também é em memória; PostgreSQL é usado pelas seis APIs internas.

## Executar localmente com Docker Compose

### Pré-requisitos

- Docker Desktop ou Docker Engine com suporte a `docker compose`.
- Para o processamento de conversas com IA, uma conta Azure OpenAI e credenciais válidas.

### Iniciar

1. Na raiz do repositório, crie o arquivo de ambiente a partir do exemplo:

   ```powershell
   Copy-Item .env.example .env
   ```

   Em macOS/Linux, use `cp .env.example .env`.
2. Edite `.env` e configure `AZURE_OPENAI_ENDPOINT` e `AZURE_OPENAI_API_KEY`. Os placeholders permitem que os containers iniciem, mas não permitem completar conversas com IA. Os demais valores são credenciais de desenvolvimento local; substitua-os se necessário e não os reutilize em ambientes compartilhados ou produção.
3. Na raiz, execute:

   ```bash
   docker compose up --build
   ```

O Compose inicia o frontend, a API principal, as seis APIs internas e PostgreSQL. O primeiro build pode levar alguns minutos.

### Endereços locais

| Componente | Endereço |
| --- | --- |
| Frontend | `http://localhost:5173` |
| API principal | `http://localhost:5251` |
| Cards API | `http://localhost:5261` |
| Eligibility API | `http://localhost:5262` |
| Enrollment API | `http://localhost:5263` |
| Balance API | `http://localhost:5264` |
| Logistics API | `http://localhost:5265` |
| Reissues API | `http://localhost:5266` |
| PostgreSQL | `localhost:5432` |

A API principal expõe autenticação em `/api/auth` e endpoints de mensagens em `/api/messages`. As APIs internas usam as rotas operacionais abaixo; seus endpoints CRUD ficam sob `/records` e compartilham a autenticação de cada API.

| API | Rota operacional | Autenticação |
| --- | --- | --- |
| Cards | `POST /api/internal/cards` | Sem autenticação, conforme o cliente existente |
| Eligibility | `POST /api/internal/eligibility` | HTTP Basic |
| Enrollment | `POST /api/internal/enrollments` | HTTP Basic |
| Balance | `GET /api/internal/balances` | Header `token` e header `card_number` |
| Logistics | `GET /api/internal/deliveries` | Sem autenticação, conforme o cliente existente |
| Reissues | `GET /api/internal/reissues` e `POST /api/internal/reissues/{id}` | Header `token` |

O Compose cria seis bancos distintos (`sales_cards`, `sales_eligibility`, `sales_enrollment`, `sales_balance`, `sales_logistics` e `sales_reissues`) na primeira inicialização do volume. Para interromper os serviços, use `Ctrl+C` e execute `docker compose down`. Os dados permanecem no volume `postgres-data`. Para remover também os dados e inicializar os bancos novamente, execute `docker compose down -v`.

## Configuração do Compose

As variáveis são lidas de `.env`; os valores padrão de desenvolvimento também estão definidos no Compose. Consulte `.env.example` para a lista completa, incluindo:

- PostgreSQL: `POSTGRES_USER`, `POSTGRES_PASSWORD`, `POSTGRES_PORT`.
- Azure OpenAI e chave JWT: `AZURE_OPENAI_ENDPOINT`, `AZURE_OPENAI_API_KEY`, `JWT_SECRET_KEY`.
- Credenciais Basic e tokens das APIs internas: `ELIGIBILITY_*`, `ENROLLMENT_*`, `BALANCE_TOKEN`, `REISSUES_TOKEN`.

O frontend compila com `VITE_API_URL` apontando para a API principal publicada no host. Se alterar a porta ou endereço da API, ajuste o valor passado ao build do serviço `frontend` em `compose.yaml` e reconstrua a imagem.

> Os valores de demonstração e segredos locais não são apropriados para produção. Use um gerenciador de segredos, senhas fortes, TLS e uma estratégia de migrations apropriada antes de expor serviços fora da máquina local.

## Desenvolvimento e validação

Para abrir a solution no Visual Studio, abra `backend/SalesRepresentative.slnx`. Com o SDK .NET 11 instalado, a partir da raiz:

```bash
dotnet restore backend/SalesRepresentative.slnx
dotnet build backend/SalesRepresentative.slnx
dotnet test backend/SalesRepresentative.slnx
```

Para desenvolvimento apenas do frontend:

```bash
cd frontend
npm ci
npm run dev
```

O frontend fica em `http://localhost:5173` e usa `http://localhost:5251/api` por padrão. Para mudar o endereço no modo Vite, defina `VITE_API_URL` antes do build/execução.

## Documentação adicional

- [Backend](./backend/README.md)
- [Frontend](./frontend/README.md)
- [Persistência das APIs internas](./backend/src/SalesRepresentative.Infrastructure/Persistence/InternalServices/README.md)

## Tecnologias

- **Backend:** .NET 11, ASP.NET Core MVC, xUnit, EF Core e PostgreSQL.
- **IA:** Azure OpenAI.
- **Mensageria:** MassTransit com transporte em memória.
- **Frontend:** React 18, Vite, Tailwind CSS e Axios.
- **Execução local:** Docker Compose.

