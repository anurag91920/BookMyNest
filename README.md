# BookMyNest – Hotel Booking Management System

BookMyNest is an ASP.NET Core MVC-based Hotel Booking Management System developed using C#, Entity Framework Core, SQL Server, and ASP.NET Core Identity.

It helps manage hotel rooms, room types, guests, bookings, users, and invoices through a simple web-based interface.

##  Features

- **Authentication & Authorization**
  - Admin and Staff login
  - ASP.NET Core Identity authentication
  - Role-based access control
  - Access Denied page

- **Dashboard**
  - Total rooms
  - Available and occupied rooms
  - Booking statistics
  - Revenue summary
  - Recent bookings

- **Room Management**
  - Add, edit, view, and delete rooms
  - Manage room types
  - Room availability management

- **Booking Management**
  - Create and manage bookings
  - Check room availability
  - Booking date validation
  - Automatic fare calculation
  - Check-in and check-out
  - Booking cancellation

- **Guest Management**
  - Add, edit, and manage guest details
  - View guest booking history

- **Invoice Management**
  - Generate booking invoices
  - Print invoices

- **User Management**
  - Create Admin and Staff users
  - Enable and disable users

##  Technologies Used

| Technology | Purpose |
|---|---|
| C# | Programming Language |
| ASP.NET Core MVC | Web Framework |
| .NET 8 | Runtime |
| Entity Framework Core | ORM |
| SQL Server | Database |
| ASP.NET Core Identity | Authentication |
| HTML5 & CSS3 | Frontend |
| Bootstrap | Responsive UI |
| JavaScript | Client-side functionality |
| LINQ | Data Queries |
| Git & GitHub | Version Control |

##  Installation and Setup

### 1. Clone the Repository

```bash
git clone https://github.com/anurag91920/BookMyNest.git
```

### 2. Open the Project

Open `BookMyNest.slnx` in Visual Studio 2022.

### 3. Configure Database

Make sure SQL Server is installed and running.

Configure the database connection using .NET User Secrets:

```bash
dotnet user-secrets init
```

Set your connection string:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=YOUR_SERVER_NAME;Database=HotelBookingDB;Trusted_Connection=True;TrustServerCertificate=True"
```

Replace `YOUR_SERVER_NAME` with your SQL Server instance name.

### 4. Configure Admin Account

Set the Admin credentials using User Secrets:

```bash
dotnet user-secrets set "AdminAccount:Email" "your-admin-email@example.com"
dotnet user-secrets set "AdminAccount:Password" "YourStrongPassword123!"
```

Use your own secure password.

### 5. Apply Database Migrations

Open Package Manager Console in Visual Studio and run:

```powershell
Update-Database
```

Alternatively, use:

```bash
dotnet ef database update
```

### 6. Run the Application

```bash
dotnet run
```

Open the local URL shown in the terminal.

##  Project Structure

```text
BookMyNest/
│
├── Controllers/
├── Data/
├── Migrations/
├── Models/
├── Properties/
├── Views/
│   ├── Account/
│   ├── Bookings/
│   ├── Dashboard/
│   ├── Guests/
│   ├── Rooms/
│   ├── RoomTypes/
│   └── Users/
│
├── wwwroot/
├── appsettings.json
├── Program.cs
├── BookMyNest.csproj
└── BookMyNest.slnx
```

##  Security

- ASP.NET Core Identity authentication
- Role-based authorization
- Admin credentials stored using User Secrets
- Local configuration files excluded from Git tracking

**Important:** Never upload passwords, API keys, or sensitive connection strings to GitHub.

##  Developer

**Anurag Chaurasiya**

- GitHub: https://github.com/anurag91920
- LinkedIn: https://www.linkedin.com/in/anurag-chaurasiya-32a2442a5/

##  Project Information

**Project Name:** BookMyNest – Hotel Booking Management System

**Project Type:** ASP.NET Core MVC Web Application

**Purpose:** Hotel room, guest, booking, and user management.
