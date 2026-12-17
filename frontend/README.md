# Assistente.Chat - Frontend

Este é o frontend do sistema **Assistente.Chat**, desenvolvido com **React** e **Vite**. Ele oferece uma interface de chat moderna, responsiva e dinâmica, integrada à API de atendimento por IA.

## 🚀 Tecnologias Utilizadas

- **React 18**
- **Vite** (Build tool rápida)
- **Tailwind CSS** (Estilização utilitária)
- **Lucide React** (Ícones)
- **Axios** (Requisições HTTP)
- **DiceBear** (Geração de avatares)

## ✨ Funcionalidades

- **Interface Responsiva**: Design adaptável para desktop, tablet e dispositivos móveis.
- **Sistema de Temas**: Suporte a temas variados (Padrão, Escuro, Azul Claro) com mudança dinâmica.
- **Mensagens Ricas**: Suporte a diferentes tipos de conteúdo renderizados dinamicamente:
    - Texto simples
    - Imagens
    - Listas estruturadas
    - Botões interativos
- **Indicadores em Tempo Real**: Status de "digitando" e recibos de leitura.
- **Sidebar Retrátil**: Menu lateral expansível em telas grandes e navegação inferior em mobile.

## 🏗️ Estrutura do Projeto

- `src/App.jsx`: Componente principal que gerencia o estado do chat, temas e integração com a API.
- `src/components/`:
    - `MessageBubble.jsx`: Orquestrador de renderização de mensagens baseado no tipo de conteúdo.
    - `TicketEdenredLogo.jsx`: Logotipo da marca Ticket Edenred em SVG.
    - `templates/`: Componentes específicos para cada tipo de mensagem (`TextMessage`, `ImageMessage`, etc).
- `src/index.css`: Configurações globais do Tailwind e variáveis de design.

## ⚙️ Configuração

### Pré-requisitos
- Node.js (versão 18 ou superior).

### API URL
O frontend está configurado para se comunicar com a API em `http://localhost:5251`. Você pode ajustar isso no topo de `src/App.jsx` se necessário.

## 🛠️ Como Executar

1. Navegue até a pasta do frontend:
   ```bash
   cd chat-system/frontend
   ```

2. Instale as dependências:
   ```bash
   npm install
   ```

3. Inicie o servidor de desenvolvimento:
   ```bash
   npm run dev
   ```

O frontend estará disponível em `http://localhost:5173`.

## 🎨 Temas
O sistema utiliza um objeto `THEMES` no `App.jsx` para definir as cores e estilos de cada elemento da interface, permitindo fácil customização e expansão visual.
