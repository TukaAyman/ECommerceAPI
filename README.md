# ECommerce API

A production-ready, scalable E-Commerce Backend API built with **ASP.NET Core 10**, following Clean Architecture, N-Tier principles, Repository Pattern, Unit of Work, Result Pattern, and JWT Authentication.

---

## 🏗 Solution Structure

```
ECommerceAPI/
├── ECommerceAPI.sln
├── ECommerceAPI.API/            ← Web API entry point (Controllers, Middleware, Extensions)
├── ECommerceAPI.BLL/            ← Business Logic (Services, Interfaces, Validators, Mappings)
├── ECommerceAPI.DAL/            ← Data Access (EF Core, Repositories, UnitOfWork, Migrations)
└── ECommerceAPI.Common/         ← Shared (Entities, DTOs, Results, Settings, Helpers)
```

---

## ✅ Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- SQL Server (local or Azure)
- Visual Studio 2022 / VS Code / Rider

---

## ⚙️ Installation & Setup

### 1. Clone the repository
```bash
git clone https://github.com/your-username/ECommerceAPI.git
cd ECommerceAPI
```

### 2. Configure the database connection
Edit `ECommerceAPI.API/appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER;Database=ECommerceDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

### 3. Configure JWT secret
Also in `appsettings.json` (use a strong, unique secret in production):
```json
"JwtSettings": {
  "Secret": "YourSuperSecretKeyThatIsAtLeast32CharactersLong!",
  "Issuer": "ECommerceAPI",
  "Audience": "ECommerceAPI-Clients",
  "ExpirationInMinutes": 1440
}
```

### 4. Restore NuGet packages
```bash
dotnet restore
```

### 5. Apply database migrations

> **Option A – Let the app auto-migrate** (enabled by default in Program.cs; the app calls `db.Database.Migrate()` on startup)

> **Option B – Run manually via CLI** (set `ECommerceAPI.API` as the startup project):
```bash
cd ECommerceAPI.API
dotnet ef migrations add InitialCreate --project ../ECommerceAPI.DAL --startup-project . --context AppDbContext
dotnet ef database update --project ../ECommerceAPI.DAL --startup-project . --context AppDbContext
```

### 6. Run the API
```bash
cd ECommerceAPI.API
dotnet run
```

---

## 📖 API Documentation (Scalar)

Once running, open:
```
https://localhost:7001/scalar
```

Scalar provides interactive API documentation with JWT authentication support.

---

## 🔑 Seeded Test Accounts

| Role     | Email                   | Password       |
|----------|-------------------------|----------------|
| Admin    | admin@ecommerce.com     | Admin@123456   |
| Customer | *(register via API)*    | *(your choice)*|

**To get a JWT token:**
```http
POST /api/auth/login
Content-Type: application/json

{
  "email": "admin@ecommerce.com",
  "password": "Admin@123456"
}
```
Copy the `token` from the response and paste it into the Scalar **Bearer Token** field.

---

## 📋 API Endpoints

### 🔐 Authentication
| Method | Endpoint             | Auth      | Description                     |
|--------|----------------------|-----------|---------------------------------|
| POST   | /api/auth/register   | Public    | Register a new customer account |
| POST   | /api/auth/login      | Public    | Login and receive JWT token      |

### 📦 Categories
| Method | Endpoint                     | Auth       | Description              |
|--------|------------------------------|------------|--------------------------|
| GET    | /api/categories              | Public     | Get all categories       |
| GET    | /api/categories/{id}         | Public     | Get category by ID       |
| POST   | /api/categories              | Admin only | Create category          |
| PUT    | /api/categories/{id}         | Admin only | Update category          |
| DELETE | /api/categories/{id}         | Admin only | Delete category          |
| POST   | /api/categories/{id}/image   | Admin only | Upload category image    |

### 🛍 Products
| Method | Endpoint                    | Auth       | Description                              |
|--------|-----------------------------|------------|------------------------------------------|
| GET    | /api/products               | Public     | Get products (filter, search, paginate)  |
| GET    | /api/products/{id}          | Public     | Get product details                      |
| POST   | /api/products               | Admin only | Create product                           |
| PUT    | /api/products/{id}          | Admin only | Update product                           |
| DELETE | /api/products/{id}          | Admin only | Delete product                           |
| POST   | /api/products/{id}/image    | Admin only | Upload product image                     |

**Product Query Parameters:**
```
GET /api/products?categoryId=1&name=phone&minPrice=100&maxPrice=1000
                 &sortBy=price&sortDescending=false
                 &pageNumber=1&pageSize=10
