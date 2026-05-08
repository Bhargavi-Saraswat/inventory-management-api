# Inventory Management API
A production-style Inventory Management REST API built using ASP.NET Core, Entity Framework Core, SQLite, xUnit, Swagger, and Docker.

---

## Features
- Product CRUD operations
- Inventory stock management
- Warehouse tracking
- DTO architecture
- Validation using Data Annotations
- Swagger API documentation
- Unit testing with xUnit
- Docker containerization
- SQLite database integration

---

## Tech Stack
- ASP.NET Core 8
- Entity Framework Core
- SQLite
- Swagger
- xUnit
- Docker

---

## API Endpoints

### Products
- GET /api/Products
- GET /api/Products/{id}
- POST /api/Products
- PUT /api/Products/{id}
- DELETE /api/Products/{id}

### Inventory
- POST /api/Inventory/add-stock
- PATCH /api/Inventory/{id}/adjust-stock

---

## Running Locally

### Run API
```bash
dotnet run
```

### Run Tests
```bash
dotnet test
```

### Build Docker Image
```bash
docker build -t inventory-api .
```

### Run Docker Container
```bash
docker run -p 8080:8080 inventory-api
```

### Swagger API Documentation
Open in browser:
```
http://localhost:8080/swagger
```

---

## Project Structure
```
InventoryAPI
│
├── Controllers
├── Models
├── DTOs
├── Data
├── Migrations
├── Dockerfile
├── README.md
│
└── InventoryAPI.Tests
```

---

## Author
Bhargavi Saraswat
