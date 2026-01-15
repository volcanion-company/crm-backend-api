# CRM SaaS Backend

Enterprise-grade CRM SaaS backend built with .NET 10, featuring multi-tenancy, comprehensive business modules, and JWT authentication.

## Features

### Multi-Tenant Architecture
- Shared database with tenant isolation
- Tenant resolution via header or subdomain
- Tenant-aware DbContext with automatic filtering

### Core Modules
- **Customer Management**: Individual & company customers, contacts, interaction history
- **Lead Management**: Lead tracking, scoring, assignment, conversion to customer
- **Opportunity/Deal**: Sales pipeline, forecast, stage management
- **Order/Contract**: Quotations, orders, contracts with full lifecycle
- **Support/Ticket**: Ticket management with SLA tracking
- **Marketing**: Campaign management with email/SMS/notification support
- **Task/Activity**: Task tracking with reminders
- **Reports & Audit**: Dashboard, sales reports, audit logs

### Security & Authentication
- JWT Bearer Token (access + refresh tokens)
- BCrypt password hashing
- Role-based access control (RBAC)
- Permission-based authorization

### Enterprise Features
- Soft delete on all entities
- Audit trail for all operations
- Pagination, sorting, filtering
- Global exception handling
- Structured logging with Serilog
- OpenAPI + Scalar UI documentation

## Prerequisites

- .NET 10 SDK
- SQL Server (LocalDB, Express, or Full)
- Visual Studio 2024+ or VS Code

## Getting Started

### 1. Update Connection String

Edit `appsettings.json` and update the connection string:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=CrmSaas;User Id=sa;Password=YourPassword;TrustServerCertificate=True;MultipleActiveResultSets=true"
}
```

### 2. Create Database & Run Migrations

```bash
dotnet ef migrations add InitialCreate --project src/CrmSaas.Api
dotnet ef database update --project src/CrmSaas.Api
```

### 3. Build & Run

```bash
dotnet build
dotnet run --project src/CrmSaas.Api
```

The API will be available at:
- HTTPS: https://localhost:7000
- HTTP: http://localhost:5000

### 4. Access API Documentation

Navigate to `/scalar/v1` for interactive API documentation.

## Default Credentials

After first run, use these credentials to login:

- **Email**: admin@default.com
- **Password**: Admin@123
- **Tenant ID**: Check the logs or database for the default tenant GUID

## API Endpoints

### Authentication
- `POST /api/v1/auth/login` - Login
- `POST /api/v1/auth/refresh` - Refresh token
- `POST /api/v1/auth/logout` - Logout

### Customers
- `GET /api/v1/customers` - List customers (paginated)
- `POST /api/v1/customers` - Create customer
- `GET /api/v1/customers/{id}` - Get customer
- `PUT /api/v1/customers/{id}` - Update customer
- `DELETE /api/v1/customers/{id}` - Delete customer
- `GET /api/v1/customers/{id}/interactions` - Get interactions
- `POST /api/v1/customers/{id}/interactions` - Add interaction

### Leads
- `GET /api/v1/leads` - List leads
- `POST /api/v1/leads` - Create lead
- `GET /api/v1/leads/{id}` - Get lead
- `PUT /api/v1/leads/{id}` - Update lead
- `DELETE /api/v1/leads/{id}` - Delete lead
- `POST /api/v1/leads/{id}/convert` - Convert to customer

### Opportunities
- `GET /api/v1/opportunities` - List opportunities
- `POST /api/v1/opportunities` - Create opportunity
- `GET /api/v1/opportunities/{id}` - Get opportunity
- `PUT /api/v1/opportunities/{id}` - Update opportunity
- `DELETE /api/v1/opportunities/{id}` - Delete opportunity
- `GET /api/v1/opportunities/forecast` - Get revenue forecast

### Orders
- `GET /api/v1/orders` - List orders
- `POST /api/v1/orders` - Create order
- `GET /api/v1/orders/{id}` - Get order
- `PUT /api/v1/orders/{id}` - Update order
- `DELETE /api/v1/orders/{id}` - Delete order
- `POST /api/v1/orders/{id}/contract` - Create contract from order

### Tickets
- `GET /api/v1/tickets` - List tickets
- `POST /api/v1/tickets` - Create ticket
- `GET /api/v1/tickets/{id}` - Get ticket
- `PUT /api/v1/tickets/{id}` - Update ticket
- `DELETE /api/v1/tickets/{id}` - Delete ticket
- `GET /api/v1/tickets/{id}/comments` - Get comments
- `POST /api/v1/tickets/{id}/comments` - Add comment

### Campaigns
- `GET /api/v1/campaigns` - List campaigns
- `POST /api/v1/campaigns` - Create campaign
- `GET /api/v1/campaigns/{id}` - Get campaign
- `PUT /api/v1/campaigns/{id}` - Update campaign
- `DELETE /api/v1/campaigns/{id}` - Delete campaign
- `GET /api/v1/campaigns/{id}/members` - Get members
- `POST /api/v1/campaigns/{id}/members` - Add member

### Tasks
- `GET /api/v1/tasks` - List tasks
- `POST /api/v1/tasks` - Create task
- `GET /api/v1/tasks/{id}` - Get task
- `PUT /api/v1/tasks/{id}` - Update task
- `DELETE /api/v1/tasks/{id}` - Delete task
- `GET /api/v1/tasks/reminders` - Get upcoming reminders

### Reports
- `GET /api/v1/reports/dashboard` - Dashboard report
- `GET /api/v1/reports/sales` - Sales report
- `GET /api/v1/reports/custom/{reportType}` - Custom reports
- `GET /api/v1/reports/audit-logs` - Audit logs

## Authentication

All endpoints (except login/register) require JWT authentication. Include the token in the request header:

```
Authorization: Bearer {your-access-token}
X-Tenant-ID: {your-tenant-id}
```

## Database Schema

The system uses a shared database multi-tenancy strategy with the following key tables:

- **Tenants**: Tenant information
- **Users**: User accounts (tenant-scoped)
- **Roles & Permissions**: RBAC implementation
- **Customers**: Customer records
- **Leads**: Lead tracking
- **Opportunities**: Sales opportunities
- **Orders & Contracts**: Order management
- **Tickets**: Support tickets
- **Campaigns**: Marketing campaigns
- **TaskActivities**: Task management
- **AuditLogs**: Audit trail

## Configuration

Key configuration options in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "..."
  },
  "Jwt": {
    "Key": "Your-Secret-Key-At-Least-32-Characters",
    "Issuer": "CrmSaasApi",
    "Audience": "CrmSaasClient",
    "AccessTokenExpirationMinutes": 60,
    "RefreshTokenExpirationDays": 7
  },
  "MultiTenant": {
    "Strategy": "SharedDatabase",
    "ResolutionStrategy": "Header"
  }
}
```

## Development

### Adding Migrations

```bash
dotnet ef migrations add MigrationName --project src/CrmSaas.Api
dotnet ef database update --project src/CrmSaas.Api
```

### Running Tests

```bash
dotnet test
```

## Architecture

The project follows a modular monolith architecture:

- **Models**: Domain entities
- **Data**: DbContext and database configuration
- **Services**: Business logic layer
- **Controllers**: API endpoints
- **Middleware**: Cross-cutting concerns (tenant resolution, exception handling, audit)
- **Validators**: FluentValidation for request validation

## License

Proprietary - All rights reserved
