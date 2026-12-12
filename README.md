# Sistema de Cadastro e Login | User Authentication

Aplicação web acadêmica em C# para estudar cadastro de usuários, autenticação e persistência de dados com ASP.NET Core MVC e MySQL.

## Funcionalidades

- Cadastro com nome, e-mail e senha e verificação de e-mail duplicado.
- Login, logout e controle de acesso à página autenticada.
- Hash de senhas com `PasswordHasher`.
- Autenticação por cookies e consultas SQL parametrizadas.
- Acesso assíncrono ao banco de dados.

## Tecnologias

C# · .NET 10 · ASP.NET Core MVC · Razor · MySQL · HTML · CSS · Bootstrap · Git

## Arquitetura

| Componente | Responsabilidade |
| --- | --- |
| Controllers | Receber requisições e coordenar a autenticação |
| Models | Representar usuários e dados de login |
| Repositories | Consultar e persistir dados no MySQL |
| Views | Exibir as interfaces de cadastro e login |

## Execução local

Pré-requisitos: SDK .NET 10, MySQL e Visual Studio compatível ou terminal.

1. Clone o repositório.
2. Revise e execute o script de criação do banco em [script.txt](script.txt) em um ambiente de desenvolvimento.
3. Na pasta `ProjetoLogin2B`, configure `ConnectionStrings:Connection` com User Secrets ou variável de ambiente. Use credenciais do seu banco local e não as publique.
4. Execute `dotnet restore` e `dotnet run` na pasta do projeto, ou abra a solução `ProjetoLogin2B.slnx` no Visual Studio.
5. Abra o endereço local exibido no terminal.

## Aprendizados

Arquitetura MVC, injeção de dependências, separação da persistência, modelagem de usuários, autenticação e versionamento com Git.

Projeto educacional; não destinado a uso em produção.

## Validação funcional

Testes manuais realizados pelo autor em ambiente local em 12/12/2026, utilizando um banco MySQL já configurado:

- [x] Compilação sem erros
- [x] Cadastro de usuário
- [x] Login com credenciais válidas
- [x] Logout
- [x] Rejeição de e-mail duplicado
- [x] Rejeição de senha incorreta

A instalação em um banco recém-criado e os testes automatizados ainda não foram verificados. Esta validação funcional não equivale a uma auditoria de segurança.
