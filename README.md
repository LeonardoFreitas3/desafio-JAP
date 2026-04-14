# Sistema de Gestão de Aluguer de Veículos

## Visão Geral

Este projeto foi desenvolvido no âmbito de um desafio técnico, com o objetivo de conceber e implementar uma aplicação web para gestão de aluguer de veículos.

A aplicação permite gerir três entidades principais:

* Veículos
* Clientes
* Contratos

A solução encontra-se dividida em duas componentes:

* **Backend**: ASP.NET Core Web API com Entity Framework Core e SQL Server
* **Frontend**: Vue 3 com Vite, Vue Router, Pinia e Axios

A aplicação permite realizar operações completas de criação, consulta, edição e remoção de registos, bem como validar a disponibilidade de veículos, calcular o custo de contratos e aplicar regras de negócio.

---

## Funcionalidades

### Veículos

* Criar veículos
* Listar veículos
* Editar veículos
* Remover veículos
* Prevenir duplicação de matrículas
* Definir tarifa diária e estado operacional do veículo

### Clientes

* Criar clientes
* Listar clientes
* Editar clientes
* Remover clientes
* Prevenir duplicação de email e carta de condução
* Validar o formato dos dados introduzidos

### Contratos

* Criar contratos de aluguer
* Listar contratos
* Validar a disponibilidade do veículo num determinado período
* Calcular o valor do contrato com base na duração e tarifa diária
* Impedir situações inválidas do ponto de vista operacional

---

## Stack Tecnológica

### Backend

* ASP.NET Core Web API
* C#
* Entity Framework Core
* SQL Server
* Swagger / OpenAPI

### Frontend

* Vue 3
* Vite
* Vue Router
* Pinia
* Axios
* HTML / CSS / JavaScript / TypeScript

---

## Estrutura do Projeto

```text
backend/
  RentalCars/
    RentalCarsAPI/
      Controllers/
      Data/
      DTOs/
      Models/
      Services/
      Program.cs
      appsettings.json

frontend/
  src/
    api/
    assets/
    components/
    router/
    stores/
    types/
    utils/
    views/
    App.vue
    main.ts
```

---

## Como Executar o Projeto Localmente

### 1. Clonar o repositório

```bash
git clone <URL_DO_REPOSITORIO>
cd <NOME_DO_REPOSITORIO>
```

### 2. Executar o backend

Aceder à pasta do backend:

```bash
cd backend/RentalCars/RentalCarsAPI
```

Restaurar dependências:

```bash
dotnet restore
```

Aplicar as migrations:

```bash
dotnet ef database update
```

Executar a API:

```bash
dotnet run
```

A API ficará disponível no endereço indicado no terminal ou no perfil de arranque do Visual Studio.

Swagger:

```text
https://localhost:<PORTA>/swagger
```

---

### 3. Executar o frontend

Num novo terminal:

```bash
cd frontend
```

Instalar dependências:

```bash
npm install
```

Executar a aplicação:

```bash
npm run dev
```

O frontend ficará disponível em:

```text
http://localhost:5173
```

---

## Configuração da Aplicação

Certifica-te de que o frontend aponta para o endereço correto do backend.

Exemplo:

```ts
baseURL: 'https://localhost:7063/api'
```

Adicionalmente, o backend deve ter CORS configurado para permitir pedidos provenientes do frontend.

---

## Base de Dados

A aplicação utiliza **SQL Server** com **Entity Framework Core** (code first).

As migrations são utilizadas para manter o esquema da base de dados sincronizado com o modelo da aplicação.

Criar uma nova migration:

```bash
dotnet ef migrations add NomeDaMigration
```

Atualizar a base de dados:

```bash
dotnet ef database update
```

O projeto inclui dados de exemplo (dummy data) para facilitar a demonstração e testes.

---

## Decisões Técnicas

### 1. Separação entre frontend e backend

A aplicação foi desenvolvida com uma arquitetura desacoplada, separando claramente frontend e backend. Esta abordagem facilita a manutenção, escalabilidade e integração com outros sistemas.

### 2. ASP.NET Core Web API

Escolhido pela sua robustez, desempenho e suporte nativo a injeção de dependências, permitindo uma estrutura clara e organizada.

### 3. Entity Framework Core

Permite simplificar o acesso à base de dados e gerir alterações ao esquema através de migrations.

### 4. SQL Server

Utilizado por ser um requisito explícito do desafio.

### 5. Utilização de DTOs

Permite controlar os dados expostos pela API, reduzir o acoplamento com o modelo de persistência e tornar a comunicação com o frontend mais clara.

### 6. Vue 3

Selecionado para desenvolvimento rápido de uma SPA, com organização modular baseada em componentes.

### 7. Pinia

Utilizado para gestão centralizada de estado, permitindo separar lógica de negócio da apresentação.

### 8. Vue Router

Responsável pela navegação entre as diferentes áreas da aplicação.

### 9. Axios

Utilizado para centralizar a comunicação com a API e simplificar as chamadas HTTP.

### 10. Regras de negócio no backend

Validações críticas, como disponibilidade de veículos e cálculo de contratos, são tratadas no backend para garantir consistência e integridade dos dados.

---

## Diagramas de Arquitetura

Para melhor compreensão da estrutura do sistema, foram desenvolvidos diagramas com base no modelo C4.

### C2 — Diagrama de Containers

![C2](diagramas/C2_Container_Sistema.png)

Este diagrama apresenta a visão geral da arquitetura do sistema, identificando os principais contentores e a forma como interagem entre si.

É possível observar a separação entre:
- Frontend (aplicação Vue.js)
- Backend (ASP.NET Core Web API em .NET 10)
- Base de dados (SQL Server)

O frontend comunica com o backend através de uma API REST (HTTP/JSON), e o backend acede à base de dados utilizando Entity Framework Core.

---

### C3 — Diagrama de Componentes do Backend

![C3 Backend](diagramas/C3_Backend_Componentes.png)

Este diagrama detalha a organização interna do backend.

A arquitetura encontra-se estruturada em camadas:
- Controllers: responsáveis por receber pedidos HTTP
- Services: responsáveis pela lógica de negócio
- Data Layer (AppDbContext + Entity Framework Core): responsável pelo acesso a dados

São também utilizados:
- DTOs para transferência de dados
- Models para representar as entidades do domínio

Esta separação permite garantir baixo acoplamento e melhor manutenção do código.

---

## Melhorias Futuras

* Implementação de testes unitários
* Autenticação e autorização
* Filtros e pesquisa avançada
* Paginação de resultados
* Gestão completa de contratos (edição e cancelamento)
* Middleware global de tratamento de erros
* Dockerização da aplicação
* Integração com pipelines CI/CD

