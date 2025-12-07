# TodoApp Hexagonal Backend
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.8.1-blue)  ![Architecture](https://img.shields.io/badge/Architecture-Hexagonal-orange) 

A robust To-Do List application built to demonstrate **Hexagonal Architecture** principles using **.NET Framework 4.8.1**.

This project focuses on backend architecture, separation of concerns, and design patterns rather than frontend aesthetics. It utilizes **ASP.NET MVC** for the presentation layer and **Entity Framework** for data access, orchestrated through a **Unit of Work** pattern.

## 🚀 Features

*   **Task Management:** Create, Read, Update, and Delete (CRUD) operations for to-do items.
*   **Categories:** Organize tasks into specific categories.
*   **Database Generation:** Automatically creates the database with MSSQL
*   **Architecture:** Strict separation of concerns using Hexagonal (Ports and Adapters) architecture principles.

## 🏗 Architecture & Design Patterns

The solution is divided into loose-coupled layers to ensure maintainability and testability:

### Layers
*   **Core:** Contains the domain entities, abstract interfaces (Ports), and DTOs. This layer has no dependencies on other layers.
*   **Data:** Implements the data access interfaces (Adapters) using Entity Framework.
*   **Business:** Contains the application logic and service implementations.
*   **UI (ASP.NET MVC):** The presentation layer that interacts with the user.
*   **Utilities:** Cross-cutting concerns and helper classes.

### Patterns Used
*   **Hexagonal Architecture:** Decoupling the core logic from external dependencies (UI, Database).
*   **Generic Repository Pattern:** To minimize duplicate data access logic.
*   **Specific Repositories:** Custom repositories for `Todo` and `Category` classes for specific queries.
*   **Unit of Work:** To manage transactions and ensure data integrity across multiple repositories.
*   **Dependency Injection:** To manage dependencies between layers (via Interfaces).

## 🛠 Tech Stack

*   **Framework:** .NET Framework 4.8.1
*   **Web Framework:** ASP.NET MVC 5
*   **ORM:** Entity Framework 6
*   **Object Mapping:** AutoMapper
*   **Database:** MS SQL Server
*   **Language:** C#

## 📂 Project Structure

```text
TodoApp.Hexagonal-Backend/
├── Core/           # Abstracts, Entities, Interfaces, DTOs
├── Data/           # EF Context, UnitOfWork, Repository Implementations
├── Business/       # Service, Factory, AutoMapper
├── UI/             # Controllers, Views (ASP.NET MVC)
└── Utilities/      # GenericRepository, Helper