```

### 🛒 Cart (Authenticated)
| Method | Endpoint                 | Auth    | Description              |
|--------|--------------------------|---------|--------------------------|
| GET    | /api/cart                | Bearer  | Get current user's cart  |
| POST   | /api/cart                | Bearer  | Add item to cart         |
| PUT    | /api/cart                | Bearer  | Update item quantity      |
| DELETE | /api/cart/{productId}    | Bearer  | Remove item from cart    |

### 📝 Orders (Authenticated)
| Method | Endpoint           | Auth    | Description                          |
|--------|--------------------|---------|--------------------------------------|
| POST   | /api/orders        | Bearer  | Place order from current cart        |
| GET    | /api/orders        | Bearer  | View order history                   |
| GET    | /api/orders/{id}   | Bearer  | Get order details                    |

### 🖼 Images
| Method | Endpoint           | Auth       | Description               |
|--------|--------------------|------------|---------------------------|
| POST   | /api/image/upload  | Admin only | Upload image, get URL back |

---

## 🧱 Architecture

### Layers
- **API** – Controllers, Middleware, DI Extensions
- **BLL** – Services, Interfaces, AutoMapper Profiles, FluentValidation Validators
- **DAL** – AppDbContext, Entity Configurations, Generic/Specific Repositories, Unit of Work
- **Common** – Entities, DTOs, Result Pattern, Settings, Helpers

### Patterns & Principles
- N-Tier / Clean Architecture
- Repository Pattern (Generic + Specific)
- Unit of Work
- DTO Pattern
- Result Pattern (`Result<T>`)
- SOLID Principles
- Dependency Injection
- Async/Await throughout

---

## 📦 NuGet Packages

### ECommerceAPI.API
| Package | Version |
|---------|---------|
| Microsoft.AspNetCore.Authentication.JwtBearer | 10.0.0 |
| Microsoft.AspNetCore.OpenApi | 10.0.0 |
| Scalar.AspNetCore | 2.5.6 |
| AutoMapper | 14.0.0 |
| FluentValidation.AspNetCore | 11.3.0 |
| Microsoft.AspNetCore.Identity.EntityFrameworkCore | 10.0.0 |
| Microsoft.EntityFrameworkCore.Design | 10.0.0 |

### ECommerceAPI.BLL
| Package | Version |
|---------|---------|
| AutoMapper | 14.0.0 |
| FluentValidation.AspNetCore | 11.3.0 |
| Microsoft.IdentityModel.Tokens | 8.9.0 |
| System.IdentityModel.Tokens.Jwt | 8.9.0 |

### ECommerceAPI.DAL
| Package | Version |
|---------|---------|
| Microsoft.EntityFrameworkCore | 10.0.0 |
| Microsoft.EntityFrameworkCore.SqlServer | 10.0.0 |
| Microsoft.EntityFrameworkCore.Tools | 10.0.0 |
| Microsoft.AspNetCore.Identity.EntityFrameworkCore | 10.0.0 |

---

## 📹 Postman Testing Video

> Add your Postman/video link here after recording.

---

## 🔧 Environment Notes

- Images are saved to `ECommerceAPI.API/wwwroot/uploads/` and served at `/uploads/{filename}`
- The app auto-migrates the database on startup in Development
- JWT tokens expire after 1440 minutes (24 hours) by default — configurable in `appsettings.json`
- UserId is **always** extracted from JWT claims — never accepted in request bodies
