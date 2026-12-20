# 🎨 ArtGallery Web API

An ASP.NET Core Web API for managing an art gallery: art pieces, categories, customers, and loyalty cards. Built with Entity Framework Core and the Repository pattern.

> 📚 This is a practice project built for learning purposes.

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4)
![C#](https://img.shields.io/badge/C%23-239120)
![EF Core](https://img.shields.io/badge/EF%20Core-Code%20First-blue)

## 📑 Table of Contents

- [Features](#-features)
- [Tech Stack](#-tech-stack)
- [Data Model](#-data-model)
- [Project Structure](#-project-structure)
- [Getting Started](#-getting-started)
- [API Endpoints](#-api-endpoints)
- [Roadmap](#-roadmap)
- [License](#-license)

## ✨ Features

- CRUD operations for art pieces, categories, customers, and loyalty cards
- Add an art piece linked to an existing customer and one or more categories
- List art pieces ordered by price (highest first), including category and owner info
- Group art pieces by category with count and average price per category
- List customers who own at least one art piece
- Generic repository plus specific repositories per entity
- Code-first database with EF Core migrations
- Interactive API docs with Swagger

## 🛠 Tech Stack

| Layer | Technology |
|---|---|
| Language | C# |
| Framework | ASP.NET Core Web API (.NET 8) |
| ORM | Entity Framework Core |
| Database | SQL Server |
| Docs | Swagger / OpenAPI |
| CI | GitHub Actions |

## 🗂 Data Model

| Entity | Relationship |
|---|---|
| Customer ↔ LoyaltyCard | One-to-one |
| Customer → ArtPieces | One-to-many |
| ArtPieces ↔ Categories | Many-to-many |

## 📁 Project Structure

```
WebApplication1/
├── Controllers/
│   ├── ArtPiecesController.cs
│   ├── CategoryController.cs
│   ├── CustomerController.cs
│   └── LoyaltyCardController.cs
├── appdbcontext/
│   └── Appcontext.cs            # EF Core DbContext and relationships
├── models/
│   ├── artpieces.cs
│   ├── Category.cs
│   ├── customer.cs
│   └── loyaltycard.cs
├── Repos/
│   ├── interfaces/              # Repository contracts
│   └── implmentation/
│       ├── GenaricRepo.cs       # Generic repository
│       ├── ArtRepo.cs
│       ├── CatRepo.cs
│       ├── CusRepo.cs
│       └── LoyalRepo.cs
├── Migrations/                  # EF Core migrations
├── Properties/
│   └── launchSettings.json
├── Program.cs                   # Entry point and dependency injection
├── appsettings.json
├── appsettings.Development.json
└── WebApplication1.csproj
```

## 👤 Developer

**Nour Mohamed**

- GitHub: [@noursaicoo](https://github.com/noursaicoo)
