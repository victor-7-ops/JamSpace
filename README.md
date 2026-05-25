# 🎸 JamSpace — Studio Rehearsal Booking Management System

JamSpace is a comprehensive, full-stack Studio Rehearsal Booking and Management System. It is designed to replace manual booking processes with a smart, automated, conflict-aware platform, ensuring zero double-bookings and a seamless experience for both studio administrators and clients.

## 🌟 Key Features

### 🏢 JamSpace Admin (WPF Desktop App)
*   **Dashboard**: Live KPIs (Today's Bookings, Rooms Live Now, Available Rooms, Estimated Revenue) and an overview of upcoming sessions.
*   **Daily Visual Calendar**: A full 24-hour timeline grid with color-coded rooms, a live current-time needle, and detailed booking tooltips.
*   **Manual Booking System**: Staff can book walk-in clients with a real-time Cost Estimator that calculates room and equipment rates (₱) on the fly.
*   **Master File Management (CRUD)**: Easy management of Studio Rooms and Equipment Inventory, including rates and stock levels.

### 🌐 JamSpace Web (ASP.NET Core MVC Public Portal)
*   **Premium UI**: A sleek, dark-themed, glassmorphic design built with Bootstrap 5 and custom CSS.
*   **Live Booking & Cost Estimator**: Clients can select rooms, dates, and equipment add-ons, with JavaScript calculating their total cost in real-time.
*   **Smart Conflict Detection**: The API ensures that the selected room is available before confirming the booking, preventing overlaps.

## 🏗️ System Architecture & Technologies

The system is split into multiple projects to ensure clean architecture and separation of concerns:

| Component | Technology | Description |
|---|---|---|
| **JamSpace.Admin** | C# WPF (.NET 8) | Desktop application for staff to manage the studios, using MVVM and MaterialDesignInXAML. |
| **JamSpace.Web** | ASP.NET Core MVC (.NET 8) | Public website for clients to book online, featuring a modern, responsive design. |
| **JamSpace.Api** | ASP.NET Core Web API (.NET 8) | RESTful backend shared by both frontend applications, handling all business logic and database interactions. |
| **JamSpace.Shared** | .NET 8 Class Library | Shared models, DTOs, and Entity Framework Core DbContext used across the solution. |
| **Database** | SQL Server | Relational database managed via Entity Framework Core (Code-First). |

## 🚀 How to Run the Project

To run the full system locally, you need to start the API, the Web Portal, and the Admin App.

1.  **Clone the repository:**
    ```bash
    git clone https://github.com/victor-7-ops/JamSpace.git
    cd JamSpace
    ```

2.  **Start the API Server:**
    Open a terminal and run:
    ```bash
    dotnet run --project JamSpace.Api/JamSpace.Api.csproj
    ```
    *The API handles automatic database creation and initial data seeding.*

3.  **Start the Web Portal:**
    Open a second terminal and run:
    ```bash
    dotnet run --project JamSpace.Web/JamSpace.Web.csproj
    ```
    *Access the portal at `http://localhost:5013`*

4.  **Start the Admin Desktop App:**
    Open a third terminal and run:
    ```bash
    dotnet run --project JamSpace.Admin/JamSpace.Admin.csproj
    ```

## 🛡️ Smart Conflict Detection

JamSpace includes API-level conflict detection. When a booking request is made, the system checks the database for any existing bookings in the requested room that overlap with the requested start and end times. If a conflict is found, the transaction is safely rejected, ensuring a zero-conflict guarantee.

---
*Built as a final project demonstration for system development and integration.*
