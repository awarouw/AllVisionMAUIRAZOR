# AllVision API - Quick Reference Guide

## 🚀 Quick Start (5 Minutes)

### 1. Build & Run
```bash
cd AllVision.Api
dotnet build
dotnet ef database update
dotnet run
```

### 2. Access API
- **Swagger UI**: http://localhost:5000
- **Health Check**: http://localhost:5000/api/health

### 3. First Login
```bash
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d "{\"userId\":\"ADMIN\",\"password\":\"Admin@123\"}"
```

---

## 📋 API Endpoints Reference

### Auth Endpoints
| Method | Endpoint | Auth Required | Purpose |
|--------|----------|---------------|---------|
| POST | `/api/auth/login` | No | User login |
| GET | `/api/auth/user/{userId}` | Yes | Get user info |

### User Management
| Method | Endpoint | Auth | Role | Purpose |
|--------|----------|------|------|---------|
| GET | `/api/users` | Yes | ADMIN | List all users |
| GET | `/api/users/{userId}` | Yes | - | Get user details |
| POST | `/api/users` | Yes | ADMIN | Create user |
| PUT | `/api/users/{userId}` | Yes | ADMIN | Update user |
| PUT | `/api/users/{userId}/change-password` | Yes | - | Change password |
| POST | `/api/users/{userId}/roles/{roleId}` | Yes | ADMIN | Assign role |
| DELETE | `/api/users/{userId}/roles/{roleId}` | Yes | ADMIN | Remove role |

### Role Management
| Method | Endpoint | Auth | Role | Purpose |
|--------|----------|------|------|---------|
| GET | `/api/roles` | No | - | List all roles |
| GET | `/api/roles/{roleId}` | No | - | Get role details |
| POST | `/api/roles` | Yes | ADMIN | Create role |
| PUT | `/api/roles/{roleId}` | Yes | ADMIN | Update role |

### Permission Endpoints
| Method | Endpoint | Auth | Purpose |
|--------|----------|------|---------|
| GET | `/api/permission/user/{userId}` | Yes | Get all user permissions |
| GET | `/api/permission/check/{userId}/{objectId}/{permission}` | Yes | Check specific permission |

---

## 🔐 Default Test Accounts

```
╔─────────┬────────────┬─────────────────┬─────────────────────╗
║ UserId  │ Password   │ Role            │ Email               ║
╠─────────┼────────────┼─────────────────┼─────────────────────╣
║ ADMIN   │ Admin@123  │ ADMINISTRATOR   │ admin@allvision.com ║
║ SALES001│ Sales@123  │ SALESMANAGER    │ john@allvision.com  ║
║ SALES002│ Sales@456  │ SALESPERSON     │ jane@allvision.com  ║
║ PURCH001│ Purchase@123│ PURCHASEMANAGER│ mike@allvision.com  ║
║ INV001  │ Inventory@123│ INVENTORYMANAGER│ sarah@allvision.com║
║ FIN001  │ Finance@123│ ACCOUNTANT      │ robert@allvision.com║
╚─────────┴────────────┴─────────────────┴─────────────────────╝
```

---

## 📊 11 Standard ERP Roles

| Role | Permissions | Use Case |
|------|-------------|----------|
| **ADMINISTRATOR** | All modules, full CRUD | System admin |
| **SALESMANAGER** | Sales, approve orders | Sales management |
| **SALESPERSON** | Create orders only | Order entry |
| **PURCHASEMANAGER** | Purchase, approve | Procurement |
| **PURCHASEUSER** | Create PO only | PO entry |
| **INVENTORYMANAGER** | Inventory mgmt | Warehouse |
| **ACCOUNTANT** | Financial records | Accounting |
| **FINANCIALMANAGER** | Approve financials | Finance mgmt |
| **FIXEDASSETMANAGER** | Fixed assets | Asset tracking |
| **HRMANAGER** | HR operations | HR dept |
| **VIEWER** | Read-only reports | Reporting only |

---

## 🗂️ Database Tables

```
SystemUsers
├─ Id, UserId (PK), UserName
├─ UserPassword (BCrypt hashed)
├─ EMailAddress, Blocked, MustChangePassword
├─ Approval limits (Sales, Purchase, Request)
├─ Posting periods (from/to dates)
└─ Audit: CreatedBy, CreatedTime, LastModifiedBy, LastModifiedTime

SystemRoles
├─ Id, RoleId (PK), Descriptions
├─ Relations: UserRoles, Permissions, Menus
└─ Audit fields

SystemUserRoles (Many-to-Many)
├─ Id, UserId, RoleId
└─ Unique index on (UserId, RoleId)

SystemObjects
├─ Id, ObjectId (PK), ObjectType
├─ ObjectDesc, ObjectIcon, ObjectSystemName
├─ UrlObjectName
└─ Relations: Permissions

SystemPermissions
├─ Id, RoleId, ObjectId
├─ ReadData, InsertData, ModifyData, DeleteData
├─ ExecuteData, ValueData
└─ Unique index on (RoleId, ObjectId)

SystemUserMenus
├─ Id, RoleId, ParentId, ChildId
├─ SeqNo (sequence number)
└─ Relations: Role
```

---

## 🔑 JWT Token Structure

```json
{
  "header": {
	"alg": "HS256",
	"typ": "JWT"
  },
  "payload": {
	"nameid": "1",
	"unique_name": "ADMIN",
	"UserName": "System Administrator",
	"email": "admin@allvision.com",
	"role": ["ADMINISTRATOR"],
	"exp": 1699999999,
	"iss": "AllVisionApi",
	"aud": "AllVisionClient"
  },
  "signature": "..."
}
```

**Default Expiration**: 24 hours

---

## 🛡️ Security Features

