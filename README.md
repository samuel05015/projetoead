# Plataforma EAD - Sistema de Matrículas

Este projeto é um sistema de gerenciamento de matrículas para uma plataforma de ensino à distância (EAD) desenvolvido em ASP.NET Core 8.0 com Razor Pages e Entity Framework Core usando PostgreSQL.

## Funcionalidades

- Cadastro e gerenciamento de alunos
- Cadastro e gerenciamento de cursos
- Matrícula de alunos em múltiplos cursos
- Acompanhamento de progresso e notas
- Gerenciamento de status das matrículas (Ativo/Concluído/Cancelado)

## Tecnologias Utilizadas

- ASP.NET Core 8.0
- Entity Framework Core
- PostgreSQL
- Razor Pages
- Bootstrap 5
- JavaScript

## Estrutura do Projeto

O projeto segue a arquitetura MVC (Model-View-Controller) e inclui os seguintes componentes:

- **Models**: Definições de entidades como Aluno, Curso e Matrícula
- **Views**: Interfaces de usuário para interação com o sistema
- **Controllers**: Lógica de negócios e tratamento de requisições
- **Data**: Contexto do banco de dados e migrações

## Modelo de Dados

- **Aluno**: Armazena informações de alunos (nome, email, telefone)
- **Curso**: Armazena informações de cursos (título, descrição, preço base, carga horária)
- **Matrícula**: Representa a relação N:N entre alunos e cursos, com informações adicionais como progresso, nota final e status

## Como Executar o Projeto

1. Clone este repositório
2. Configure a string de conexão do PostgreSQL no arquivo `appsettings.json`
3. Execute as migrações do Entity Framework Core para criar o banco de dados:
   ```
   dotnet ef database update
   ```
4. Execute o projeto:
   ```
   dotnet run
   ```

## Requisitos

- .NET 8.0 SDK
- PostgreSQL