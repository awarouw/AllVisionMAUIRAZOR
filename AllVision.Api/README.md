# AllVision ERP API Documentation

## Overview
AllVision API is a comprehensive backend for an ERP system with built-in authentication, authorization, and role-based access control. It follows standard ERP patterns from Microsoft Dynamics/Navision.

## Features
- **JWT Authentication**: Secure token-based authentication
- **Role-Based Access Control**: 11 predefined ERP roles with specific permissions
- **Database Management**: Entity Framework Core with SQL Server support
- **API Documentation**: Built-in Swagger/OpenAPI documentation
- **User & Permission Management**: Complete user lifecycle management

## Installation

### Prerequisites
- .NET 10 SDK
- SQL Server or SQL Server Express
- Visual Studio 2026 or similar IDE

### Setup Steps

1. **Clone/Download the project**

2. **Update Connection String** (appsettings.json)
   ```json
   "ConnectionStrings": {
	 "DefaultConnection": "Your_Connection_String_Here"
   }
   ```

3. **Apply Migrations**
   ```bash
   dotnet ef database update
   ```
   The database will be automatically created with seed data.

4. **Run the Application**
   ```bash
   dotnet run
   ```

5. **Access API Documentation**
   - Open browser: `http://localhost:5000`
   - Swagger UI will be displayed automatically

## Default Users for Testing

| UserId | Password | Role | Full Name |
|--------|----------|------|-----------|
| ADMIN | Admin@123 | Administrator | System Administrator |
| SALES001 | Sales@123 | Sales Manager | John Sales Manager |
| SALES002 | Sales@456 | Sales Person | Jane Sales Person |
| PURCH001 | Purchase@123 | Purchase Manager | Mike Purchase Manager |
| INV001 | Inventory@123 | Inventory Manager | Sarah Inventory Manager |
| FIN001 | Finance@123 | Accountant | Robert Accountant |

## API Endpoints

### Authentication
- `POST /api/auth/login` - User login
- `GET /api/auth/user/{userId}` - Get user info with permissions

### Users Management
- `GET /api/users` - Get all users (Admin only)
- `GET /api/users/{userId}` - Get user details
- `POST /api/users` - Create new user (Admin only)
- `PUT /api/users/{userId}` - Update user (Admin only)
- `PUT /api/users/{userId}/change-password` - Change password
- `POST /api/users/{userId}/roles/{roleId}` - Assign role (Admin only)
- `DELETE /api/users/{userId}/roles/{roleId}` - Remove role (Admin only)

### Roles Management
- `GET /api/roles` - Get all roles
- `GET /api/roles/{roleId}` - Get role details
- `POST /api/roles` - Create new role (Admin only)
- `PUT /api/roles/{roleId}` - Update role (Admin only)

### Permissions
- `GET /api/permission/user/{userId}` - Get user permissions
- `GET /api/permission/check/{userId}/{objectId}/{permission}` - Check specific permission

## Standard ERP Roles

### 1. ADMINISTRATOR
- Full system access
- Create, modify, delete all data
- Access to all modules

### 2. SALESMANAGER
- Manage sales operations
- Approve sales orders
- Create and modify invoices
- View inventory

### 3. SALESPERSON
- Create sales orders
- Modify own orders
- View invoices and inventory
- Cannot delete orders

### 4. PURCHASEMANAGER
- Manage purchase operations
- Approve purchase orders
- Manage inventory
- Full purchase permissions

### 5. PURCHASEUSER
- Create purchase orders
- Modify orders
- View inventory
- Limited permissions

### 6. INVENTORYMANAGER
- Full inventory management
- Track stock movements
- View sales and purchase orders

### 7. ACCOUNTANT
- Record financial transactions
- Manage finance records
- View invoices
- Create journal entries

### 8. FINANCIALMANAGER
- Approve financial transactions
- Financial reporting
- View all financial data
- Manage accounts

### 9. FIXEDASSETMANAGER
- Manage fixed assets
- Asset depreciation
- Asset transfers
- Financial integration

### 10. HRMANAGER
- Human resources management
- Employee records
- Payroll processing
- Leave management

### 11. VIEWER
- Read-only access
- View reports across modules
- Cannot modify data

## Permissions Matrix

Each role has specific permissions for different objects:
- **READ**: View data
- **INSERT**: Create new data
- **MODIFY**: Edit existing data
- **DELETE**: Remove data (rarely granted)
- **EXECUTE**: Execute operations (posting, approving, etc.)
- **VALUE**: Approve monetary values

## Database Schema

### Tables
1. **SystemUser** - User accounts
2. **SystemRoles** - Role definitions
3. **SystemUserRoles** - User-Role mappings
4. **SystemObject** - Modules and features
5. **SystemPermission** - Role-Object permissions
6. **SystemUserMenu** - Menu customization per role

### Key Fields
- `RowStatus`: 0=Active, 1=Inactive
- `CreatedBy/CreatedTime`: Audit trail
- `LastModifiedBy/LastModifiedTime`: Audit trail

## Login Flow

1. User submits UserId and Password to `/api/auth/login`
2. System validates credentials
3. Checks user status (blocked, posting period)
4. Verifies password using BCrypt
5. Retrieves user roles and permissions
6. Generates JWT token
7. Returns token and user info

## Token Usage

Include JWT token in request header:
```
Authorization: Bearer <token>
```

## Example Login Request

```bash
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"userId":"ADMIN","password":"Admin@123"}'
```

## Example Login Response

```json
{
  "success": true,
  "message": "Login successful",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "user": {
	"id": 1,
	"userId": "ADMIN",
	"userName": "System Administrator",
	"eMailAddress": "admin@allvision.com",
	"roles": ["ADMINISTRATOR"],
	"permissions": [...]
  }
}
```

## Security Features

1. **Password Hashing**: BCrypt hashing for secure password storage
2. **JWT Tokens**: Stateless authentication with expiration
3. **Role-Based Access Control**: Fine-grained permission control
4. **SQL Injection Prevention**: Entity Framework parameterized queries
5. **CORS**: Configurable cross-origin resource sharing
6. **Audit Trail**: Track who modified what and when

## Configuration

### JwtSettings (appsettings.json)
```json
"JwtSettings": {
  "SecretKey": "your-secret-key-must-be-at-least-32-characters-long!",
  "Issuer": "AllVisionApi",
  "Audience": "AllVisionClient",
  "ExpirationHours": "24"
}
```

## Troubleshooting

### Database Connection Issues
- Verify connection string in appsettings.json
- Ensure SQL Server is running
- Check firewall settings

### Migration Issues
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### Authentication Issues
- Verify JWT secret key length (minimum 32 characters)
- Check token expiration time
- Ensure token is included in Authorization header

## Development

### Adding New Permissions
1. Add new SystemObject in SeedData.cs
2. Add permissions to relevant roles
3. Update role descriptions if needed

### Adding New Roles
1. Create role in SeedData.cs
2. Define permissions for new role
3. Assign roles to users as needed

## License
This project is part of the AllVision ERP system.
