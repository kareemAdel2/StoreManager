# StoreManager

An **ASP.NET Core MVC** backend-focused web application built with **C#**, **Entity Framework Core**, and **SQL Server** for managing store categories, products, and customer orders.


## Core Functionality
- **Categories & Products:** Create, view, update, and manage store categories and products.
- **Orders & Stock Deduction:** Create orders with stock checks and automatic inventory deduction (`Product` stock decreases when an order is placed).
- **Validation:** Input validation using Data Annotations on models.
- **Database & Migrations:** Relational data modeling (`Category`, `Product`, `Order`, `OrderItem`) managed with Entity Framework Core and Microsoft SQL Server.

## Technologies Used
- **Language & Framework:** C#, ASP.NET Core MVC
- **Data Access:** Entity Framework Core, SQL Server
- **UI Layer:** ASP.NET Core Razor Views (basic HTML & Bootstrap markup for rendering forms and tables)

## Planned Improvements
- Cancel order status (`Cancelled`) with stock restoration instead of deleting orders.
- Multiple items within a single order.
- Web API endpoints and authentication/authorization.
