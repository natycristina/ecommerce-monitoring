# 🛒 Mega Store

**E-commerce Platform | Product Management | Sales Monitoring & Analytics**

## About the Project

Mega Store is a web-based e-commerce platform designed to provide an online shopping experience while offering administrative tools for product management, order processing, inventory control, and sales monitoring.

The platform allows customers to browse available products, manage their shopping carts, and place orders. Administrators can manage the store's products and inventory, monitor sales performance, and access business indicators through an analytics dashboard.

The project initially focuses on two user roles: **Customer** and **Administrator**. Its architecture will be designed to support future improvements, additional features, and new user roles as the platform evolves.

## 🎯 Project Objectives

The main objective of Mega Store is to develop a complete e-commerce platform that integrates product management, online shopping, and business monitoring.

The platform aims to:

- Provide customers with a simple and intuitive shopping experience.
- Allow administrators to manage products, categories, inventory, and orders.
- Monitor sales performance through dashboards and analytical indicators.
- Organize and process business data to generate useful insights.
- Apply software engineering principles, good development practices, and automated testing.

## 👥 User Roles & Functionalities

The initial version of the platform will support two user roles.

### 1. Customer

Customers can access the platform to browse and purchase products.

**Planned functionalities:**

- User registration.
- User authentication and login.
- Password recovery.
- Browse available products.
- Search and filter products by category.
- View product details.
- Add and remove products from the shopping cart.
- Place orders.
- View purchase history.
- Track order status.

### 2. Administrator

Administrators are responsible for managing the store and monitoring its operations.

**Planned functionalities:**

- Secure authentication and access.
- Register, edit, and deactivate products.
- Manage product categories.
- Manage inventory and stock levels.
- View and manage customer orders.
- Update order statuses.
- Monitor sales performance.
- Access analytical dashboards and business indicators.

### User Management

The platform will initially use a single `User` entity to represent all registered users.

Different access levels will be managed through roles and authorization rules, such as:

- `CUSTOMER`
- `ADMIN`

This approach avoids unnecessary duplication of user information and allows the platform to support additional roles in the future.

## 📊 Sales Monitoring & Analytics

One of the main features of Mega Store will be its administrative monitoring dashboard.

The dashboard will provide an overview of the store's performance through indicators and graphical representations.

**Planned indicators:**

- Total sales.
- Total revenue.
- Number of orders.
- Products sold.
- Best-selling products.
- Products with low stock.
- Sales by period.
- Orders grouped by status.

Additional financial indicators, such as profit and profit margins, may be introduced in future versions based on product costs and other relevant business data.

## 🛠️ Technologies

The project is planned to use the following technologies:

| Layer                | Technology                  |
| -------------------- | --------------------------- |
| Backend              | .NET / ASP.NET Core Web API |
| Programming Language | C#                          |
| Frontend             | Angular                     |
| Frontend Language    | TypeScript                  |
| Database             | PostgreSQL                  |
| ORM                  | Entity Framework Core       |
| Authentication       | JWT                         |
| Backend Testing      | xUnit                       |
| Frontend Testing     | Angular testing framework   |
| Containerization     | Docker / Docker Compose     |
| Version Control      | Git / GitHub                |

## 🏗️ Project Structure

The project will use a single repository containing the backend, frontend, and documentation.

**Proposed structure:**

```text
mega-store/
│
├── backend/
│   └── MegaStore.sln
│
├── frontend/
│   └── mega-store-web/
│
├── docs/
│
├── docker-compose.yml
│
├── .gitignore
│
└── README.md
```

The structure may evolve as the project grows.

## 🚀 Development Roadmap

The project will be developed incrementally, following an initial MVP (Minimum Viable Product) approach.

- [x] Repository creation and initial documentation.
- [x] Backend solution setup.
- [ ] Database configuration and data modeling.
- [ ] User registration.
- [ ] Authentication and authorization.
- [ ] Product management.
- [ ] Category management.
- [ ] Shopping cart.
- [ ] Order creation and management.
- [ ] Inventory management.
- [ ] Sales monitoring and analytics API.
- [ ] Angular frontend development.
- [ ] Customer shopping interface.
- [ ] Administrator dashboard.
- [ ] Automated testing.
- [ ] Docker configuration.
- [ ] Final documentation and deployment preparation.

## 📌 Project Status

**Current status: Initial planning and documentation.**

The project is currently in its initial planning phase. Features will be implemented incrementally and documented as development progresses.

## 💡 About

Mega Store is a personal software development project created to explore and apply software engineering concepts through the development of a complete e-commerce application.

The project aims to strengthen practical knowledge of backend and frontend development, database design, API development, software architecture, automated testing, and data monitoring.
