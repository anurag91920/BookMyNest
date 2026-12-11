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




BookMyNest -- Deployment Guide (MonsterASP.NET)
This document records the deployment process used for BookMyNest, so
the same steps can be followed when deploying another ASP.NET Core MVC
website.
Important: This guide is based on the deployment setup used for
BookMyNest: ASP.NET Core / .NET 8, Entity Framework Core, SQL Server,
ASP.NET Core Identity, and MonsterASP.NET. Other hosting providers may
use different settings.

1. Project technology and deployment requirements
The BookMyNest project uses:
- ASP.NET Core MVC
- .NET 8
- C#
- Entity Framework Core
- Microsoft SQL Server
- ASP.NET Core Identity
- Visual Studio
- MonsterASP.NET hosting
Before starting, make sure:
- The project runs successfully on your local computer.
- The project builds without errors.
- The database and Entity Framework migrations are working locally.
- You know which configuration values the application needs at
  runtime.
2. Create a website on MonsterASP.NET
1. Sign in to the MonsterASP.NET control panel.
2. Open the Websites section.
3. Create a new website.
4. Choose the free plan if it meets your needs.
5. Select the ASP.NET Core/.NET hosting option.
6. Choose the required .NET version. BookMyNest was deployed using
   .NET 8.
7. Give the website a name and finish creating it.
Example website address used for BookMyNest:

https://bookmynest.runasp.net/

The hostname for another project will be different.
3. Create a hosted SQL Server database
1. Open the Databases section in the hosting control panel.
2. Create a new MSSQL / SQL Server database.
3. Select the available free database option, if suitable.
4. Note the following details shown by the hosting provider:
   - Database server / host
   - Database name
   - Database username
   - Database password
   - Port, if displayed
5. Open the database's management page and check that the database
   login/user is created and has access to the database.
BookMyNest used a hosted SQL Server database. The actual password must
remain private.

Do not use your local SQL Server connection string on the hosted
website. A local value such as ANURAG\SQLEXPRESS and
HotelBookingDB points to the developer's computer, not the hosting
database.
4. Configure the connection string securely
The application reads its database connection string in Program.cs
using:
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);
For the hosted website, open the database management page in
MonsterASP.NET and copy the provider's Local connection string for
the hosted database.
- Use the hosting provider's Local connection string for an
  application running on MonsterASP.NET.
- The Remote connection details are for connecting from an external
  computer or database client, when remote access is enabled.
- Do not manually guess or construct the connection string if the
  provider supplies one.
In the website's environment-variable/settings area, add this variable:
  Name                                     Value
  ConnectionStrings__DefaultConnection   The complete Local SQL Server
connection string copied from the
hosting database page
The double underscore (__) is important. ASP.NET Core maps it to the
configuration section/key ConnectionStrings:DefaultConnection.

Do not add extra quotation marks around the value. Check for accidental
spaces or line breaks.
5. Configure the Admin account
BookMyNest seeds an Admin account from configuration. The application
expects these configuration keys:
- AdminAccount:Email
- AdminAccount:Password
Set them as website environment variables:

  Environment variable       Value
  AdminAccount__Email      Your chosen Admin email address
AdminAccount__Password   A strong password chosen by you

Use your own credentials. Never copy example passwords into a public
repository or documentation.

If the application is configured to require these values at startup,
leaving them blank can prevent the website from starting.

Optional environment variable:

  Name                       Value
  ASPNETCORE_ENVIRONMENT   Production

Save the environment variables and restart the website after changing
them.
6. Prepare Program.cs for database migrations
BookMyNest uses Entity Framework Core migrations. During the initial
hosted deployment, the application was configured to apply pending
migrations when it starts.

The migration step was placed inside the application's service scope,
before role and Admin seeding:
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var db = services.GetRequiredService<ApplicationDbContext>();
    await db.Database.MigrateAsync();

    // Continue with the project's existing role seeding
    // and Admin account seeding code here.
}
Make sure the file has the required namespaces, including:
using Microsoft.EntityFrameworkCore;
Important deployment notes:
- Keep the project's existing role-seeding and Admin-seeding code. Do
  not replace it with the abbreviated comment above.
- Back up the database before applying migrations to an existing
  production database.
- Automatic migrations at application startup are convenient for a
  small learning project, but should be reviewed carefully for a
  production application. A controlled migration process is generally
  safer for production.
- Do not assume that migrations marked as applied on your local
  computer have also been applied to the hosted database. They are
  separate databases.
7. Publish from Visual Studio using Web Deploy
1. Open the project/solution in Visual Studio.
2. Right-click the ASP.NET Core web project.
3. Select Publish.
4. Choose the option to import a publish profile.
5. In MonsterASP.NET, download the website's Visual Studio Web Deploy
   publish profile (.publishSettings).
6. Import that profile into Visual Studio.
7. Review the publish settings:
   - Configuration: Release
   - Target Framework: net8.0
   - Deployment mode: Framework-dependent (as used for BookMyNest)
   - Target runtime: Portable
8. Ensure Web Deploy is enabled for the website in the hosting control
   panel, if the provider requires it.
