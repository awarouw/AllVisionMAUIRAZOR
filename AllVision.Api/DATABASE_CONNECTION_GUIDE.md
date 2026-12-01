# Database Connection & Configuration Guide

## Connection Status: ✅ SUCCESSFUL

### Database Information
- **Database Name:** AllVisionMAUIDb
- **Server:** localhost
- **User ID:** AlVisionAdmin
- **Provider:** SQL Server (Microsoft.EntityFrameworkCore.SqlServer)

### Connection String (Updated)
```
Data Source=localhost;Initial Catalog=AllVisionMAUIDb;User ID=AlVisionAdmin;Password=4dm1nAlVision;TrustServerCertificate=True;Encrypt=True
```

### Key Changes Made
1. **Removed quotes** from database name and server: `'localhost'` → `localhost`, `'AllVisionMAUIDb'` → `AllVisionMAUIDb`
2. **Added TrustServerCertificate=True** - Trusts the SSL certificate chain
3. **Added Encrypt=True** - Enables encryption for the connection
4. **Added Persist Security Info** - Security setting (optional but recommended)

### Why These Changes Were Needed
The original connection string was causing an SSL/TLS certificate validation error:
```
Error: A connection was successfully established with the server, but then an error occurred 
during the login process. The certificate chain was issued by an authority that is not trusted.
```

The fix involved:
- Trusting the server certificate (`TrustServerCertificate=True`)
- Enabling encryption (`Encrypt=True`)
- Removing unnecessary quotes which were being interpreted as literal characters

### Database Migrations
✅ **Applied Migration:** `20261201052024_InitialCreate`

**Note:** There are warnings about decimal column precision for:
- `PurchaseAmountApprovalLimit` on SystemUser entity
- `SalesAmountApprovalLimit` on SystemUser entity

These can be fixed by specifying explicit precision/scale in the entity configuration if needed.

### Testing the Connection
You can verify the connection is working by running:
```bash
dotnet ef dbcontext info -p AllVision.Api
```

### Available Test Credentials
Based on the seed data:
- **User ID:** Admin01
- **Password:** Admin@123
- **Role:** Admin

## Development Workflow

### Create a New Migration
```bash
dotnet ef migrations add <MigrationName> -p AllVision.Api
```

### Apply Migrations to Database
```bash
dotnet ef database update -p AllVision.Api
```

### Revert Last Migration
```bash
dotnet ef database update <PreviousMigrationName> -p AllVision.Api
```

### View Pending Migrations
```bash
dotnet ef migrations list -p AllVision.Api
```

## Configuration Files
- **appsettings.Development.json** - Development connection string with SSL settings
- **AllVisionDbContext.cs** - Database context configuration
- **Models/** - Entity models for the database

## Next Steps
1. Build and run the API project to ensure database connectivity
2. Test login with the seed credentials
3. Verify data is being read correctly from the database
4. Mobile app can now connect to the API backend
