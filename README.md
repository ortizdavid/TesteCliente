# API de Gestão de Clientes (.NET)

Desafio técnico para cadastro e listagem de clientes desenvolvido com foco em simplicidade e boas práticas.

## 🛠 Tecnologias e Ferramentas
- **Framework:** .NET 10 (C# 14)
- **Banco de Dados:** SQLite (Persistência local)
- **ORM:** Entity Framework Core
- **Documentação:** Swagger (OpenAPI)
- **Testes:** Scripts Bash com cURL

## 🚀 Decisões Técnicas
- **ASP.NET Core Controllers**: Optei pelo padrão MVC/Controllers para facilitar a escalabilidade e organização de namespaces (`Models`, `Controllers`).
- **SQLite**: Utilizado para garantir persistência real entre reinicializações do app, mantendo a portabilidade para o avaliador.
- **Auto-Migration**: O banco é criado automaticamente no primeiro run através de `EnsureCreated()`.
- **Validação**: Implementação de `Data Annotations` para validação de formato de e-mail e tratamento de concorrência para e-mails duplicados.

## 🏃 Como Rodar

1. No terminal, dentro da pasta do projeto:
   ```bash
   dotnet run