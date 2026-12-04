# Sistema Bancário API — Desafio 03 (Desenvolvimento de APIs e Serviços Web)

**Estudante:** Jonathan Teixeira  
**Repositório GitHub:** *(Insira aqui o link do seu repositório após realizar o push)*  
**Tecnologias Utilizadas:** ASP.NET Core Web API (.NET), Entity Framework Core, MySQL, Autenticação JWT, Swagger (OpenAPI), HTML5, JavaScript (Fetch API) e Bootstrap 5.

---

## 1. Visão Geral do Projeto

O **Sistema Bancário API** é uma aplicação RESTful desenvolvida em ASP.NET Core para gerenciamento de contas bancárias (`Corrente` e `Poupanca`), controle de acesso baseado em perfis (`Admin` e `Gerente`) e execução de movimentações financeiras (depósitos, saques com regras específicas por modalidade e aplicação de rendimento). O projeto conta com documentação interativa via Swagger e uma interface web responsiva integrada em `wwwroot/index.html` utilizando Bootstrap 5.

---

## 2. Arquitetura Adotada

A aplicação foi estruturada seguindo o padrão de **Arquitetura em Camadas** com separação clara de responsabilidades e uso de **Injeção de Dependência (DI)** nativa do ASP.NET Core:

```text
SistemaBancarioAPI/
├── Controllers/       # Camada de apresentação HTTP (rotas, status codes e autorização)
├── Services/          # Camada de regras de negócio, validações e geração de tokens JWT
├── Repositories/      # Camada de acesso a dados e abstração de consultas (Repository Pattern)
├── Data/              # Contexto do Entity Framework Core (AppDbContext)
├── Models/            # Entidades mapeadas para as tabelas do banco de dados MySQL
├── DTOs/              # Objetos de transferência de dados e validações de entrada
├── Migrations/        # Histórico de versionamento do esquema do banco de dados
└── wwwroot/           # Interface web responsiva (HTML + Bootstrap 5 + Fetch API)