9. Publish the project.
Treat the .publishSettings file as a secret because it may contain
deployment credentials. Do not upload it to GitHub or share it publicly.
8. Restart and open the website
After publishing:
1. Return to the MonsterASP.NET control panel.
2. Restart the website/application.
3. Open the website's URL in a browser.
4. Test the Home page.
BookMyNest's deployed URL:

https://bookmynest.runasp.net/

A Home page loading successfully confirms that the application is
responding, but it does not prove that every feature or database
operation works. Continue with the tests below.
9. Test the deployed application
Run through the important user journeys:
- [ ] Home page loads.
- [ ] Customer registration works.
- [ ] Customer login and logout work.
- [ ] Admin login works.
- [ ] Admin Dashboard opens for Admin.
- [ ] Staff and Customer users see only the pages allowed for their
  roles.
- [ ] Room list loads from the hosted database.
- [ ] Room Type list loads from the hosted database.
- [ ] Admin can create, edit, and delete records where allowed.
- [ ] Customer can create a booking.
- [ ] Booking appears in the correct database/list.
- [ ] Booking dates, room availability, guest capacity, and total
  amount behave correctly.
- [ ] Check-in, check-out, cancellation, and invoice features work
  according to their permissions.
- [ ] Refreshing the website does not lose saved database records.
Test with sample data first. Do not use real customer information during
initial testing.
10. Troubleshooting: HTTP Error 500.30
HTTP Error 500.30 - ASP.NET Core app failed to start is a general
startup error. It does not identify the root cause by itself.

For BookMyNest, the hosting logs showed this SQL Server error:
Microsoft.Data.SqlClient.SqlException:
Login failed for user 'db87084'.
Error Number: 18456
The stack trace showed the failure happened while Entity Framework Core
was running:
await db.Database.MigrateAsync();
This meant the app had reached the database migration step, but SQL
Server rejected the login. It was not, by itself, evidence of a C#
compilation error.
Steps to fix SQL login failure
1. Open MonsterASP.NET → Databases → your database → Manage.
2. Check that the database username exists and is authorized to access
   that database.
3. If the provider allows it, reset/set the database user's password.
4. Copy the fresh Local connection string from the provider.
5. Open the website's environment variables/settings.
6. Update ConnectionStrings__DefaultConnection with the new Local
   connection string.
7. Check the variable name carefully, including both underscores.
8. Save the setting and restart the website.
9. Open the website again and check the latest logs.
If SQL Server still reports error 18456, contact MonsterASP.NET support
and ask them to verify that the database login is correctly provisioned
and mapped to the database. Share the database name, username, and error
number only as needed. Never send the database password in a support
ticket or screenshot.
Other common checks
- Confirm that the website targets the .NET version supported/enabled
  by the hosting plan.
- Confirm that the hosted connection string is not still pointing to a
  local server such as ANURAG\\SQLEXPRESS.
- Confirm the Admin email and password environment variables are
  present if required by startup code.
- Check the latest application logs for the first exception, not just
  the final 500.30 page.
- After troubleshooting, turn off verbose/stdout debug logging if it
  is no longer needed, to avoid unnecessary log growth and exposure of
  diagnostic details.
11. Security checklist
- [ ] Never commit database passwords, Admin passwords, or
  publish-profile credentials to Git.
- [ ] Use environment variables or the hosting provider's secure
  configuration settings for secrets.
- [ ] Do not share screenshots that reveal passwords or complete
  connection strings.
- [ ] Use a strong, unique Admin password.
- [ ] Restrict Admin-only pages with authorization.
- [ ] Test customer/staff/admin permissions after deployment.
- [ ] Back up the hosted database before risky schema changes.
- [ ] Disable temporary diagnostic output and verbose logs when
  finished.
- [ ] Use HTTPS for the live website.
12. Reusable deployment checklist for another ASP.NET Core website
Use this checklist for the next project:
1. [ ] Confirm the app works locally.
2. [ ] Confirm the target .NET version.
3. [ ] Create a website on the hosting provider.
4. [ ] Create the hosted SQL Server database (if the app uses SQL
   Server).
5. [ ] Copy the provider's Local connection string.
6. [ ] Identify every configuration value/secrets required by the app.
7. [ ] Add the connection string and required secrets as environment
   variables.
8. [ ] Configure/apply Entity Framework migrations using a safe
   deployment approach.
9. [ ] Download and import the Web Deploy publish profile.
10. [ ] Publish from Visual Studio in Release configuration.
11. [ ] Restart the hosted application.
12. [ ] Check the live URL and hosting logs.
13. [ ] Test registration, login, roles, CRUD, and database-backed
    features.
14. [ ] Turn off temporary debug logging and keep all credentials
    private.
BookMyNest deployment reference
  Item                        Value / setting
  Hosting provider            MonsterASP.NET
Website                     bookmynest.runasp.net
Framework                   .NET 8
Publish method              Visual Studio Web Deploy
Publish configuration       Release
Deployment mode             Framework-dependent
Database                    Hosted MSSQL / SQL Server
EF Core migration           Database.MigrateAsync() during initial startup
Connection string setting   ConnectionStrings__DefaultConnection
Admin email setting         AdminAccount__Email
Admin password setting      AdminAccount__Password
Environment                 Production (optional setting used if configured)

Keep this file in your project's documentation folder. Update it
whenever you change hosting provider, database provider, deployment
settings, or required environment variables.
