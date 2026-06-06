# 🎬 Movie Collection — ASP.NET Core API + Razor Pages UI

A full CRUD movie management application built with **ASP.NET Core 8**, **Entity Framework Core**, **PostgreSQL**, and **Razor Pages**.  
This project demonstrates clean architecture, DTO validation, global exception handling, and a polished Swagger API with XML documentation.

---

## 🚀 Features

### **Backend API (MovieCollectionApi)**
- Full CRUD for Movies  
- Search + sorting  
- DTO validation  
- Global exception middleware  
- Logging pipeline (UI → Service → API → Database)  
- Swagger/OpenAPI with XML comments  
- PostgreSQL database integration  

### **Frontend UI (MovieCollectionUI)**
- Razor Pages interface  
- Create / Edit / Delete movies  
- Search + sorting  
- API service layer  
- Success/error notifications  
- Clean, simple Bootstrap layout  

---

## 🛠️ Tech Stack

- **ASP.NET Core 8 Web API**
- **ASP.NET Core Razor Pages**
- **Entity Framework Core**
- **PostgreSQL**
- **Swagger / OpenAPI**
- **C#**
- **Bootstrap**

---

## 📘 What This Project Demonstrates

- Multi‑project .NET solution structure  
- Clean API design with DTOs and validation  
- Razor Pages UI consuming a REST API  
- EF Core with PostgreSQL  
- Global exception handling  
- Logging pipeline  
- Swagger documentation  
- Separation of concerns (UI → Service → API → Database)  

---

## 🔮 Future Enhancements

The database includes **11 tables**, but this version focuses on the **Movies** table.

Planned expansions include:

- Actors, Genres, Studios, Awards  
- Many‑to‑many relationships  
- UI pages for all entities  
- Dashboard and analytics  
- Improved styling and layout  

---

## 📂 Project Structure

MovieCollection/
│
├── MovieCollectionApi/     # Backend API
├── MovieCollectionUI/      # Razor Pages frontend
└── MovieCollection.sln     # Unified solution


Both projects load from the same solution for easy development and deployment.

---

## 🧪 Running the Project Locally

### 1. Clone the repository

```bash
git clone https://github.com/YOUR_USERNAME/MovieCollection.git
```
Configure PostgreSQL connection strings
Both projects require a PostgreSQL connection string.

Update the following files:

MovieCollectionApi/appsettings.json

MovieCollectionUI/appsettings.json

📌 Database Note
During development, the PostgreSQL database was not hosted locally.
It ran on a separate machine on the local network.

To run the project yourself:

Point the connection string to your own PostgreSQL instance

This can be local (localhost), remote, or cloud‑hosted

Example connection string:
"ConnectionStrings": {
  "DefaultConnection": "Host=YOUR_HOST;Port=5432;Database=MovieCollection;Username=YOUR_USER;Password=YOUR_PASSWORD"
}

Run the API
cd MovieCollectionApi
dotnet run
Swagger will be available at:  https://localhost:PORT/swagger

Run the UI
cd MovieCollectionUI
dotnet run

📄 License
MIT
