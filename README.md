# Ouvilivro

![.NET](https://img.shields.io/badge/.NET-11-512BD4?logo=dotnet&logoColor=white)

Audiobook player que toca o áudio e mostra o texto do livro em sincronia com a posição da narração. Biblioteca de livros, usuários, progresso de leitura por usuário, avaliações e comentários.

Projeto pessoal, em desenvolvimento.

## Status atual

- API em ASP.NET Core (.NET 11) com Entity Framework Core + PostgreSQL
- CRUD de `Livro` e `Capitulo` via controllers de API
- Front-end ainda não iniciado

## Stack

- .NET 11 / ASP.NET Core
- Entity Framework Core (Npgsql / PostgreSQL)

## Como rodar localmente

1. Ter um PostgreSQL rodando localmente.
2. Criar um usuário e um banco dedicados para a aplicação.
3. Configurar a connection string via User Secrets:
   ```
   dotnet user-secrets set "ConnectionStrings:OuvilivroContext" "Host=localhost;Port=5432;Database=ouvilivro;Username=ouvilivro_app;Password=SUA_SENHA"
   ```
4. Aplicar as migrations:
   ```
   dotnet ef database update
   ```
5. Rodar a API:
   ```
   dotnet run
   ```
6. Testar os endpoints pelo arquivo `Ouvilivro.http` ou pelo Swagger/OpenAPI (`/openapi/v1.json` em desenvolvimento).
