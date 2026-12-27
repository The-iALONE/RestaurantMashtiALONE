# Restaurant Management System

A simple restaurant management desktop application written in C# and Windows Forms. The user interface is in Persian.

## Project Goal

The purpose of this project was to practice C# and desktop application development by building a restaurant management system. This is a learning project and is not intended for production use.

## Features

- Employee and customer management
- Food and category management
- Order registration and order details
- Order reports
- Employee login

## Architecture

The project follows a layered structure:

It uses the Repository pattern to organize database access. Repository classes and interfaces are defined in the `DataAccess` project.

- `RestaurantMashtiALONE`: Windows Forms user interface
- `DataAccess`: Repositories for working with the database
- `DomainModle`: Models, Entity Framework context, migrations, and database initialization
- `FrameWork`: Helper classes

## Technologies

- C# and .NET Framework 4.7.2
- Windows Forms
- Entity Framework 6
- Microsoft SQL Server
- LINQ

## Getting Started

### Requirements

- Windows
- Visual Studio with the **.NET desktop development** workload and .NET Framework 4.7.2 targeting pack
- SQL Server Express or another SQL Server instance
- A Windows account with permission to connect to SQL Server and create a database

### Run the Project

1. Clone or download the repository and open `RestaurantMashtiALONE.sln` in Visual Studio.
2. Restore the NuGet packages and build the solution.
3. Open `RestaurantMashtiALONE/App.config` and check the `RestaurantMashtiAloneContext` connection string. The default server is `localhost`. Change it to your SQL Server instance if needed, for example `localhost\SQLEXPRESS`.
4. Make sure a database named `RestaurantMashtiAlone` does not already exist on that instance, or choose another database name in the connection string. The application will use an existing database if one exists; it will not replace it.
5. Set `RestaurantMashtiALONE` as the startup project and run it. On first run, the application creates the database, applies the migrations, and creates a demo account.
6. Log in using:

   - Username: `admin`
   - Password: `admin123`

The demo account is created only when the application creates a new database. If you connect to an existing database, use an existing employee account instead.

**Note:** The demo credentials and current password handling are for learning and testing only. Do not use this application as-is in production.

## Demo Video

Coming soon.
