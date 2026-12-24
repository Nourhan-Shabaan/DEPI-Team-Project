<a id="top"></a>

<div align="center">

# WarrantyOS

### Your Product. Your Proof.

A digital product passport and warranty management platform built with ASP.NET Core MVC.

![.NET](https://img.shields.io/badge/.NET-10-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![Bootstrap](https://img.shields.io/badge/Bootstrap-7952B3?style=for-the-badge&logo=bootstrap&logoColor=white)
![Figma](https://img.shields.io/badge/Figma-F24E1E?style=for-the-badge&logo=figma&logoColor=white)

<br>

[**About**](#about) &nbsp;•&nbsp;
[**Project Resources**](#project-resources) &nbsp;•&nbsp;
[**Demo & Screenshots**](#demo--screenshots) &nbsp;•&nbsp;
[**Key Features**](#key-features) &nbsp;•&nbsp;
[**Architecture**](#architecture)

[**Tech Stack**](#tech-stack) &nbsp;•&nbsp;
[**Getting Started**](#getting-started) &nbsp;•&nbsp;
[**Roadmap**](#roadmap) &nbsp;•&nbsp;
[**Team**](#team)

</div>

---

## About

**WarrantyOS** lets people keep every product they own, its warranties, and its documents in one place. Each product gets a **Digital Product Passport** with a unique QR code, so ownership and warranty status can be verified in seconds.

> This project was built as a graduation project for **DEPI (Digital Egypt Pioneers Initiative)** at **ITC**.

---

## Project Resources

<div align="center">

| Resource | Link |
|:---|:---:|
| Project Booklet | [Open](https://drive.google.com/file/d/1F5n-qK2exfUHNgLOwXSEmwpzntaI-qyY/view) |
| Infographic | [Open](https://drive.google.com/file/d/1KmYSZBCNZr4RwKNWRkkjNNWjzexXDq6h/view) |
| Presentation | [Open](https://docs.google.com/presentation/d/1Dxv_mkic-_gbMIe4uGyMnAe9CeidOMJ1/edit) |
| Demo Video | [Watch](VIDEO_LINK_HERE) |

</div>

---

## Demo & Screenshots

### Login

Secure sign-in built on ASP.NET Core Identity. After 5 failed attempts the account is locked for 15 minutes. New users can create an account from the same page.

<p align="center">
  <img src="docs/screenshots/login.png" alt="Login" width="100%">
</p>

---

### Admin Panel

The admin's home page. It gives a quick overview of the platform and links to user management, roles, and the other admin tools.

<p align="center">
  <img src="docs/screenshots/admin-panel.png" alt="Admin Panel" width="100%">
</p>

---

### User Management

Admins can browse all users, search them, activate or deactivate accounts, and change their roles. Deactivating a user or changing a role invalidates their current session right away.

<p align="center">
  <img src="docs/screenshots/users.png" alt="User Management" width="100%">
</p>

---

### Roles & Permissions

Three roles control access across the platform: **Admin**, **Customer**, and **Technician**. They are seeded automatically when the app starts.

<p align="center">
  <img src="docs/screenshots/roles.png" alt="Roles & Permissions" width="100%">
</p>

---

### Products

Each customer manages their own products here. Every product gets a Digital Product Passport with a unique public token.

<p align="center">
  <img src="docs/screenshots/products.png" alt="Products" width="100%">
</p>

---

### Brands & Models

The catalog of brands and product models that products are linked to. It keeps product data consistent across the platform.

<p align="center">
  <img src="docs/screenshots/models.png" alt="Models" width="100%">
</p>

---

### Warranties

Warranties are attached to products, and their status (**Not Started / Active / Expired**) is calculated automatically from the dates. Overlapping warranties of the same type on one product are prevented.

<p align="center">
  <img src="docs/screenshots/warranties.png" alt="Warranties" width="100%">
</p>

---

### Document Vault

Upload invoices, manuals, and warranty cards (PDF, JPG, PNG, up to 5 MB). Files are validated by content type, stored outside the public web root under random names, and downloaded only by their owner.

<p align="center">
  <img src="docs/screenshots/documents.png" alt="Documents" width="100%">
</p>

---

### QR Code & Public Passport

Every product has a QR code that links to its public passport page. The page is open to anyone who scans it, and the serial number is masked to protect the owner.

<p align="center">
  <img src="docs/screenshots/qr-code.png" alt="QR Code" width="100%">
</p>

---

### Repairs

Repair requests for a product are tracked here from submission to completion.
<!-- adjust: describe exactly what your Repairs page does -->

<p align="center">
  <img src="docs/screenshots/repairs.png" alt="Repairs" width="100%">
</p>

---

### Claims

Warranty claims are submitted and followed up here, linked to the product and its warranty.
<!-- adjust: describe exactly what your Claims page does -->

<p align="center">
  <img src="docs/screenshots/claims.png" alt="Claims" width="100%">
</p>

<p align="right"><a href="#top">Back to top</a></p>

---

## Key Features

| Feature | Description |
|:---|:---|
| **Authentication & Roles** | ASP.NET Core Identity with Admin, Customer, and Technician roles, plus account lockout. |
| **User Management** | activate, deactivate, and change roles for any user. |
| **Digital Product Passport** | a unique public token and QR code for every product. |
| **Warranty Management** | automatic status calculation and overlap prevention. |
| **Document Vault** | secure, owner-only file storage with content validation. |
| **Repairs & Claims** | submit and follow up repair requests and warranty claims. |
| **Soft Delete & Audit Trail** | every record keeps CreatedBy/On, ModifiedBy/On, and IsDeleted. |

---

## Architecture

The solution follows a clean **3-layer architecture**:

```
DEPI-Team-Project/
├── DataAccess/        # EF Core, entities, repositories, Unit of Work, migrations
├── BusinessLogic/     # Services, DTOs, validation, ServiceResult pattern
└── WarrantyOS/        # ASP.NET Core MVC: controllers, views, view models
```

**Patterns used:** Repository · Unit of Work · Factory · DTO → ViewModel mapping · ServiceResult

---

## Tech Stack

| Layer | Technology |
|:---|:---|
| **Backend** | ASP.NET Core MVC (.NET 10), C# |
| **Database** | SQL Server, Entity Framework Core |
| **Auth** | ASP.NET Core Identity |
| **Frontend** | Razor, Bootstrap 5, JavaScript |
| **QR Codes** | QRCoder |
| **Design** | Figma |

---

## Getting Started

### Prerequisites

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- SQL Server (LocalDB or full)

### Installation

**1. Clone the repository**

```bash
git clone https://github.com/Nourhan-Shabaan/DEPI-Team-Project.git
cd DEPI-Team-Project
```

**2. Configure the connection string** in `WarrantyOS/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=WarrantyOS;Trusted_Connection=True;"
  }
}
```

**3. Set the first admin account** with environment variables:

```bash
InitialAdmin__Email=admin@example.com
InitialAdmin__Password=YourStrongPassword!
```

**4. Create the database and run:**

```bash
dotnet ef database update --project DataAccess --startup-project WarrantyOS
dotnet run --project WarrantyOS
```

Then open `https://localhost:7066`.

---

## Roadmap

- [x] Authentication, roles, and admin panel
- [x] Products, Digital Passport, and QR codes
- [x] Brands, Models, and Warranties
- [x] Document vault
- [x] Repairs and Claims
- [x] Service centers and spare parts
- [x] Ownership transfer
- [ ] Notifications

---

## Team

<div align="center">

| Member | Role |
|:---:|:---:|
| **Nourhan Shabaan** | UI/UX Design · User Management |
| **Mariam Shenode** | UI/UX Design · Product Management |
| **Ahmed Atef** | Claims & Warranties Management |
| **Nasser Elnakib** | Repairs & Service Center Management |

</div>

<!-- Supervisor: add name here -->

---

<div align="center">

**WarrantyOS** · Your Product. Your Proof.

Built with love at ITC · Digital Egypt Pioneers Initiative

<a href="#top">Back to top</a>

</div>
