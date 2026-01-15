using CrmSaas.Api.Data;
using CrmSaas.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CrmSaas.Api.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(CrmDbContext context)
    {
        await context.Database.MigrateAsync();
        
        if (await context.Tenants.AnyAsync())
        {
            return;
        }

        var defaultTenant = new Tenant
        {
            Id = Guid.NewGuid(),
            Name = "Default Tenant",
            Subdomain = "default",
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = Guid.Empty
        };

        context.Tenants.Add(defaultTenant);
        await context.SaveChangesAsync();

        context.SetTenantId(defaultTenant.Id);

        var permissions = new[]
        {
            new Permission { Name = "customers.read", Resource = "customers", Action = "read", Description = "Read customers", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
            new Permission { Name = "customers.write", Resource = "customers", Action = "write", Description = "Create/Update customers", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
            new Permission { Name = "customers.delete", Resource = "customers", Action = "delete", Description = "Delete customers", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
            new Permission { Name = "leads.read", Resource = "leads", Action = "read", Description = "Read leads", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
            new Permission { Name = "leads.write", Resource = "leads", Action = "write", Description = "Create/Update leads", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
            new Permission { Name = "leads.delete", Resource = "leads", Action = "delete", Description = "Delete leads", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
            new Permission { Name = "opportunities.read", Resource = "opportunities", Action = "read", Description = "Read opportunities", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
            new Permission { Name = "opportunities.write", Resource = "opportunities", Action = "write", Description = "Create/Update opportunities", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
            new Permission { Name = "opportunities.delete", Resource = "opportunities", Action = "delete", Description = "Delete opportunities", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
            new Permission { Name = "orders.read", Resource = "orders", Action = "read", Description = "Read orders", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
            new Permission { Name = "orders.write", Resource = "orders", Action = "write", Description = "Create/Update orders", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
            new Permission { Name = "orders.delete", Resource = "orders", Action = "delete", Description = "Delete orders", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
            new Permission { Name = "tickets.read", Resource = "tickets", Action = "read", Description = "Read tickets", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
            new Permission { Name = "tickets.write", Resource = "tickets", Action = "write", Description = "Create/Update tickets", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
            new Permission { Name = "tickets.delete", Resource = "tickets", Action = "delete", Description = "Delete tickets", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
            new Permission { Name = "campaigns.read", Resource = "campaigns", Action = "read", Description = "Read campaigns", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
            new Permission { Name = "campaigns.write", Resource = "campaigns", Action = "write", Description = "Create/Update campaigns", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
            new Permission { Name = "campaigns.delete", Resource = "campaigns", Action = "delete", Description = "Delete campaigns", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
            new Permission { Name = "reports.read", Resource = "reports", Action = "read", Description = "Read reports", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
            new Permission { Name = "admin.all", Resource = "admin", Action = "all", Description = "Full admin access", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty }
        };

        context.Permissions.AddRange(permissions);
        await context.SaveChangesAsync();

        var adminRole = new Role
        {
            Id = Guid.NewGuid(),
            TenantId = defaultTenant.Id,
            Name = "Administrator",
            Description = "Full system access",
            IsSystemRole = true,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = Guid.Empty
        };

        var salesRole = new Role
        {
            Id = Guid.NewGuid(),
            TenantId = defaultTenant.Id,
            Name = "Sales",
            Description = "Sales team access",
            IsSystemRole = true,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = Guid.Empty
        };

        var supportRole = new Role
        {
            Id = Guid.NewGuid(),
            TenantId = defaultTenant.Id,
            Name = "Support",
            Description = "Customer support access",
            IsSystemRole = true,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = Guid.Empty
        };

        context.Roles.AddRange(adminRole, salesRole, supportRole);
        await context.SaveChangesAsync();

        foreach (var permission in permissions)
        {
            context.RolePermissions.Add(new RolePermission
            {
                RoleId = adminRole.Id,
                PermissionId = permission.Id,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.Empty
            });
        }

        var salesPermissions = permissions.Where(p => 
            p.Resource == "customers" || p.Resource == "leads" || 
            p.Resource == "opportunities" || p.Resource == "orders").ToList();

        foreach (var permission in salesPermissions)
        {
            context.RolePermissions.Add(new RolePermission
            {
                RoleId = salesRole.Id,
                PermissionId = permission.Id,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.Empty
            });
        }

        var supportPermissions = permissions.Where(p => 
            p.Resource == "customers" || p.Resource == "tickets").ToList();

        foreach (var permission in supportPermissions)
        {
            context.RolePermissions.Add(new RolePermission
            {
                RoleId = supportRole.Id,
                PermissionId = permission.Id,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.Empty
            });
        }

        await context.SaveChangesAsync();

        var adminUser = new User
        {
            Id = Guid.NewGuid(),
            TenantId = defaultTenant.Id,
            Email = "admin@default.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
            FirstName = "System",
            LastName = "Administrator",
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = Guid.Empty
        };

        context.Users.Add(adminUser);
        await context.SaveChangesAsync();

        context.UserRoles.Add(new UserRole
        {
            UserId = adminUser.Id,
            RoleId = adminRole.Id,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = Guid.Empty
        });

        await context.SaveChangesAsync();
    }
}
