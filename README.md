# DVLD – Driving & Vehicle License Department

A desktop application for managing the full lifecycle of driving licenses, built with **C# WinForms** and **SQL Server** using a **3-tier architecture**.

## Features

- **Authentication** – login screen with a "Remember me" option
- **People management** – add, edit, search and list people
- **Drivers** – manage drivers and view their license history
- **Local driving license** – create applications, schedule and take tests, and issue the license
- **Tests** – schedule and record tests for each application
- **International license** – issue and list international licenses
- **License services** – renew, and replace lost or damaged licenses
- **Detention** – detain and release licenses, and list detained licenses
- **Application types** – view and edit application types and fees

## Architecture

The solution follows a 3-tier architecture:

| Layer | Project | Responsibility |
|---|---|---|
| Presentation | `DVLD Project` | Windows Forms UI |
| Business | `BussinsLayer` | Business rules and validation |
| Data Access | `DataAccessLayer` | ADO.NET with parameterized queries |

## Tech Stack

C# · .NET Framework 4.7.2 · Windows Forms · SQL Server · ADO.NET

## Getting Started

### Prerequisites
- Visual Studio 2019 or later
- SQL Server and SQL Server Management Studio (SSMS)

### Setup
1. Clone the repository:
   ```
   git clone https://github.com/hadelnashwan/DVLD-Driving-License-Management.git
   ```
2. Open SSMS and run `DVLD.sql` to create the `DVLD` database.
3. Open `DataAccessLayer/clsConnectionString.cs` and set your own SQL Server credentials:
   ```csharp
   "Server=.;Database=DVLD;User Id=YOUR_USER;Password=YOUR_PASSWORD;"
   ```
4. Open `DVLD Project.sln` in Visual Studio and press **F5**.

### Demo login
- Username: `[your demo username]`
- Password: `[your demo password]`

## Screenshots

| Login | Main screen |
|---|---|
| ![Login]("C:\Users\Lenovo\Pictures\Screenshots\Screenshot 2026-12-26 205751.png") | ![Main]("C:\Users\Lenovo\Pictures\Screenshots\Screenshot 2026-12-26 210113.png") |

## What I Learned

- Designing a layered application and separating concerns
- Working with ADO.NET and parameterized queries to prevent SQL injection
- Modeling a real-world workflow: applications, tests, licenses and detention

## License

This project is licensed under the MIT License.
