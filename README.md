# CCS6344 – Assignment 1 | T2610

| No. | Student Name | Student ID |
|-----|-------------|------------|
| 1 | Muhammad Zarif Irfan Bin Suhaimi | 241UC2414W |
| 2 | Mohamed Ashraf Bin Mohamed Faisel | 241UC2414U |
| 3 | Hesham Sherif Mohamed Kaseem | 1221305571 |

## 📘 Subject Registration System
**Technology Stack:** ASP.NET Core (Razor Pages) + Microsoft SQL Server

This repository contains a secure web-based Subject Registration System developed using ASP.NET Core Razor Pages and Microsoft SQL Server. The system implements multiple database-level security features including auditing, row-level security (RLS), data masking, password hashing, password policy enforcement, and session control.

## 🧩 System Requirements
Before restoring the project, ensure the following are installed:
- Microsoft Visual Studio 2022
- ASP.NET and Web Development workload
- Microsoft SQL Server (2019 / 2022)
- SQL Server Management Studio (SSMS)
- .NET SDK 6.0 or later

## 🗄️ Step 1: Restore the Database (SSMS)
1. Open SQL Server Management Studio (SSMS)
2. Connect using Windows Authentication or a sysadmin account
3. Open the scripts inside the `Database Queries` folder
4. Run the scripts in the following exact sequence:
   - 01_CreateDatabase.sql
   - 02_TableCreation.sql
   - 03_InsertSample.sql
   - 04_CreateLoginsAndUsers.sql
   - 05_AssignRolesAndPermissions.sql
   - 06_CreateRLSFunction.sql
   - 07_CreateRLSPolicy.sql
   - 08_CreateAudit.sql
   - 09_CreateServerAuditSpec.sql
   - 10_CreateDatabaseAuditSpec.sql

## 🔐 Step 2: Verify Database Security (Optional but Recommended)
The database includes the following security implementations:
- SQL logins: `SR_AppUser`, `SR_DBAdmin`, `SR_Auditor`
- Row-Level Security (RLS)
- Server and Database Audit Specifications
- Data masking on sensitive fields
- Password policy enforcement

These can be verified in SSMS under:
- Security → Logins
- Security → Database Audit Specifications
- Security → Security Policies

## 🖥️ Step 3: Restore and Run the Web Application (Visual Studio)
1. Open Visual Studio 2022
2. Select Open a project or solution
3. Open `SubjectRegistrationSystem.slnx`
4. Allow Visual Studio to restore NuGet packages automatically

## 🔗 Step 4: Configure Database Connection
Open `appsettings.json` and ensure the connection string matches your SQL Server instance:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=SubjectRegistrationDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

## ▶️ Step 5: Run the Application
1. Press `Ctrl + F5` or click Run
2. The application will launch in your browser
3. Login using the sample credentials inserted into the database

## 👥 Step 6: Sample User Roles
| Role | Username | Password |
|------|----------|----------|
| Admin | admin | admin123 |
| Student | zarifirfan | zarif123 |
| Student | ashraf | ashraf123 |