✅ **JWT Authentication**
- Token-based, stateless
- 24-hour expiration (configurable)
- HMAC SHA-256 signing

✅ **Password Security**
- BCrypt hashing (salt rounds: 12)
- Never stored in plain text
- Hash verified on login

✅ **Authorization**
- Role-based access control
- Object-level permissions
- Action-level permissions (READ, INSERT, MODIFY, DELETE, EXECUTE)

✅ **Audit Trail**
- CreatedBy, CreatedTime tracked
- LastModifiedBy, LastModifiedTime tracked
- All changes logged

✅ **User Status Management**
- Account blocking
- Posting period control
- Password change requirement
- Account expiration dates

---

## 📝 Common Tasks

### Create New User
```bash
POST /api/users
Authorization: Bearer <admin_token>
Content-Type: application/json

{
  "userId": "NEW001",
  "userName": "New User",
  "userPassword": "NewPass@123",
  "eMailAddress": "new@example.com",
  "allowPostingFrom": "2024-01-01",
  "allowPostingTo": "2025-12-31"
}
```

### Assign Role to User
```bash
POST /api/users/{userId}/roles/{roleId}
Authorization: Bearer <admin_token>
```

### Check User Permissions
```bash
GET /api/permission/user/{userId}
Authorization: Bearer <admin_token>
```

### Verify Specific Permission
```bash
GET /api/permission/check/{userId}/{objectId}/{permission}
Authorization: Bearer <admin_token>

# Example:
# /api/permission/check/SALES001/SALES/READ
# Returns: true or false
```

### Change User Password
```bash
PUT /api/users/{userId}/change-password
Authorization: Bearer <user_token>
Content-Type: application/json

{
  "oldPassword": "CurrentPass@123",
  "newPassword": "NewPass@456"
}
```

---

## 🔧 Configuration Files

### appsettings.json
```json
{
  "ConnectionStrings": {
	"DefaultConnection": "Server=...;Database=AllVisionDb;..."
  },
  "JwtSettings": {
	"SecretKey": "your-secret-key-32-chars-minimum",
	"Issuer": "AllVisionApi",
	"Audience": "AllVisionClient",
	"ExpirationHours": "24"
  }
}
```

### Critical Configuration Items
- **SecretKey**: Change this before production! (32+ chars)
- **ConnectionString**: Point to correct database
- **ExpirationHours**: JWT expiration time
- **Issuer/Audience**: Must match client configuration

---

## ⚠️ Common Issues & Solutions

| Issue | Solution |
|-------|----------|
| Cannot connect to DB | Check connection string, SQL Server running |
| Login fails | Verify user exists, password correct, user not blocked |
| Token rejected | Check token format, expiration, secret key match |
| Permission denied | Verify user role assigned, role has permission |
| Migration fails | Reset DB: `dotnet ef database update 0` |
| Port already in use | Change port in launchSettings.json |
| JWT invalid claim | Check token hasn't been modified |

---

## 🚀 Integration with MAUI

### Step 1: Add ApiClient Service
```csharp
builder.Services.AddSingleton<IApiClient, ApiClient>();
builder.Services.AddSingleton<IAuthService, AuthService>();
```

### Step 2: Inject into ViewModel
```csharp
public LoginViewModel(IAuthService authService)
{
	_authService = authService;
}
```

### Step 3: Call Login
```csharp
var success = await _authService.LoginAsync(userId, password);
if (success)
	await Shell.Current.GoToAsync("home");
```

### Step 4: Check Permissions
```csharp
var canRead = await _authService.HasPermissionAsync("SALES", "READ");
if (canRead)
	// Show sales data
```

---

## 📞 Support & Resources

| Resource | Location |
|----------|----------|
| **API Documentation** | /api/docs (Swagger) |
| **README** | AllVision.Api/README.md |
| **Testing Guide** | AllVision.Api/TESTING_GUIDE.md |
| **Deployment** | AllVision.Api/DEPLOYMENT_CHECKLIST.md |
| **Integration Code** | AllVision.Api/MAUI_INTEGRATION_EXAMPLE.cs |

---

## 📊 Performance Guidelines

| Operation | Expected Time | Threshold |
|-----------|---------------|-----------|
| Login | < 500ms | 1000ms |
| Get user | < 100ms | 300ms |
| List users | < 200ms | 500ms |
| Get permissions | < 200ms | 500ms |
| Create user | < 300ms | 1000ms |

---

## 🔄 Database Maintenance

### Backup
```bash
# SQL Server backup command
BACKUP DATABASE AllVisionDb TO DISK='C:\Backups\AllVisionDb.bak';
```

### Restore
```bash
# SQL Server restore command
RESTORE DATABASE AllVisionDb FROM DISK='C:\Backups\AllVisionDb.bak';
```

### Add Migration
```bash
dotnet ef migrations add MigrationName -p AllVision.Api
dotnet ef database update -p AllVision.Api
```

---

## 🎓 Learning Resources

1. Start with TESTING_GUIDE.md for API examples
2. Use Swagger UI to explore endpoints
3. Review MAUI_INTEGRATION_EXAMPLE.cs for client code
4. Check seed data for real examples
5. Read documentation inline in code

---

## 📋 Checklist Before Production

- [ ] Update JWT secret key
- [ ] Configure CORS properly (not AllowAll)
- [ ] Enable HTTPS
- [ ] Configure logging
- [ ] Set up backups
- [ ] Test backup/restore
- [ ] Load test API
- [ ] Security audit
- [ ] Update documentation
- [ ] Create runbook
- [ ] Notify team
- [ ] Schedule maintenance window

---

**Version**: 1.0
**Last Updated**: 2024
**Status**: Ready for Development ✅
