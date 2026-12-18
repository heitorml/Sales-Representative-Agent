# Assitente.Chat



**Assitente.Chat** é uma solução completa baseada em Inteligência Artificial, projetada para **Empesas**. O sistema integra um frontend React moderno com uma API robusta em .NET, utilizando Azure OpenAI para fornecer respostas inteligentes e interativas.

## 🌟 Visão Geral

O projeto foi construído para demonstrar uma interface de chat premium com suporte a mensagens ricas (botões, imagens, listas) e uma arquitetura escalável desacoplada via mensageria.

## 🏗️ Arquitetura do Sistema

```mermaid
graph TD
    A[Frontend - React/Vite] -- HTTP Requests --> B[Backend - ASP.NET Core API]
    B -- Publish Event --> C[MassTransit - Message Bus]
    C -- Consume Event --> D[MessageSentConsumer]
    D -- Request AI Response --> E[Azure OpenAI]
    E -- AI Response --> D
    D -- Store Message --> F[In-Memory Repository]
    F -- Get Latest Messages --> B
    B -- Response --> A
```

## 📂 Estrutura do Repositório

O repositório está dividido em dois componentes principais:

- **[`/backend`](./backend)**: API .NET 10, processamento de IA e lógica de negócio.
- **[`/frontend`](./frontend)**: Interface do usuário em React, Tailwind CSS e Vite.

## 🚀 Como Iniciar

### Executar a solução completa com Docker Compose

Pré-requisitos: Docker Desktop (ou Docker Engine) com o plugin `docker compose` habilitado.

1. Copie `.env.example` para `.env` e ajuste as credenciais locais, se necessário.
2. Para usar recursos de IA, defina `AZURE_OPENAI_ENDPOINT` e `AZURE_OPENAI_API_KEY` no `.env` com valores válidos do Azure OpenAI. Os valores de exemplo permitem iniciar os containers, mas não processam conversas com IA.
3. Na raiz do repositório, execute:

   ```bash
   docker compose up --build
   ```

A interface ficará em `http://localhost:5173`, a API principal em `http://localhost:5251` e o PostgreSQL em `localhost:5432`. O Compose cria bancos separados para Cards, Eligibility, Enrollment, Balance, Logistics e Reissues. As APIs internas ficam disponíveis em:

| Serviço | URL local |
| --- | --- |
| Cards | `http://localhost:5261` |
| Eligibility | `http://localhost:5262` |
| Enrollment | `http://localhost:5263` |
| Balance | `http://localhost:5264` |
| Logistics | `http://localhost:5265` |
| Reissues | `http://localhost:5266` |

O primeiro build pode levar alguns minutos.

Para encerrar, use `Ctrl+C` e depois `docker compose down`. Os dados do PostgreSQL permanecem no volume `postgres-data`; para apagar os dados locais e recriar os bancos do zero, use `docker compose down -v`.

O login de demonstração existente é `user@ticket.com` / `user123` ou `heitor.loureiro@consulting-for.edenred.com` / `admin123`. As credenciais e tokens das APIs internas usam valores locais de desenvolvimento definidos no Compose e podem ser sobrescritos pelo `.env`. Não exponha esses valores fora do ambiente local.

### 1. Backend
Certifique-se de configurar suas credenciais do **Azure OpenAI** no `backend/src/Presentation/ChatSystem.Api/appsettings.json`.

```bash
cd backend/src/Presentation/ChatSystem.Api
dotnet run
```
*A API será executada em `http://localhost:5252`.*

### 2. Frontend
Instale as dependências e inicie o servidor de desenvolvimento.

```bash
cd chat-system/frontend
npm install
npm run dev
```
*O frontend estará disponível em `http://localhost:5173`.*

## 📄 Documentação Detalhada

Para mais informações sobre cada componente, consulte os respectivos arquivos README:

- 📖 [Documentação do Backend](./backend/README.md)
- 📖 [Documentação do Frontend](./frontend/README.md)

## 🛠️ Tecnologias Chave

- **Integração de IA**: Azure OpenAI Client.
- **Mensageria**: MassTransit.
- **UI/UX**: React, Tailwind CSS, Lucide Icons.
- **Build & Dev**: .NET 8 SDK, Vite, Node.js.

---
Desenvolvido por **Heitor Machado Loureiro** © 2026.
