# 🚗 Driving & Vehicle Licensing Department (DVLD)

![C#](https://img.shields.io/badge/C%23-Programming_Language-239120?style=for-the-badge&logo=c-sharp&logoColor=white)

![.NET Framework](https://img.shields.io/badge/.NET_Framework-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)

![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)

![Windows Forms](https://img.shields.io/badge/Windows_Forms-0078D4?style=for-the-badge&logo=windows&logoColor=white)

---

## 📌 Table of Contents

- [Overview](#-overview)
- [Application Screenshots](#-application-screenshots)
- [Features](#-features)
- [Project Architecture](#-project-architecture)
- [Database Design](#-database-design)
- [Technologies Used](#-technologies-used)
- [Key Concepts](#-key-concepts)
- [Project Status](#-project-status)

---

## 📖 Overview

DVLD is a comprehensive desktop application developed using **C#, Windows Forms, and Microsoft SQL Server** to manage driving and vehicle licensing services.

The system provides an organized solution for managing people, users, drivers, driving license applications, tests, and license issuance.

The project follows a **Three-Tier Architecture** to ensure separation of concerns, maintainability, and a well-structured codebase.

---

## 📸 Application Screenshots

### Dashboard

<img src="Screenshots/Dashboard.png" width="75%" />

### People & User Management

<img src="Screenshots/ManagePeople.png" width="48%" />


### Driving License Management

<img src="Screenshots/ManageDrivers.png" width="48%" />

### License Services

<img src="Screenshots/ManageLocalDrivingLicenses.png" width="48%" />

---

## ✨ Features

### 👥 People & User Management

- Manage people records.
- Manage system users.
- Driver management.

### 🪪 Driving License Services

- Local driving license applications.
- International driving license applications.
- License issuance and management.
- License history management.

### 🧪 Test Management

- Manage driving license tests.
- Organize test-related application workflows.

### 🚔 License Detention

- Manage detained licenses.
- Process license release operations.

---

## 🏗️ Project Architecture

The solution follows a **Three-Tier Architecture** with a Shared DTO layer.

```mermaid
flowchart TD
    PL["Presentation Layer<br/>Windows Forms UI"]
    BL["Business Logic Layer<br/>Business Rules"]
    DAL["Data Access Layer<br/>ADO.NET / Database Operations"]
    DB[("Microsoft SQL Server")]
    DTO["Shared DTOs<br/>Data Transfer Objects"]

    PL --> BL
    BL --> DAL
    DAL --> DB

    PL -. uses .-> DTO
    BL -. uses .-> DTO
    DAL -. uses .-> DTO

```

### Solution Layers

| Layer                | Responsibility                                                     |
| -------------------- | ------------------------------------------------------------------ |
| Presentation Layer   | Handles the graphical user interface and user interactions.        |
| Business Logic Layer | Contains business rules and application logic.                     |
| Data Access Layer    | Handles database operations and communication with SQL Server.     |
| Shared DTO Layer     | Provides Data Transfer Objects for exchanging data between layers. |

---

## 🗄️ Database Design

The application uses **Microsoft SQL Server** as its database management system.

The `Database` folder contains the database design documentation and scripts.

| Resource          | Description                                                           |
| ----------------- | --------------------------------------------------------------------- |
| DDL Scripts       | SQL scripts for creating database tables and structures.              |
| ERD               | Entity Relationship Diagram illustrating database relationships.      |
| Relational Schema | Representation of the database tables, attributes, and relationships. |


## 🗄️ER Diagram

<img src="Database/Schema/ERD%20DVLD.png" width="75%" />

## 🗄️ Relational Schema

<img src="Database/Schema/Relational%20Schema%20DVLD.png" width="75%" />


---

## 🛠️ Technologies Used

![C#](https://img.shields.io/badge/C%23-239120?style=flat-square&logo=csharp&logoColor=white)
![Windows Forms](https://img.shields.io/badge/Windows_Forms-512BD4?style=flat-square&logo=windows&logoColor=white)
![.NET Framework](https://img.shields.io/badge/.NET_Framework-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=flat-square&logo=microsoftsqlserver&logoColor=white)
![ADO.NET](https://img.shields.io/badge/ADO.NET-Database_Access-blue?style=flat-square)
![Git](https://img.shields.io/badge/Git-Version_Control-F05032?style=flat-square&logo=git&logoColor=white)


---

## 💡 Key Concepts

Throughout the development of this project, I applied and strengthened my knowledge of:

- Object-Oriented Programming (OOP).
- Three-Tier Architecture.
- Relational Database Design.
- SQL Server and ADO.NET.
- Data Transfer Objects (DTOs).
- Separation of Concerns.
- Code Reusability and Maintainability.
- Development and management of large-scale software projects.

---

## 🚧 Project Status

The project is under continuous development, with ongoing improvements to its features, architecture, and user interface.

