# 🛒 OnlineShop

A full-featured e-commerce web application built with **ASP.NET Core MVC (.NET 8)**, **Entity Framework Core**, and **SQL Server**. It supports separate **Admin** and **Customer** areas, user authentication via **ASP.NET Core Identity**, a session-based shopping cart, and paginated product listings.

---

## 🚀 Tech Stack

| Layer            | Technology                                  |
|------------------|----------------------------------------------|
| Framework        | ASP.NET Core MVC (.NET 8)                    |
| Language         | C#                                           |
| ORM              | Entity Framework Core 8                      |
| Database         | SQL Server (also supports SQLite)            |
| Authentication   | ASP.NET Core Identity                        |
| UI               | Razor Views, HTML, CSS, Bootstrap            |
| Session          | ASP.NET Core Distributed Memory Cache        |
| Pagination       | X.PagedList.Mvc.Core                         |

---

## 📁 Project Structure
OnlineShop/
├── Areas/
│   ├── Admin/               # Admin panel (product, order management)
│   │   ├── Controllers/
│   │   └── Views/
│   └── Customer/            # Customer-facing shop
│       ├── Controllers/
│       └── Views/
├── Data/
│   └── ApplicationDbContext.cs   # EF Core DB context
├── Models/                  # Entity models (Product, Order, Cart, etc.)
├── Views/                   # Shared Razor views & layouts
├── Utility/                 # Helper classes & constants
├── Properties/
├── wwwroot/                 # Static files (CSS, JS, images)
├── Program.cs               # App entry point & service registration
├── appsettings.json         # Configuration & connection string
└── OnlineShop.csproj        # Project dependencies

---

## ✅ Features

### 👤 Authentication & Authorization
- User registration & login via **ASP.NET Core Identity**
- Email confirmation required for sign-in
- Role-based access — **Admin** vs **Customer**

### 🛍️ Customer Area
- Browse and search products
- Paginated product listings (X.PagedList)
- Add products to a **session-based shopping cart**
- Place and track orders

### 🔧 Admin Area
- Full **CRUD** for products and categories
- Manage and update customer orders
- View all registered users

### 🗃️ Database
- SQL Server via Entity Framework Core
- Code-first migrations
- Identity tables auto-generated

---

## ⚙️ Getting Started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (LocalDB or full instance)
- Visual Studio 2022 or VS Code

### Setup Steps

```bash
# 1. Clone the repository
git clone https://github.com/rmezanur521-boop/OnlineShop.git
cd OnlineShop
```

**2. Update connection string** in `appsettings.json`:

```json
"ConnectionStrings": {
  "db-connection": "Server=YOUR_SERVER;Database=OnlineShopDb;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```

```bash
# 3. Apply database migrations
dotnet ef database update

# 4. Run the application
dotnet run
```

App will be available at: **https://localhost:7xxx** (shown in terminal)

---

## 📦 NuGet Packages

| Package | Version |
|---|---|
| Microsoft.AspNetCore.Identity.EntityFrameworkCore | 8.0.23 |
| Microsoft.AspNetCore.Identity.UI | 8.0.23 |
| Microsoft.EntityFrameworkCore.SqlServer | 8.0.23 |
| Microsoft.EntityFrameworkCore.Tools | 8.0.23 |
| Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore | 8.0.19 |
| X.PagedList.Mvc.Core | 10.5.9 |

---

## 🗺️ Routing

| Area | Pattern | Description |
|---|---|---|
| Customer | `/{controller}/{action}/{id?}` | Default customer-facing pages |
| Admin | `/Admin/{controller}/{action}/{id?}` | Admin panel pages |

---

## 👤 Author

**Mezanur Rahman**
GitHub: [@rmezanur521-boop](https://github.com/rmezanur521-boop)

---

## 📄 License

This project is open source and available under the [MIT License](LICENSE).
