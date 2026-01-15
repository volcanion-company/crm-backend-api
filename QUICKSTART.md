# Quick Start Guide

## Step 1: Install Prerequisites

Make sure you have:
- .NET 8 SDK installed
- SQL Server (LocalDB, Express, or Full version)
- EF Core tools: `dotnet tool install --global dotnet-ef`

## Step 2: Configure Database

Edit `src/CrmSaas.Api/appsettings.json` and update the connection string:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=CrmSaas;User Id=sa;Password=YourPassword;TrustServerCertificate=True;MultipleActiveResultSets=true"
}
```

For LocalDB (Windows):
```json
"DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=CrmSaas;Trusted_Connection=True;MultipleActiveResultSets=true"
```

## Step 3: Create Database

```bash
cd src/CrmSaas.Api
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## Step 4: Build and Run

```bash
cd src/CrmSaas.Api
dotnet build
dotnet run
```

The API will start at:
- HTTPS: https://localhost:7000
- HTTP: http://localhost:5000
- Swagger UI: https://localhost:7000/swagger

## Step 5: Test the API

### Login (Get Access Token)

```bash
curl -X POST https://localhost:7000/api/v1/auth/login \
  -H "Content-Type: application/json" \
  -H "X-Tenant-ID: {TENANT_GUID}" \
  -d '{
    "email": "admin@default.com",
    "password": "Admin@123",
    "tenantId": "{TENANT_GUID}"
  }'
```

**Note**: After first run, check the database for the default tenant GUID, or check the console logs.

### Get Customers (with Authentication)

```bash
curl -X GET https://localhost:7000/api/v1/customers \
  -H "Authorization: Bearer {YOUR_ACCESS_TOKEN}" \
  -H "X-Tenant-ID: {TENANT_GUID}"
```

## Default Credentials

- **Email**: admin@default.com
- **Password**: Admin@123
- **Tenant**: Check logs or database for the default tenant GUID

## API Documentation

Once running, open your browser to:
- Swagger UI: https://localhost:7000/swagger

## Troubleshooting

### Port Already in Use
Change ports in `src/CrmSaas.Api/Properties/launchSettings.json`

### Database Connection Failed
- Verify SQL Server is running
- Check connection string in appsettings.json
- Ensure database user has proper permissions

### Migration Failed
```bash
dotnet ef database drop --force
dotnet ef migrations remove
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## Project Structure

```
backend/
├── CrmSaas.slnx                    # Solution file
├── src/
│   └── CrmSaas.Api/
│       ├── Controllers/             # API Controllers
│       ├── Data/                    # DbContext & Migrations
│       ├── Middleware/              # Custom middleware
│       ├── Models/                  # Domain entities
│       ├── Services/                # Business logic
│       ├── Validators/              # FluentValidation validators
│       ├── Program.cs               # App entry point
│       └── appsettings.json         # Configuration
```

## Next Steps

1. Test all API endpoints using Swagger UI
2. Create additional tenants via `/api/v1/tenants`
3. Create users and assign roles
4. Start building your frontend application
5. Implement additional business logic as needed

## Development Tips

- Use Swagger UI for API exploration
- Check `logs/` folder for application logs
- All entities support soft delete
- Audit logs track all important operations
- Multi-tenant isolation is automatic via middleware

## Production Deployment

Before deploying to production:

1. Update JWT secret key in appsettings.json
2. Use environment variables for sensitive data
3. Enable HTTPS enforcement
4. Configure proper CORS policies
5. Set up database backups
6. Configure proper logging (Application Insights, etc.)
7. Review and adjust connection pool settings
8. Implement rate limiting
9. Add health check endpoints
10. Configure proper exception handling for production

## Support

For issues or questions, refer to the main README.md file.
