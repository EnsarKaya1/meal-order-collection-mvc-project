# Meal Order Collection – ASP.NET Core MVC

An **ASP.NET Core 10.0 MVC** web application for tracking and collecting pre-ordered university cafeteria meals by Order ID.

Developed for the **Web Programming** course.

## ✨ Features

- **Home Dashboard (`/`):** Displays cafeteria information, current date, total count of collected meal orders (`ViewBag` & `ViewData`), and a table of collected orders.
- **All Orders (`/Home/AllOrders`):** Lists all 20 sample meal orders in the in-memory repository along with their collection status and quick links to details.
- **Order Details (`/Home/OrderDetails/{ID}`):** Route-parameterized detail page showing student name, menu item, collection status, and timestamp for a specific order.
- **Collect a Meal (`GET/POST /Home/Collection`):** Form with ASP.NET Core **Model Binding** that validates an entered `OrderID` (`O001`–`O020`), prevents duplicate collection with a clear timestamped warning, and marks pending orders as collected.

## 🧱 Project Structure

```
MealOrderCollection/
├── Controllers/
│   └── HomeController.cs       # MVC actions: Index, AllOrders, OrderDetails, Collection (GET/POST)
├── Models/
│   ├── MealOrder.cs            # Entity model (OrderID, StudentName, MealName, Collected, CollectedAt)
│   └── Repository.cs           # Static in-memory data store seeded with 20 sample orders
├── Views/
│   ├── Home/
│   │   ├── Index.cshtml        # Collected orders dashboard
│   │   ├── AllOrders.cshtml    # Full order list
│   │   ├── OrderDetails.cshtml # Single order detail view
│   │   └── Collection.cshtml   # Order collection form & status alerts
│   ├── Shared/
│   │   └── _Layout.cshtml      # Shared navigation header, styling, and footer
│   └── _ViewStart.cshtml
├── Program.cs                  # Application entry point & default MVC routing
└── MealOrderCollection.csproj
```

## 🛠️ Concepts Demonstrated

- **MVC Pattern** (Models, Razor Views, Controllers)
- **Conventional Routing** (`/Controller/Action/{id?}`) & route parameter binding
- **Model Binding** (`[HttpGet]` / `[HttpPost]` form submission)
- **Passing Data to Views** via strongly-typed `@model`, `ViewBag`, and `ViewData`
- **Shared Razor Layouts** (`_Layout.cshtml`, `_ViewStart.cshtml`)
- **LINQ Queries** on an in-memory static repository

## ▶️ Prerequisites & Run

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet restore
dotnet run
```

Then open the local URL printed in the terminal (e.g., `http://localhost:5157`) in your browser.

## 👤 Author

**Ensar Kaya** – [@EnsarKaya1](https://github.com/EnsarKaya1)
