# 🎬 Cinema Management System

A modern Cinema Management System built with **ASP.NET Core MVC** following **Clean Architecture principles**, **Repository Pattern**, and **Entity Framework Core**.

The system enables administrators to manage movies, cinemas, actors, categories, and showtimes, while customers can browse movies, reserve seats, and manage their bookings through an intuitive interface.

---

## ✨ Features

### Admin Panel

- Movie Management (CRUD)
- Actor Management (CRUD)
- Cinema Management (CRUD)
- Category Management (CRUD)
- Movie Session Management
- Seat Management
- Booking Management

### Customer

- Browse Movies
- Movie Details
- Search Movies
- Seat Reservation
- Booking Confirmation
- User Registration & Login

---

## 🛠️ Technologies

| Technology | Usage |
|------------|-------|
| ASP.NET Core MVC | Web Framework |
| Entity Framework Core | ORM |
| SQL Server | Database |
| ASP.NET Core Identity | Authentication & Authorization |
| LINQ | Data Querying |
| Repository Pattern | Data Access |
| Dependency Injection | Service Management |
| Bootstrap | UI |
| HTML5 / CSS3 / JavaScript | Front-End |

---

## 🏗️ Architecture

The project follows a layered architecture to ensure maintainability and separation of concerns.

```
Presentation Layer
       │
Controllers
       │
Repository Pattern
       │
Entity Framework Core
       │
SQL Server
```

### Design Principles

- Separation of Concerns
- Repository Pattern
- Dependency Injection
- Entity Framework Code First
- ASP.NET Identity
- SOLID Principles

---

## 📂 Project Structure

```
Cinema
│
├── Controllers
├── Models
├── ViewModels
├── Repository
├── Data
├── Areas
├── Views
├── wwwroot
└── Program.cs
```

---

## 🔐 Authentication

- User Registration
- User Login
- Role-Based Authorization
- ASP.NET Core Identity

---

## 🗄️ Database

The application uses **Entity Framework Core Code First** with SQL Server.

Main entities include:

- Movies
- Actors
- Categories
- Cinemas
- MovieSessions
- Seats
- Bookings
- Users

---

## 📸 Screenshots

### Home Page

> Add Screenshot

### Movies

> Add Screenshot

### Booking

> Add Screenshot

### Admin Dashboard

> Add Screenshot

---

## 🚀 Getting Started

### Clone Repository

```bash
git clone https://github.com/Remon691/Cinema.git
```

### Restore Packages

```bash
dotnet restore
```

### Apply Migrations

```bash
Update-Database
```

### Run

```bash
dotnet run
```

---

## 📈 Future Improvements

- Online Payment Integration
- Email Confirmation
- QR Code Tickets
- Movie Rating System
- Reviews
- Dashboard Analytics
- Online Ticket Download
- Stripe Payment Integration

---

## 👨‍💻 About Me

**Remon Samy**

Backend Developer (.NET)

GitHub:
https://github.com/Remon691

LinkedIn:
(Add Your LinkedIn)

---

⭐ If you found this project useful, don't forget to give it a star.
