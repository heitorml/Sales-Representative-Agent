# Assistente.Chat - Backend

Esta é a API do sistema **Assistente.Chat**, desenvolvida em .NET 10. Ela atua como o orquestrador de mensagens, integrando-se ao Azure OpenAI para processamento de linguagem natural e utilizando MassTransit para mensageria assíncrona.

## 🚀 Tecnologias Utilizadas

- **.NET 10** (ASP.NET Core Web API)
- **Azure OpenAI SDK** (Integração com LLM)
- **MassTransit** (Barramento de mensagens em memória)
- **Microsoft.Extensions.AI** (Abstrações para IA)
- **Serilog** (Logging estruturado)
- **Swagger/OpenAPI** (Documentação da API)

## 🏗️ Arquitetura e Componentes

A API segue uma abordagem modular focada em funcionalidades (Features):

- **Agents**: Contém a lógica de agentes especializados (Ex: `EvaAgent`).
- **Features**: Implementa casos de uso específicos.
    - `Messages`: Gerenciamento de mensagens e consumo de eventos de envio.
- **Infrastructure**: Implementações de persistência (In-Memory) e serviços externos.
- **Shared**: Contratos e tipos compartilhados entre os módulos.

### Fluxo de Mensagem

1. O frontend envia uma mensagem para a API.
2. Um evento `MessageSentEvent` é publicado via **MassTransit**.
3. O `MessageSentConsumer` processa o evento:
    - Recupera o histórico da conversa.
    - Consulta o **Azure OpenAI** através do `EvaAgent`.
    - Realiza o parse da resposta (suportando texto simples ou estruturas JSON como botões e listas).
    - Salva a resposta do bot no repositório.

## ⚙️ Configuração

### Pré-requisitos
- SDK do .NET 10 instalado.

### Variáveis de Ambiente
Configure as credenciais do Azure OpenAI no arquivo `appsettings.json` ou via segredos do usuário:

```json
{
  "AzureOpenAI": {
    "Endpoint": "https://<seu-endpoint>.openai.azure.com/",
    "ApiKey": "<sua-api-key>"
  }
}
```

## 🛠️ Como Executar

1. Navegue até a pasta da API:
   ```bash
   cd backend/src/Presentation/ChatSystem.Api
   ```

2. Restaure as dependências:
   ```bash
   dotnet restore
   ```

3. Execute a aplicação:
   ```bash
   dotnet run
   ```

A API estará disponível por padrão em `http://localhost:5252` (ou conforme configurado em `launchSettings.json`). Você pode acessar o Swagger em `/swagger`.

## 🧪 Notas de Desenvolvimento
- Atualmente, o projeto utiliza repositórios e armazenamento de conversas **In-Memory** para fins de demonstração e desenvolvimento rápido.
- O sistema suporta tipos de mensagens ricas (`text`, `button`, `list`), permitindo que a IA retorne interfaces interativas.
