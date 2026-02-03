# 📘 WalletWise - Comprehensive Project Documentation

**WalletWise** is a personal finance management platform designed to help users track expenses, manage loans, and plan investments. This project implements a **modern microservices-ready architecture** with a single **React Frontend** that can communicate with either a **.NET Core Backend** or a **Spring Boot Backend**.

---

## 🏗 High-Level Architecture

The project follows a **Client-Server Architecture**. The Frontend is a Single Page Application (SPA), and the Backend exposes RESTful APIs.

```mermaid
graph TD
    User((User))
    Frontend[Frontend (React + Vite)]
    NetBackend[.NET Core Web API]
    SpringBackend[Spring Boot API]
    DB[(SQL Database)]

    User -->|Interacts| Frontend
    Frontend -->|HTTP Requests| NetBackend
    Frontend -.->|Switchable| SpringBackend
    NetBackend -->|EF Core Used| DB
    SpringBackend -->|JPA/Hibernate Used| DB
```

---

## 🚀 1. Frontend (`Frontend-latest`)

The frontend is built using **React** with **Vite** for fast development and **Tailwind CSS** for styling.

### 🛠 Tech Stack
- **Framework:** React 18
- **Build Tool:** Vite (Faster than Webpack)
- **Styling:** Tailwind CSS + MUI (Material UI)
- **State Management:** React Hooks (useState, useEffect, useContext)
- **Routing:** React Router DOM (Single Page Navigation)
- **HTTP Client:** Axios (Proxy configured for backend)

### 📂 Folder Structure
| Folder | Purpose |
|--------|---------|
| `src/components` | Reusable UI elements (Buttons, Cards, Inputs). |
| `src/pages` | Full views/routes (Dashboard, Login, Investments). |
| `src/routes` | Route definitions (Private/Public routes). |
| `src/services` | API handling files. `api.js` manages Axios instances and Interceptors. |
| `src/contexts` | Global state (AuthContext for user login state). |
| `src/utils` | Helper functions (e.g., currency formatting). |

### 🔑 Key Concepts
- **Component-Based Architecture:** The UI is broken down into small, reusable pieces (Components) like `AmountCard`, `Navbar`.
- **Hooks (`useEffect`, `useState`):**
  - `useState`: Manages local state (e.g., storing form input).
  - `useEffect`: Handles side effects (e.g., fetching data when the page loads).
- **Axios Interceptors (`services/api.js`):**
  - **Request Interceptor:** Automatically attaches the JWT Token (`Authorization: Bearer xyz`) to every request.
  - **Response Interceptor:** Handles global errors (e.g., auto-logout on 401 Unauthorized).
- **Proxying:** Vite is configured to proxy requests (e.g., `/api/users`) to the backend URL to avoid CORS while developing.

---

## 🏛 2. Backend - .NET Core (`WalletWise.API`)

This backend is built using **.NET 9.0 Web API** following the **Repository Pattern** and **Clean Architecture** principles.

### 🛠 Tech Stack
- **Framework:** .NET 9.0 (ASP.NET Core)
- **Language:** C#
- **ORM:** Entity Framework Core (EF Core)
- **Database:** MSSQL (SQL Server)
- **Key Libraries:** `AutoMapper` (DTO mapping), `QuestPDF` (PDF generation), `Swashbuckle` (Swagger).

### 📂 Folder Structure
| Folder | Purpose |
|--------|---------|
| `Controllers` | Entry point for API requests. Handles validation and calls Service layer. |
| `Services` | Business logic layer. Calculates EMI, processes Investments. |
| `Repositories` | Data Access Layer (DAL). Interact directly with the Database. |
| `DTOs` | Data Transfer Objects. Defines what data is sent over the network (hides internal DB structure). |
| `Models` | Database Entities (Tables). |
| `Data` | `DbContext` configuration (Connects to SQL). |
| `Program.cs` | Application Entry Point, Dependency Injection (DI) setup, Middleware configuration. |

### 🔑 Important Concepts
1.  **Dependency Injection (DI):**
    - Instead of creating objects manually (`new UserService()`), we ask the system to provide them.
    - Configured in `Program.cs` using `builder.Services.AddScoped<IUserService, UserService>();`.
    - **Lifetimes:** `Scoped` (Created per request), `Singleton` (Created once), `Transient` (Created every time).

2.  **Entity Framework Core (EF Core):**
    - **Code-First Approach:** We define C# classes (`User`, `Loan`) and EF Core generates the SQL Tables.
    - **Migrations:** Tracks changes to the database schema over time.

3.  **Middleware:**
    - Custom logic that runs before/after a request hits the controller.
    - Example: `ExceptionHandlingMiddleware` catches global errors and returns a clean JSON response.

