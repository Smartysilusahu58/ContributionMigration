# VB.NET to .NET 9 Migration – Contribution Service

## Overview
This project demonstrates the migration of a legacy **VB.NET contribution processing service**
into a modern **.NET 9 (C#)** application.  

---

## Original Functionality
The legacy VB.NET service performs the following operations:
- Validates contribution input data
- Prevents duplicate transactions
- Inserts contribution records into SQL Server
- Returns business-specific status codes

---

## Key Improvements in Migration
- Migrated **VB.NET → C# (.NET 9)**
- Implemented **async/await** for non-blocking database operations
- Used **Microsoft.Data.SqlClient** (recommended for modern .NET)
- Maintained **parameterized SQL** to prevent SQL injection
- Applied a clean and modular folder structure
- Added clear separation of models, services, and configuration

---

## Technology Stack
- **.NET Version:** .NET 9 (SDK 9.0.305)
- **Language:** C#
- **Database:** SQL Server
- **IDE:** Visual Studio Code
- **Data Access:** ADO.NET (`Microsoft.Data.SqlClient`)

---

## Assumptions
- No complete VB.NET project was provided; only the service logic was shared.
- The migration preserves the original logic exactly as provided in **Task-2**.
- A **Console Application** was selected to clearly demonstrate migration logic without making
  assumptions about UI or API requirements.
- SQL Server is available locally for execution.

---

## Database Setup
1. Create a database named `QUEST`
2. Execute the SQL script:


scripts/Contributions.sql
3. Update the connection string in `DbConstants.cs` if required.

---

## How to Run the Application
```bash
dotnet restore
dotnet build
dotnet run
