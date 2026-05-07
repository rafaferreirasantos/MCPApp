# MCP Notes Server

Um servidor MCP (Model Context Protocol) desenvolvido em C# (.NET) para gerenciar um sistema de notas. Ele permite que assistentes de IA (como Claude Desktop e Cursor) leiam e escrevam notas localmente na sua máquina.

## 🚀 Funcionalidades

Este servidor expõe as seguintes ferramentas (Tools) via MCP:

- **`adicionar_nota`**: Cria uma nova nota fornecendo um título e o conteúdo.
- **`listar_notas`**: Retorna uma lista com todas as notas salvas no banco de dados.
- **`listar_notas_por_id`**: Busca e exibe os detalhes de uma nota específica utilizando o seu ID.

## 🛠️ Tecnologias Utilizadas

- **C# / .NET**
- **SQLite**: Banco de dados relacional e local.
- **Dapper**: Micro-ORM para facilitar e otimizar a execução das queries SQL.
- **ModelContextProtocol.Server**: SDK utilizado para a criação do servidor MCP e comunicação via `stdio`.

## 📂 Estrutura do Projeto

O código está organizado seguindo práticas de separação de responsabilidades:

- **Domain**: Entidades de domínio, como `Note`.
- **Application**: Regras de negócio, contendo os serviços (`NoteService`) e interfaces (`INoteRepository`).
- **Infrastructure**: Implementação de persistência de dados (`NoteRepository`) lidando diretamente com o SQLite.
- **Tools**: Onde as funcionalidades são mapeadas como ferramentas MCP (`NoteTools`).

## ⚙️ Pré-requisitos

- .NET SDK instalado.
- Node.js (opcional, mas recomendado para rodar o MCP Inspector).

## ▶️ Como Executar e Testar

Como o protocolo MCP neste projeto se comunica via `stdio` (entrada/saída padrão), a forma mais fácil de testá-lo isoladamente é usando o **MCP Inspector**.

No seu terminal, execute:

```bash
npx @modelcontextprotocol/inspector dotnet run --project MCPApp.csproj
```

Isso vai subir a aplicação e abrir uma interface no seu navegador onde você poderá chamar as ferramentas (adicionar, listar, etc.) manualmente e ver as respostas em JSON.

_Aviso: O banco de dados (`notes.db`) é gerado automaticamente na raiz do projeto ao rodar a aplicação pela primeira vez. Ele já inclui uma nota de demonstração padrão._
