# Booking System (Test Task)

This repository contains a backend test task implementation for a hotel booking system.


## 📌 Functionality

The application provides a REST API for managing hotel bookings.
It is designed using layered architecture and follows Clean Architecture principles.

### 👤 Authentication & Authorization
- User registration and login using ASP.NET Core Identity
- JWT-based authentication
- Role-based authorization (Admin, User)

### 🏨 Hotels
- Create a hotel (Admin)
- Get a list of all hotels
- Get hotel details by ID

### 🛏 Rooms
- Create rooms for a specific hotel (Admin)
- Get all rooms for a hotel
- Each room contains:
    - price per night
    - capacity
    - hotel reference

### 📅 Bookings
- Create a booking for a room
- View bookings of the current authenticated user
- Booking includes:
    - check-in date
    - check-out date
    - room reference
    - user reference

### 🗄 Database
- MySQL database
- Entity Framework Core with code-first migrations
- Automatic database migration on application startup

### 🐳 Docker
- Application and database are containerized using Docker
- `docker-compose` is used to run the full environment
- MySQL health check ensures the API starts only after the database is ready


## Tech stack
- .NET 9
- ASP.NET Core Web API
- Entity Framework Core (MySQL / Pomelo)
- ASP.NET Core Identity
- JWT Authentication
- Docker & Docker Compose
- Clean Architecture approach

## Structure
- Booking.API – REST API
- Booking.Infrastructure – EF Core, Identity, repositories
- Booking.Application – use cases and business logic
- Booking.Domain – domain models

## Status
The project is partially implemented.  
Docker and database initialization require additional stabilization.

## Notes
This repository is published for demonstration and learning purposes.
