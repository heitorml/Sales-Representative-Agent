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
