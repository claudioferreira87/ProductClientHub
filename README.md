# ProductClientHub API

A RESTful API for product and client management built with ASP.NET Core, following clean architecture principles. Developed as part of Rocketseat's Introduction to C# .NET Core course.

## 🚀 Technologies

- **ASP.NET Core** - Web framework
- **Entity Framework Core** - ORM for database operations
- **SQLite** - Lightweight database
- **FluentValidation** - Input validation

## 📁 Project Structure
```
ProductClientHub/
├── ProductClientHub.API/          # API layer (Controllers, Filters, Infrastructure)
├── ProductClientHub.Communication/ # Request/Response DTOs
└── ProductClientHub.Exceptions/    # Custom exceptions
```

## 🎯 Features

### Clients
- ✅ Create new client
- ✅ Get all clients
- ✅ Get client by ID
- ✅ Update client
- ✅ Delete client

### Products
- ✅ Create new product
- ✅ Get all products
- ✅ Delete product

## 🛠️ Setup

### Prerequisites
- .NET 8.0 SDK or higher
- Your favorite IDE (Rider, Visual Studio, VS Code)

### Running the project

1. Clone the repository
```bash
git clone https://github.com/claudioferreira87/ProductClientHub.git
cd ProductClientHub
```

2. Restore dependencies
```bash
dotnet restore
```

3. Run the application
```bash
cd ProductClientHub.API
dotnet run
```

The API will be available at `https://localhost:7XXX` (check the console output for the exact port)

## 📝 API Endpoints

### Clients
- `GET /api/clients` - Get all clients
- `GET /api/clients/{id}` - Get client by ID
- `POST /api/clients` - Create new client
- `PUT /api/clients/{id}` - Update client
- `DELETE /api/clients/{id}` - Delete client

### Products
- `GET /api/products` - Get all products
- `POST /api/products` - Create new product
- `DELETE /api/products/{id}` - Delete product

## 📚 Learning Resources

This project was built following the [Rocketseat C# .NET Core course](https://www.rocketseat.com.br/).

## 📄 License

This project is for educational purposes.

---

⭐ If you found this project helpful, consider giving it a star!
