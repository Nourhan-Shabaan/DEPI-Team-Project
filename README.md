<div align="center">

# 🛡️ WarrantyOS

### Your Product. Your Proof.

A unified web platform that gives every product a **digital passport**: warranties, invoices, QR identity, repairs and claims in one secure place.

![.NET](https://img.shields.io/badge/.NET_10-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core_MVC-5C2D91?style=for-the-badge&logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/EF_Core-512BD4?style=for-the-badge&logo=nuget&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![Bootstrap](https://img.shields.io/badge/Bootstrap_5-7952B3?style=for-the-badge&logo=bootstrap&logoColor=white)
![JavaScript](https://img.shields.io/badge/JavaScript-F7DF1E?style=for-the-badge&logo=javascript&logoColor=black)

</div>

---

## 📑 Table of Contents

- [About the Project](#-about-the-project)
- [Project Resources](#-project-resources)
- [Demo & Screenshots](#-demo--screenshots)
- [Key Features](#-key-features)
- [Architecture & Project Structure](#-architecture--project-structure)
- [Tech Stack](#-tech-stack)
- [Getting Started](#-getting-started)
- [Roadmap](#-roadmap)
- [Team & Acknowledgments](#-team--acknowledgments)

---

## 📖 About the Project

Paper invoices and warranty cards get lost, nobody knows whether a warranty is still valid, and there is no single place that proves who owns a product and what happened to it.

**WarrantyOS** solves this with one platform where each product gets a **Digital Product Passport** with a public QR code, warranties whose status is calculated automatically, private document storage, and repair requests and warranty claims tracked per product. Access is role-based for customers, technicians and admins.

---

## 🔗 Project Resources

| Resource | Link |
|---|---|
| 🎬 **Demo Video** | [Watch the demo](VIDEO_LINK_HERE) |
| 📘 **Graduation Booklet (PDF)** | [Open the booklet](https://drive.google.com/file/d/1F5n-qK2exfUHNgLOwXSEmwpzntaI-qyY/view) |
| 🖼️ **Infographic** | [View the infographic](https://drive.google.com/file/d/1KmYSZBCNZr4RwKNWRkkjNNWjzexXDq6h/view) |
| 📊 **Presentation** | [Open the slides](https://docs.google.com/presentation/d/1Dxv_mkic-_gbMIe4uGyMnAe9CeidOMJ1/edit) |

---

## 🎬 Demo & Screenshots

| | | |
|:---:|:---:|:---:|
| ![Login](docs/screenshots/login.png) <br> **Authentication** | ![Admin Panel](docs/screenshots/admin-panel.png) <br> **Admin Panel** | ![Users](docs/screenshots/users.png) <br> **User Management** |
| ![Roles](docs/screenshots/roles.png) <br> **Roles & Permissions** | ![Products](docs/screenshots/products.png) <br> **Products** | ![Models](docs/screenshots/models.png) <br> **Brands & Models** |
| ![Warranties](docs/screenshots/warranties.png) <br> **Warranty Management** | ![Documents](docs/screenshots/documents.png) <br> **Documents Vault** | ![QR Code](docs/screenshots/qr-code.png) <br> **QR Identifier** |
| ![Passport](docs/screenshots/passport.png) <br> **Public Passport Page** | ![Repairs](docs/screenshots/repairs.png) <br> **Repair Requests** | ![Claims](docs/screenshots/claims.png) <br> **Warranty Claims** |

---

## ✨ Key Features

### 🔐 Identity & Access
- Registration and login with **ASP.NET Core Identity** (hashed passwords, unique emails)
- Three roles: **Admin**, **Customer**, **Technician**, with role-based authorization
- Account lockout after repeated failed logins, and activate/deactivate accounts
- Admin dashboard with user statistics, user management and role management
- Profile management with validated photo upload (magic-number check, 2 MB limit)

### 📦 Products & Digital Passport
- Register products linked to a brand, model and owner
- Every product gets a **Digital Passport** with a random public token
- **QR code** generation (QRCoder) that opens a public, limited-exposure page with the serial number partially masked
- Owner-only access: other users cannot view or modify your products

### 🛡️ Warranties & Catalog
- Manufacturer and Extended warranties per product
- Status is **calculated on the fly** (`NotStarted`, `Active`, `Expired`) with remaining days
- Overlap prevention for warranties of the same type on the same product
- Brands and Models catalog with delete protection when dependencies exist

### 📄 Document Vault
- Upload invoices and warranty certificates (PDF / JPG / PNG, up to 5 MB)
- Files are validated by **file signature**, stored with random names outside `wwwroot`
- Downloads go through an authorization check (owner only)

### 🔧 Repairs & Claims
- **Repair requests:** submit and track repair requests linked to a product <!-- adjust: statuses, technician assignment, repair logs -->
- **Warranty claims:** file a claim against a product's warranty and follow its status <!-- adjust: approval flow, who reviews -->
- Requests and claims are tied to the product's warranty status, so coverage is visible at a glance
- Technician workspace for handling assigned repair requests

### 🧱 Engineering Highlights
- **Soft delete** across all entities through a shared `BaseEntity`
- `ServiceResult` pattern for business-rule outcomes instead of exceptions
- Anti-forgery tokens on all state-changing requests

---

## 🏗️ Architecture & Project Structure

The solution follows a **3-layer (N-Tier) architecture** with the **Repository**, **Unit of Work** and **Factory** patterns. Controllers never touch the database, and views never touch entities (DTO → ViewModel mapping).

```text
WarrantyOS/
├── DataAccess/                  # Data layer
│   ├── Models/                  # Entities (inherit BaseEntity: soft delete + audit fields)
│   ├── Enums/
│   ├── Configurations/          # EF Core Fluent API configurations
│   ├── Contexts/                # ApplicationDbContext
│   ├── Repositories/            # Generic + specific repositories
│   ├── UnitOfWork/
│   └── Migrations/
│
├── BusinessLogic/               # Business layer
│   ├── Services/                # Product, Warranty, Brand, Document, Repair, Claim, ...
│   ├── DTOs/
│   ├── Factories/               # Entity <-> DTO mapping
│   ├── Helpers/                 # e.g. WarrantyStatusCalculator
│   └── Storage/                 # File storage abstraction
│
└── WarrantyOS/                  # Presentation layer (ASP.NET Core MVC)
    ├── Controllers/
    ├── ViewModels/
    ├── Views/
    ├── wwwroot/                 # css, js, public uploads
    └── Program.cs
```

```text
Request ──► Controller ──► Service (business rules) ──► Repository / UnitOfWork ──► SQL Server
```

---

## 🧰 Tech Stack

| Layer | Technologies |
|---|---|
| **Backend** | C#, ASP.NET Core MVC (.NET 10), ASP.NET Core Identity |
| **Data** | Entity Framework Core, SQL Server |
| **Frontend** | Razor Views, Bootstrap 5, JavaScript |
| **Libraries** | QRCoder |
| **Design** | Figma |

---

## 🚀 Getting Started

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (LocalDB, Express or full)
- EF Core CLI: `dotnet tool install --global dotnet-ef`

### 1. Clone

```bash
git clone https://github.com/<your-username>/<your-repo>.git
cd <your-repo>
```

### 2. Configure

Set your connection string in `WarrantyOS/appsettings.json` (adjust the key name if yours differs):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=WarrantyOS;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

The first admin account is created on startup from environment variables:

```bash
# Linux / macOS
export InitialAdmin__Email="admin@example.com"
export InitialAdmin__Password="ChangeMe@123"

# Windows PowerShell
$env:InitialAdmin__Email    = "admin@example.com"
$env:InitialAdmin__Password = "ChangeMe@123"
```

> Password policy: at least 8 characters, with an uppercase letter, a lowercase letter, a digit and a symbol.

### 3. Apply migrations

```bash
dotnet ef database update --project DataAccess --startup-project WarrantyOS
```

### 4. Run

```bash
dotnet run --project WarrantyOS
```

Open `https://localhost:7066` (check the console output for the exact port) and sign in with the admin account above.

---

## 🗺️ Roadmap

- [x] Authentication, roles and admin panel
- [x] Products, Digital Passport and QR code
- [x] Brands, Models and Warranty management
- [x] Document vault
- [x] Repair requests and warranty claims
- [ ] Service centers and spare parts
- [ ] Ownership transfer
- [ ] Notifications (warranty expiry, request and claim updates)

---

## 👥 Team & Acknowledgments

| Name | Role / Module |
|---|---|
| **Nourhan Shabaan** | <!-- e.g. User Management --> |
| **Mariam Shenode** | <!-- e.g. Products & Digital Passport --> |
| **Ahmed Atef** | <!-- e.g. Services (Brands, Models, Warranties) --> |
| **Nasser Elnakib** | <!-- e.g. Repairs & Claims --> |

**Supervisor:** <!-- Supervisor name -->

Built as a graduation project under the **Digital Egypt Pioneers Initiative (DEPI)** at **ITC**. Many thanks to our instructors and mentors for their guidance.

---

<div align="center">

⭐ If you find this project useful, consider giving it a star.

</div>
