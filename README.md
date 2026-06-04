
# BookingEvent – CLDV6211 POE Part 3

## Overview

BookingEvent is an ASP.NET Core MVC web application developed as part of the CLDV6211 Practical Outcome Evaluation (POE). The application provides a complete venue booking and event management solution, allowing users to create, manage, search, and book events while demonstrating modern cloud-development concepts.

This project was enhanced in Part 3 to include advanced filtering, event classification, Azure migration planning, cloud configuration preparation, and professional documentation.

---

## Features

### Event Management

* Create new events
* Edit existing events
* Delete events
* View event details
* Upload event images
* Event type classification

### Venue Management

* Create venues
* Edit venue information
* Delete venues
* Upload venue images
* View venue details

### Booking Management

* Create bookings
* Prevent duplicate venue bookings
* View booking details
* Edit bookings
* Delete bookings

### Advanced Filtering

* Search events by name
* Filter by Event Type
* Filter by Start Date
* Filter by End Date
* Display filtered event results

### Event Type Classification

Predefined event categories include:

* Conference
* Wedding
* Seminar
* Workshop
* Music Festival
* Birthday Party
* Corporate Event

### Cloud Integration Preparation

* Azure SQL Database configuration
* Azure Blob Storage configuration
* Azure App Service deployment preparation
* Azure migration documentation

---

## Technologies Used

* ASP.NET Core MVC
* C#
* Entity Framework Core
* SQL Server LocalDB
* Azure Blob Storage SDK
* Bootstrap 5
* Visual Studio 2026
* GitHub

---

## Database

The application uses Entity Framework Core with SQL Server LocalDB.

### Main Entities

* Event
* Venue
* Booking
* EventType

### Relationships

* One Event can have many Bookings.
* One Venue can have many Bookings.
* Each Event belongs to one Event Type.

---

## Installation

### Clone Repository

```bash
git clone https://github.com/YOUR_USERNAME/PROG7311-Part3.git
```

### Open Project

Open the solution in Visual Studio 2026.

### Restore Packages

```bash
dotnet restore
```

### Apply Database Migrations

```bash
Update-Database
```

### Run Application

```bash
dotnet run
```

---

## Part 3 Enhancements

The following enhancements were implemented:

### Advanced Filtering

* Event name search
* Event type filtering
* Date range filtering

### Event Type Classification

* EventType table
* Foreign key relationships
* Event type dropdown selection

### Azure Migration Planning

* Azure SQL Database configuration
* Azure Blob Storage configuration
* Azure App Service deployment planning

### Documentation

* Reflective Technical Report
* Azure deployment documentation
* Cloud migration discussion
* Cosmos DB discussion
* Logic Apps security discussion
* Event Grid workflow discussion

---

## Author

**Frida Banda**
Student Number: ST10233318

Module: CLDV6211 – Cloud Development

The Independent Institute of Education (IIE)

---

## License

This project was developed for academic purposes only.
