# Apartment/Hostel Billing System

A comprehensive billing management system for apartments and hostels built with ASP.NET Core Razor Pages and SQL Server.

## Features

### ✅ Tenant Management
- Add/update tenant details
- Room assignment
- Check-in/check-out tracking
- Tenant status management

### ✅ Billing Management
- Auto-generate monthly bills for all active tenants
- Support for multiple charge types:
  - Rent
  - Water
  - Electricity
  - Internet
  - Security Fee
  - Other Charges
- Edit/override individual bill charges
- Automatic total calculation

### ✅ Payment Tracking
- Record payments for bills
- Track payment history
- Automatic bill status update (paid/unpaid)
- Track overdue bills with days overdue calculation
- Multiple payment methods support

### ✅ Reporting
- **Monthly Revenue Report**: View revenue by month with filtering options
- **Tenant Balances**: See outstanding balances for each tenant
- **Outstanding Payments**: Detailed view of all unpaid bills

## Technology Stack

- **Framework**: ASP.NET Core 8.0 (Razor Pages)
- **Database**: SQL Server 2022 (Docker)
- **ORM**: Entity Framework Core 8.0
- **Architecture**: Repository Pattern with Unit of Work
- **Testing**: xUnit for unit and integration tests
- **Containerization**: Docker with Docker Compose
- **UI**: Bootstrap 5

## Prerequisites

### For Local Development
- .NET 8.0 SDK or later
- SQL Server (LocalDB, Express, or Full SQL Server)
- Visual Studio 2022 or Visual Studio Code (optional)

### For Docker Deployment
- Docker Desktop (Windows/Mac) or Docker Engine (Linux)
- Docker Compose

## Architecture

### Repository Pattern
This project implements the Repository pattern to abstract the data access layer, making the application more maintainable and testable. The key components are:

- `IRepository<T>`: Generic interface defining common CRUD operations
- `Repository<T>`: Generic implementation of the repository pattern
- Dependency Injection: Configured in `Program.cs`

### Testing
- Unit tests are written using xUnit
- Integration tests use an in-memory SQLite database
- Test projects follow the same folder structure as the main project

## Development Setup

### Local Development

1. Clone the repository
2. Update the connection string in `appsettings.json`
3. Run database migrations:
   ```bash
   dotnet ef database update
   ```
4. Run the application:
   ```bash
   dotnet run
   ```

### Running Tests

```bash
cd ApartmentBillingSystem.UnitTests
dotnet test
```

## Docker Deployment

### Prerequisites
- Docker Desktop (Windows/Mac) or Docker Engine (Linux)
- Docker Compose

### Running with Docker Compose

1. Navigate to the project root directory
2. Build and start the containers:
   ```bash
   docker-compose up --build -d
   ```
3. The application will be available at:
   - Web Interface: http://localhost:5000
   - Database: localhost,1433 (sauser/Faisal@12)

4. To stop the containers:
   ```bash
   docker-compose down
   ```

### Environment Variables

Configure the following environment variables in `docker-compose.yml` as needed:

- `ASPNETCORE_ENVIRONMENT`: Set to `Production` or `Development`
- `ConnectionStrings__DefaultConnection`: Database connection string
- `SA_PASSWORD`: SQL Server system administrator password

### 1. Clone/Download the Project

Navigate to the project directory:
```bash
cd ApartmentBillingSystem
```

### 2. Update Connection String

Edit `appsettings.json` and update the connection string if needed:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=host.docker.internal,1433;Database=HostelBillingDB;User Id=sauser;Password=Faisal@12;TrustServerCertificate=True;"
  }
}
```

For SQL Server Express, use:
```
Server=host.docker.internal,1433;Database=HostelBillingDB;User Id=sauser;Password=Faisal@12;TrustServerCertificate=True;
```

### 3. Install Entity Framework Tools (if not already installed)

```bash
dotnet tool install --global dotnet-ef
```

### 4. Create Database Migration

Run the following commands to create and apply the database migration:

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

This will:
- Create a `Migrations` folder with the migration files
- Create the database in SQL Server
- Create all necessary tables (Tenants, Bills, Payments)

### 5. Run the Application

```bash
dotnet run
```

Or use Visual Studio:
- Press F5 or click the Run button

The application will be available at `https://localhost:5001` or `http://localhost:5000`

## Database Schema

### Tables

1. **Tenants**
   - Id (Primary Key)
   - FullName
   - Email (Unique)
   - PhoneNumber
   - RoomNumber
   - CheckInDate
   - CheckOutDate
   - IsActive
   - CreatedDate

2. **Bills**
   - Id (Primary Key)
   - TenantId (Foreign Key)
   - BillingMonth
   - Rent, Water, Electricity, Internet, SecurityFee, OtherCharges
   - TotalAmount
   - IsPaid
   - PaymentDate
   - DueDate
   - CreatedDate
   - Notes

3. **Payments**
   - Id (Primary Key)
   - BillId (Foreign Key)
   - TenantId (Foreign Key)
   - Amount
   - PaymentDate
   - PaymentMethod
   - Notes
   - CreatedDate

## Usage Guide

### Adding a Tenant
1. Navigate to **Tenants** → **Add New Tenant**
2. Fill in tenant details (Name, Email, Phone, Room Number, Check-in Date)
3. Click **Create**

### Generating Monthly Bills
1. Navigate to **Billing** → **Generate Monthly Bills**
2. Select the billing month
3. Set default charges (Rent, Water, Electricity, etc.)
4. Set days until due date
5. Click **Generate Bills** - bills will be created for all active tenants

### Recording a Payment
1. Navigate to **Payments** → **Record Payment**
2. Select the bill (or go from Bill Details page)
3. Enter payment amount, date, and method
4. Click **Record Payment**
5. Bill status will automatically update if fully paid

### Viewing Reports
- **Monthly Revenue**: Shows revenue breakdown by month
- **Tenant Balances**: Lists all tenants with outstanding balances
- **Outstanding Payments**: Detailed view of all unpaid bills

## Project Structure

```
ApartmentBillingSystem/
├── Data/
│   └── ApplicationDbContext.cs      # Database context
├── Models/
│   ├── Tenant.cs                    # Tenant model
│   ├── Bill.cs                      # Bill model
│   └── Payment.cs                   # Payment model
├── Pages/
│   ├── Tenants/                     # Tenant management pages
│   ├── Bills/                       # Billing management pages
│   ├── Payments/                    # Payment tracking pages
│   └── Reports/                     # Reporting pages
├── wwwroot/                         # Static files (CSS, JS, images)
├── appsettings.json                 # Configuration
└── Program.cs                       # Application entry point
```

## Troubleshooting

### Database Connection Issues
- Ensure SQL Server is running
- Verify the connection string in `appsettings.json`
- Check that the database name doesn't already exist (or delete it first)

### Migration Errors
- Delete the `Migrations` folder and try again
- Ensure Entity Framework tools are installed: `dotnet tool install --global dotnet-ef`

### Port Already in Use
- Change the port in `Properties/launchSettings.json` or stop the process using the port

## Future Enhancements

- Email notifications for overdue bills
- PDF invoice generation
- Tenant portal for viewing bills
- Advanced reporting with charts
- Multi-user authentication and authorization
- Export reports to Excel/PDF

## License

This project is created for educational purposes.

## Support

For issues or questions, please check the code comments or refer to ASP.NET Core documentation.


