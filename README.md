# Todo API
API REST para gerenciamento de tarefas (ToDo), desenvolvida com .NET seguindo Clean Architecture e princípios de SOLID.

## Tecnologias Utilizadas
	- .NET 8
	- Entity Framework Core
	- SQL Server
	- Docker
	- xUnit + Moq para testes unitários
	- Swagger para documentação da API

## Arquitetura
	o projeto segue a Clean Architecture, com as seguintes camadas:

	- Domain: Regras de negócio e entidades
	- Application: Serviços e caso de uso
	- Infrastructure: acesso a dados (EF Core)
	- API: Controllers e configuração da aplicação

## Exeecutando local
	- dotnet restore
	- dotnet build
	- dotnet run
	- swagger disponível em http://localhost:5087/swagger

## Executando com Docker
	Pré-requisitos: Docker instalado e rodando
	
	Subir aplicação e banco de dados
		- Abrir terminal ou bash
		- docker compose up --build
		- http://localhost:8080/swagger
## Banco de dados
	- As migrations são aplicadas automaticamente ao iniciar a aplicação
