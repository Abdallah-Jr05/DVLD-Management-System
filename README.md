<div align="center">

# DVLD Management System

**A C# Windows Forms application for managing driver and vehicle licensing workflows.**

Built with **.NET Framework 4.7.2**, **ADO.NET**, and **Microsoft SQL Server**, using a three-tier architecture.

[Architecture](docs/images/dvld-architecture.png) · [Developer setup](#getting-started) · [Security](#database-configuration)

</div>

---

## Overview

The **Driving & Vehicle Licensing Department (DVLD) Management System** is a desktop application that models common operations in a driving-license department. It brings together people and user records, driver-related workflows, license applications, testing, and license services in one database-driven application.

The project was developed as a practical software-engineering exercise, with an emphasis on object-oriented programming, separation of responsibilities, reusable business logic, and relational database access.

## Functional Areas

The application is organized around the following business areas:

- **People Management** — maintain personal records and retrieve people when processing department services.
- **User Management** — manage application users and access to the system.
- **Driver Management** — manage driver records associated with licensing operations.
- **License Applications** — handle driving-license application workflows.
- **Tests** — manage the testing stages and their related records.
- **License Services** — support license lifecycle workflows, including issuance, renewal, replacement, and detention-related processing.

This is an independent software project that simulates department workflows; it is not an official government service.

## Architecture

The solution follows a **three-tier architecture**. Each layer has a focused responsibility, which helps keep user-interface code, business rules, and database operations separate.

<p align="center">
  <img src="docs/images/dvld-architecture.png" alt="DVLD three-tier architecture: Presentation Layer, Business Layer, Data Access Layer, and SQL Server" width="900" />
</p>

| Layer                  | Responsibility                                                         |
| ---------------------- | ---------------------------------------------------------------------- |
| **Presentation Layer** | Windows Forms screens, user interaction, and navigation.               |
| **Business Layer**     | Business rules, validation, and coordination of application workflows. |
| **Data Access Layer**  | Database commands and queries through ADO.NET.                         |
| **SQL Server**         | Relational data storage for the application.                           |

The intended request flow is:

`Presentation Layer → Business Layer → Data Access Layer → SQL Server`

## Technology Stack

| Technology               | Role                               |
| ------------------------ | ---------------------------------- |
| C#                       | Application programming language   |
| .NET Framework 4.7.2     | Application runtime and framework  |
| Windows Forms (WinForms) | Desktop user interface             |
| Microsoft SQL Server     | Relational database                |
| ADO.NET                  | Database connectivity and commands |
| Visual Studio 2022       | Development environment            |

## Getting Started

### Prerequisites

Before opening the solution, make sure you have:

- Windows 10 or Windows 11.
- Visual Studio 2022 with the **.NET desktop development** workload.
- The **.NET Framework 4.7.2 Developer Pack** (or the matching targeting pack required by the solution).
- Microsoft SQL Server and SQL Server Management Studio (SSMS).
- A local `DVLD` database with the schema and data required by the application.

### 1. Clone the repository

```bash
git clone https://github.com/Abdallah-Jr05/DVLD-Management-System.git
cd DVLD-Management-System
```

### 2. Prepare the database

Prepare a local SQL Server database named `DVLD` using the database schema and development data available for your copy of the project. It must contain the tables, relationships, and stored procedures expected by the application. Do not use real personal data or production database backups.

### 3. Configure the connection string

The application reads its connection string from the `DVLD_CONNECTION_STRING` environment variable. It does not require a SQL Server password to be hardcoded in the source code.

For a local SQL Server instance using **Windows Authentication**, open PowerShell and run:

```powershell
[Environment]::SetEnvironmentVariable(
    "DVLD_CONNECTION_STRING",
    "Server=.;Database=DVLD;Integrated Security=True;",
    "User"
)
```

If your SQL Server instance has a different name, replace `.` with that instance name. The Windows account running the application must have the required permissions on the `DVLD` database.

After setting the variable, close and reopen Visual Studio so the process can read the updated environment.

### 4. Open and run the application

1. Open the solution (`.sln`) in Visual Studio 2022.
2. Allow Visual Studio to restore any required NuGet packages, if prompted.
3. Select the presentation application as the startup project if it is not already selected.
4. Build the solution using **Build → Rebuild Solution**.
5. Run the application with **F5**.

## Database Configuration

For local development, Windows Authentication is recommended when the SQL Server instance and application run on the same Windows environment. Grant the Windows account only the database permissions required by the application.

**Security practices used by this project:**

- Do not place SQL Server passwords, API keys, or other secrets in source files.
- Do not use the SQL Server `sa` account from the application.
- Keep machine-specific settings in environment variables or local untracked configuration.
- Never commit `.env`, local secret files, or real database credentials.
- Use synthetic test data rather than personal or production records.

## Repository Guide

The source code is divided by responsibility into three main parts:

- **Presentation** — WinForms forms and user-interface components.
- **Business** — application operations, validation, and business rules.
- **Data Access** — SQL Server communication and data retrieval/update operations.

The architecture diagram above shows how these parts collaborate. Refer to the solution and project names in the repository for their exact physical locations.

## Project Scope

This repository is intended as a **learning and portfolio project** demonstrating desktop application development, object-oriented design, layered architecture, and SQL Server integration. It is not presented as a production-ready government platform, and it has not been certified for use by a licensing authority.

## Application Screenshots

![Login Screen](docs/images/screenshots/login-screen.png)

![Main Dashboard](docs/images/screenshots/main-dashboard.png)

![People Management](docs/images/screenshots/people-management.png)

![License Applications](docs/images/screenshots/license-applications.png)

## Author

**Abdallah Jarwan**  
GitHub: [@Abdallah-Jr05](https://github.com/Abdallah-Jr05)

---

<div align="center">

_Built as a practical application of C#, WinForms, SQL Server, and layered software design._

</div>
