# CRUD Application

A simple console-based CRUD application for managing products, developed following Git Flow methodology.

## Features

- **Create**: Add new products with name, price, and stock information
- **Read**: View all products in the system
- **Update**: Modify existing product information
- **Delete**: Remove products from the system
- **Persistent Storage**: All data is saved to a JSON file

## Project Structure

```
CRUD/
├── Program.cs           # Main application entry point
├── Models/
│   └── Product.cs       # Product data model
├── Services/
│   └── ProductService.cs # Business logic for product operations
├── CRUD.csproj         # Project configuration
└── products.json       # Data storage (auto-created)
```

## Building and Running

```bash
dotnet build
dotnet run
```

## Git Flow Implementation

This project follows the Git Flow branching model with:

- `main` - Production branch
- `develop` - Development branch
- `feature/*` - Feature branches
- `hotfix/*` - Hotfix branches
- `release/*` - Release branches

## Requirements

- .NET 10
- C# 14.0

## License

MIT
