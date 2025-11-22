# **WolfAcademy – Data Access com Dapper e Arquitetura Limpa**

![License](https://img.shields.io/badge/license-MIT-blue.svg)
![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white)
![Language](https://img.shields.io/badge/language-C%23-239120?logo=csharp)
![Architecture](https://img.shields.io/badge/architecture-Clean%20Architecture-brightgreen.svg)
![Dapper](https://img.shields.io/badge/Dapper-MicroORM-orange.svg)
![Status](https://img.shields.io/badge/status-Active-success.svg)

---

# 🎯 **Sobre o Projeto**

WolfAcademy é um sistema de estudos em C# focado em **acesso a dados com Dapper**, seguindo uma **arquitetura limpa (Clean Architecture)** para garantir:

- Separação real de responsabilidades
- Testabilidade
- Baixo acoplamento entre camadas
- Manutenibilidade a longo prazo

Serve como base para CRUDs completos envolvendo:

- **Categoria**
- **Autor**
- **Carreira**
- **CarreiraItem**
- **Curso**
- **Estudante**
- **EstudanteCurso**

Cada entidade possui operações de:

✔ Listar
✔ Inserir
✔ Atualizar
✔ Deletar

Tudo através de um **Console interativo**.

---

# 🏗️ **Arquitetura da Solução**

```
WolfAcademy.sln
│
├── src/
│   ├── WolfAcademy.Domain/
│   ├── WolfAcademy.Infrastructure/
│   ├── WolfAcademy.Application/
│   ├── WolfAcademy.ConsoleApp/
│
└── tests/
    └── WolfAcademy.Tests/
```

---

## 🧠 **Responsabilidades por Camada**

### **📌 Domain**

Contém apenas **entidades**, **interfaces** e **regras puras**.

```
Models/
Interfaces/
ValueObjects/
```

Sem dependências externas.

---

### **📌 Infrastructure**

Implementa repositórios com **Dapper** e SQL bruto.

```
Repositories/
SqlStatements/
ConnectionFactory.cs
```

Depende apenas de **Domain**.

---

### **📌 Application**

Camada de serviços (use cases), regras de negócio e validações.

```
Services/
DTOs/
Handlers/
```

Depende de **Domain** e **Infrastructure**.

---

### **📌 ConsoleApp**

Interface interativa do usuário.

```
Menus/
Controllers/
Formatters/
```

Depende apenas de **Application**.

---

### **📌 Tests (xUnit)**

Testes unitários e de integração.

---

# 🔗 **Diagrama da Arquitetura**

```mermaid
flowchart LR

A[ConsoleApp] --> B[Application]
B --> C[Domain]
B --> D[Infrastructure]
D --> C
```

---

# 🔌 **Tecnologias Utilizadas**

- **.NET 8**
- **C# 12**
- **Dapper**
- **SQL Server**
- **xUnit**
- **Clean Architecture**
- **SOLID**
- **Console Application**

---

# 🚀 **Rodando o Projeto**

### 🔧 1. Clonar o repositório

```bash
git clone https://github.com/SEU_USUARIO/WolfAcademy.git
cd WolfAcademy
```

### 📦 2. Restaurar dependências

```bash
dotnet restore
```

### ⚙️ 3. Criar banco e tabelas (se necessário)

O projeto usa SQL Server.

O script base deve ficar em:

```
/sql/database.sql
```

Rodar no SQL Server Management Studio ou Azure Data Studio.

---

# ▶️ **Executar o Console**

```bash
cd src/WolfAcademy.ConsoleApp
dotnet run
```

Menu principal:

```
1 - Inserir dados
2 - Exibir entidades
3 - Atualizar
4 - Deletar
```

---

# 🧪 **Executar Testes**

```bash
cd tests/WolfAcademy.Tests
dotnet test
```

---

# 📁 **Estrutura Recomendada de Pastas Internas**

### Domain

```
Models/
Interfaces/
ValueObjects/
```

### Infrastructure

```
Repositories/
Sql/
Configuration/
```

### Application

```
Services/
DTOs/
Validators/
```

### ConsoleApp

```
Screens/
Menus/
Utils/
Formatters/
```

---

# 📌 **Princípios Aplicados**

- SOLID
- Clean Architecture
- Repository Pattern
- Separation of Concerns
- Dependency Injection
- Fail Fast Validation
- Dapper Micro-ORM
- DTOs + Entities separadas

---

# 🌟 **Futuras Melhorias**

- Logging com Serilog
- Migrations com DbUp ou FluentMigrator
- Console com menus coloridos e animações
- Migração para API Web (ASP.NET)
- Front em React ou Angular

---

# 📝 **Licença**

Este projeto está sob a licença MIT.
Sinta-se livre para copiar, usar e contribuir.

---

# 🤝 **Contribuições**

Pull requests são bem-vindos!
Sempre abra uma _issue_ antes para alinharmos a ideia.

---