### 📝 Common Annotations
- `[ApiController]`: Marks a class as a Web API Controller.
- `[Route("api/[controller]")]`: Defines the URL pattern.
- `[HttpGet]`, `[HttpPost]`: Defines the HTTP Method.
- `[Authorize]`: Protects the endpoint (Requires JWT Token).

---

## 🍃 3. Backend - Spring Boot (`WalletWise.Spring`)

This backend is a migration of the .NET logic to **Java Spring Boot**, commonly used in enterprise environments.

### 🛠 Tech Stack
- **Framework:** Spring Boot 3.2.1
- **Language:** Java 17
- **ORM:** Spring Data JPA (Hibernate)
- **Database:** MySQL / SQL Server
- **Security:** Spring Security + JWT
- **Build Tool:** Maven (`pom.xml` handles dependencies)

### 📂 Folder Structure
| Folder | Purpose |
|--------|---------|
| `controller` | REST Controllers (Endpoints). |
| `service` | Business Logic Layer (`@Service`). |
| `repository` | Data Access Layer (`@Repository`) extending `JpaRepository`. |
| `model` / `entity` | JPA Entities (Database Tables). |
| `dto` | Data Transfer Objects. |
| `config` | Security configuration (JWT filter, CORS). |
| `WalletWiseApplication.java` | Main entry point (`@SpringBootApplication`). |

### 🔑 Important Concepts
1.  **Inversion of Control (IoC) & DI:**
    - Spring manages the lifecycle of objects (Beans).
    - We use `@Autowired` to inject dependencies (e.g., injecting `UserRepository` into `UserService`).

2.  **Spring Data JPA:**
    - Magic interface! You just extend `JpaRepository<User, Integer>` and you get methods like `save()`, `findById()`, `findAll()` for free without writing SQL.

3.  **Spring Security:**
    - Handles Authentication and Authorization.
    - Configures a filter chain to check for JWT tokens before allowing access to protected endpoints.

### 📝 Common Annotations (Interview Ready Definitions)
- `@SpringBootApplication`: Marks the main class. Combines `@Configuration`, `@EnableAutoConfiguration`, `@ComponentScan`.
- `@RestController`: Combines `@Controller` and `@ResponseBody`. Indicates that this class handles REST requests and returns JSON.
- `@Service`: Marks a class as a Service (Business Logic) component.
- `@Repository`: Marks a class as a Data Access component (catches DB exceptions).
- `@Autowired`: Tells Spring to inject an instance of the required bean here.
- `@Entity`: Marks a class as a Database Table.
- `@Table(name = "users")`: customization for the table name.
- `@Id` & `@GeneratedValue`: Marks the Primary Key.

---

## 🗄 4. Database (`Database`)

The database stores all persistent data. The schema is relational (SQL).

### 🔑 Key Tables & Relationships (ERD Concepts)
- **Users**: Central table. (`UserId` is the Primary Key).
- **Loans**: Linked to `Users` (One-to-Many). A user can have multiple loans.
- **Investments**: Linked to `Users`. Stores SIP, Lumpsum, etc.
- **Transactions (Income/Expenses)**: Linked to `Users`.
- **OTPs**: Stores One-Time Passwords for verification.

### 🔑 SQL Concepts
- **Primary Key (PK):** Unique identifier for a row (e.g., `UserId`).
- **Foreign Key (FK):** Links a record to another table (e.g., `Loans.UserId` links to `Users.UserId`).
- **Index:** Improves search speed (e.g., Index on `Email` helps login faster).
- **Constraints:** Rules like `NOT NULL` or `UNIQUE` (Email must be unique).

---

## 🆚 Comparison: .NET vs Spring Boot Implementation

| Feature | .NET (C#) | Spring Boot (Java) |
|---------|-----------|--------------------|
| **Entry Point** | `Program.cs` | `Application.java` |
| **Dependency Injection** | Built-in Container (`builder.Services`) | Spring IoC Container (`@Autowired`) |
| **Database Access** | Entity Framework Core | Spring Data JPA (Hibernate) |
| **Annotations** | `[HttpGet]`, `[Key]` | `@GetMapping`, `@Id` |
| **Package Manager** | NuGet (`.csproj`) | Maven (`pom.xml`) |

---

## 🎓 Glossary for Evaluation

- **API (Application Programming Interface):** A set of rules allowing the frontend to talk to the backend.
- **REST (Representational State Transfer):** An architectural style for APIs using standard HTTP methods (GET, POST, PUT, DELETE).
- **JWT (JSON Web Token):** A secure way to transmit information (like user identity) as a JSON object. Used here for keeping the user logged in.
- **ORM (Object-Relational Mapping):** A technique to convert data between incompatible type systems (Java/C# Objects <-> SQL Tables).
- **SPA (Single Page Application):** A web app that loads a single HTML page and dynamically updates content as the user interacts with the app (React).
