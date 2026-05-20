# CrudApp — ASP.NET Core MVC CRUD Management System

A production-quality CRUD management system built with C#, ASP.NET Core 8 MVC, SQL Server, and Bootstrap 5.

---

## ✅ Features

- **Authentication** — Register / Login / Logout with cookie-based auth & BCrypt password hashing
- **Dashboard** — Stats overview (total products, active, users, inventory value), recent products, low-stock alerts
- **Products CRUD** — Create, Read, Update, Delete with search, filter, sort, pagination
- **Toggle Status** — Activate/deactivate products inline without page reload (AJAX)
- **Clean UI** — Sidebar navigation, responsive layout, Bootstrap 5 + custom CSS

---

## 🛠 Tech Stack

| Layer       | Technology                          |
|-------------|-------------------------------------|
| Language    | C# 12                               |
| Framework   | ASP.NET Core 8 MVC                  |
| ORM         | Entity Framework Core 8             |
| Database    | SQL Server (LocalDB for development)|
| Auth        | Cookie Authentication + BCrypt      |
| Frontend    | HTML5, CSS3, JavaScript ES6         |
| UI Library  | Bootstrap 5.3, Bootstrap Icons      |

---

## 🚀 Getting Started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server](https://www.microsoft.com/en-us/sql-server) or SQL Server Express / LocalDB
- Visual Studio 2022 / VS Code / Rider

### 1. Clone & Configure

```bash
git clone <your-repo-url>
cd CrudApp
```

Edit `appsettings.json` to set your connection string:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=CrudAppDb;Trusted_Connection=True;"
}
```

For SQL Server Express:
```
Server=.\\SQLEXPRESS;Database=CrudAppDb;Trusted_Connection=True;
```

For full SQL Server with credentials:
```
Server=YOUR_SERVER;Database=CrudAppDb;User Id=sa;Password=YOUR_PASSWORD;TrustServerCertificate=True;
```

### 2. Install Dependencies

```bash
dotnet restore
```

### 3. Apply Database Migrations

The database is auto-created on first run via `EnsureCreated()`.

Or run manually:
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 4. Run the App

```bash
dotnet run
```

Navigate to `https://localhost:5001`

---

## 🔑 Default Admin Account

| Field    | Value               |
|----------|---------------------|
| Email    | admin@crudapp.com   |
| Password | Admin@123           |

---

## 📁 Project Structure

```
CrudApp/
├── Controllers/
│   ├── AccountController.cs    # Login, Register, Logout
│   ├── HomeController.cs       # Dashboard
│   └── ProductsController.cs  # Full CRUD + toggle status
├── Data/
│   └── AppDbContext.cs         # EF Core DbContext with seed data
├── Models/
│   ├── User.cs                 # User entity
│   └── Product.cs              # Product entity
├── ViewModels/
│   └── AuthViewModels.cs       # Login & Register form models
├── Views/
│   ├── Account/
│   │   ├── Login.cshtml
│   │   └── Register.cshtml
│   ├── Home/
│   │   └── Index.cshtml        # Dashboard
│   ├── Products/
│   │   ├── Index.cshtml        # List + search/filter/sort + delete modal
│   │   ├── Create.cshtml
│   │   ├── Edit.cshtml
│   │   └── Details.cshtml
│   └── Shared/
│       └── _Layout.cshtml      # Sidebar + topbar shell
├── wwwroot/
│   ├── css/site.css            # Full custom stylesheet
│   └── js/site.js              # Sidebar, password toggle, UX
├── appsettings.json
├── Program.cs
└── CrudApp.csproj
```

---

## 🗄 Database Schema

### Users
| Column       | Type         | Notes              |
|--------------|--------------|--------------------|
| Id           | int (PK)     | Auto-increment     |
| FullName     | varchar(100) |                    |
| Email        | varchar(100) | Unique             |
| PasswordHash | varchar(max) | BCrypt             |
| Role         | varchar(20)  | "Admin" / "User"   |
| CreatedAt    | datetime     |                    |

### Products
| Column          | Type           | Notes           |
|-----------------|----------------|-----------------|
| Id              | int (PK)       | Auto-increment  |
| Name            | varchar(200)   |                 |
| Description     | varchar(500)   | Nullable        |
| Category        | varchar(100)   |                 |
| Price           | decimal(18,2)  |                 |
| Stock           | int            |                 |
| SKU             | varchar(50)    | Nullable        |
| IsActive        | bit            | Default: true   |
| CreatedAt       | datetime       |                 |
| UpdatedAt       | datetime       | Nullable        |
| CreatedByUserId | int (FK)       | → Users.Id      |

---

## 🔒 Security

- Passwords hashed with BCrypt (work factor 10)
- CSRF protection on all POST forms (`[ValidateAntiForgeryToken]`)
- Cookie authentication with configurable expiry
- All non-auth routes protected with `[Authorize]`

---

## 📸 Screenshots

| Page        | Description                             |
|-------------|-----------------------------------------|
| Login       | Clean auth card with demo credentials   |
| Register    | Full registration with validation       |
| Dashboard   | Stats cards + recent products + alerts  |
| Products    | Paginated table with search/filter      |
| Create/Edit | Sectioned form with tips panel          |
| Details     | Product detail view with metadata       |

---

## 🔧 Extending the App

To add a new entity (e.g. **Orders**):

1. Create `Models/Order.cs`
2. Add `DbSet<Order>` to `AppDbContext.cs`
3. Run `dotnet ef migrations add AddOrders`
4. Create `Controllers/OrdersController.cs`
5. Add views in `Views/Orders/`
6. Add sidebar link in `_Layout.cshtml`

---

## 📄 License

MIT — free to use and modify.
