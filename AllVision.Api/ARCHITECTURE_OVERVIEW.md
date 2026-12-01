# 🏗️ AllVision API - Architecture & Structure Overview

## Project Architecture Diagram

```
┌─────────────────────────────────────────────────────────────────┐
│                     AllVision MAUI Frontend                      │
│                  (AllVision.Mobile Project)                      │
└──────────────────────────┬──────────────────────────────────────┘
						   │
						   │ HTTP/HTTPS Requests
						   │ (JWT Tokens)
						   ▼
┌─────────────────────────────────────────────────────────────────┐
│                     AllVision API Backend                        │
│                 (AllVision.Api - This Project)                   │
│                                                                   │
│  ┌────────────────────────────────────────────────────────────┐ │
│  │                    API Controllers                         │ │
│  │  ┌──────────────┬────────────┬──────────┬──────────────┐ │ │
│  │  │AuthController│UsersControl│RolesCtrl│PermissionCtrl│ │ │
│  │  └──────────────┴────────────┴──────────┴──────────────┘ │ │
│  └────────────────────────────────────────────────────────────┘ │
│                           ▲                                      │
│                           │                                      │
│  ┌────────────────────────▼────────────────────────────────────┐ │
│  │                    Services Layer                           │ │
│  │  ┌──────────────────────┬──────────────────────────────┐  │ │
│  │  │AuthenticationService │AuthorizationService         │  │ │
│  │  │ • Login              │ • Permission Checking       │  │ │
│  │  │ • JWT Generation     │ • User Permissions          │  │ │
│  │  │ • Password Hashing   │ • Role Validation           │  │ │
│  │  └──────────────────────┴──────────────────────────────┘  │ │
│  └────────────────────────────────────────────────────────────┘ │
│                           ▲                                      │
│                           │                                      │
│  ┌────────────────────────▼────────────────────────────────────┐ │
│  │               Data Access Layer (EF Core)                   │ │
│  │  ┌────────────────────────────────────────────────────────┐ │ │
│  │  │            AllVisionDbContext                          │ │ │
│  │  │  DbSet<SystemUser>          DbSet<SystemRoles>        │ │ │
│  │  │  DbSet<SystemPermission>    DbSet<SystemObject>       │ │ │
│  │  │  DbSet<SystemUserRoles>     DbSet<SystemUserMenu>     │ │ │
│  │  └────────────────────────────────────────────────────────┘ │ │
│  └────────────────────────────────────────────────────────────┘ │
│                           ▲                                      │
│                           │                                      │
└───────────────────────────┼──────────────────────────────────────┘
						   │
					SQL Server Database
						   │
		┌────────────────────────────────────────┐
		│      AllVisionDb (SQL Database)        │
		│  ┌──────────────────────────────────┐ │
		│  │ Tables:                          │ │
		│  │ • SystemUsers (6 seed users)     │ │
		│  │ • SystemRoles (11 roles)         │ │
		│  │ • SystemPermissions (50+ perms)  │ │
		│  │ • SystemObjects (10 modules)     │ │
		│  │ • SystemUserRoles (many-to-many) │ │
		│  │ • SystemUserMenus (menus)        │ │
		│  └──────────────────────────────────┘ │
		└────────────────────────────────────────┘
```

---

## Request Flow Diagram

```
Client Request
	 │
	 ▼
┌─────────────────────────────────┐
│   API Controller                │
│  (AuthController, Users, etc)   │
└──────────────┬──────────────────┘
			   │
		 Authorize?
		/            \
	  No              Yes
	 │                │
	 ▼                ▼
 401 Unauthorized  ┌──────────────────────┐
				   │ Service Method       │
				   │ (Authenticate /      │
				   │  Authorize)          │
				   └──────────┬───────────┘
							  │
					 Permission Check
						/         \
					  No          Yes
					 │            │
					 ▼            ▼
				 403 Forbidden  ┌──────────────────┐
								│ DbContext        │
								│ Query/Modify     │
								│ Database         │
								└────────┬─────────┘
										 │
										 ▼
									SQL Server
										 │
										 ▼
									Database Response
										 │
										 ▼
									┌──────────────────┐
									│ Format Response  │
									│ (DTO)            │
									└────────┬─────────┘
											 │
											 ▼
										Return to Client
										(200, 400, 401, 403, 500)
```

---

## Authentication Flow

```
Login Request
(UserId + Password)
│
▼
┌─────────────────────────────┐
│ AuthController.Login()      │
└──────────────┬──────────────┘
			   │
			   ▼
┌─────────────────────────────────┐
│ AuthenticationService.LoginAsync│
│ 1. Validate input               │
│ 2. Find user in DB              │
│ 3. Check if blocked             │
│ 4. Check posting period         │
└──────────────┬──────────────────┘
			   │
			   ▼
		 Verify Password
	   (BCrypt.Verify)
		/            \
	  No              Yes
	 │                │
	 ▼                ▼
 401 Failed      ┌──────────────────────┐
				 │ Get User Roles       │
				 │ from Database        │
				 └──────────┬───────────┘
							│
							▼
				 ┌──────────────────────┐
				 │ Get User Permissions │
				 │ from Database        │
				 └──────────┬───────────┘
							│
							▼
				 ┌──────────────────────┐
				 │ Generate JWT Token   │
				 │ with Claims          │
				 │ (Roles, User ID)     │
				 └──────────┬───────────┘
							│
							▼
				 Return 200 with Token
				 and User Information
```

---

## Permission Checking Flow

```
API Request with JWT Token
	   │
	   ▼
┌────────────────────────────┐
│ Authentication Middleware  │
│ Validate JWT Token         │
│ Extract Claims             │
└──────────────┬─────────────┘
			   │
		 Valid?
		/       \
	  No        Yes
	 │          │
	 ▼          ▼
 401        ┌──────────────────────┐
			│ Authorization Filter │
			│ [Authorize]          │
			│ [Authorize(Roles)]   │
			└──────────┬───────────┘
					   │
				   Allowed?
				   /       \
				 No        Yes
				│          │
				▼          ▼
			403        Execute Action
			Forbidden
						   │
						   ▼
				  ┌──────────────────┐
				  │ Check Permissions │
				  │ for Object/Action │
				  │ (via Service)     │
				  └────────┬──────────┘
						   │
					  Allowed?
					  /        \
					No         Yes
				   │           │
				   ▼           ▼
			   Throw Exc   Return Data
			   (403)       (200)
```

---

## Database Schema Diagram

```
┌──────────────────────────┐
│    SystemUser            │
├──────────────────────────┤
│ Id (PK)                  │
│ UserId (UK)              │◄─────────┐
│ UserName                 │          │
│ UserPassword (BCrypt)    │          │
│ EMailAddress             │          │
│ AllowPostingFrom         │          │
│ AllowPostingTo           │          │
│ Blocked (0/1)            │          │
│ MustChangePassword       │          │
│ ApprovalLimits...        │          │
│ RowStatus                │          │
│ CreatedBy/Time           │          │
│ LastModifiedBy/Time      │          │
└──────────────────────────┘          │
		 │                             │
		 │ 1:M                         │
		 ▼                             │
┌──────────────────────────┐          │
│  SystemUserRoles         │          │
├──────────────────────────┤          │
│ Id (PK)                  │          │
│ UserId (FK) ───────────────────────┘
│ RoleId (FK) ─────────────────┐
│ RowStatus                 │   │
│ CreatedBy/Time            │   │
└──────────────────────────┘   │
							   │
							   │
			  ┌────────────────┘
			  │
			  ▼
   ┌──────────────────────────┐
   │   SystemRoles            │
   ├──────────────────────────┤
   │ Id (PK)                  │
   │ RoleId (UK)              │
   │ Descriptions             │
   │ RowStatus                │
   │ CreatedBy/Time           │
   │ LastModifiedBy/Time      │
   └──────────────────────────┘
			│
	  1:M   │
	  ┌─────┴──────┬──────────┐
	  │            │          │
	  ▼            ▼          ▼
   Permissions  UserMenus  (M:M)
	  │            │
	  ▼            ▼
┌──────────────────────────────────┐
│   SystemPermission               │
├──────────────────────────────────┤
│ Id (PK)                          │
│ RoleId (FK) ─────────────────────┐
│ ObjectId (FK) ─────────────────┐ │
│ ReadData (0/1)                  │ │
│ InsertData (0/1)                │ │
│ ModifyData (0/1)                │ │
│ DeleteData (0/1)                │ │
│ ExecuteData (0/1)               │ │
│ ValueData (0/1)                 │ │
│ RowStatus                       │ │
│ CreatedBy/Time                  │ │
└──────────────────────────────────┘ │
									 │
					  ┌──────────────┘
					  │
					  ▼
		 ┌──────────────────────────┐
		 │   SystemObject           │
		 ├──────────────────────────┤
		 │ Id (PK)                  │
		 │ ObjectId (UK)            │
		 │ ObjectType               │
		 │ ObjectDesc               │
		 │ ObjectIcon               │
		 │ ObjectSystemName         │
		 │ UrlObjectName            │
		 │ RowStatus                │
		 │ CreatedBy/Time           │
		 │ LastModifiedBy/Time      │
		 └──────────────────────────┘
```

---

## File Structure

```
AllVision.Api/
│
├── Controllers/
│   ├── AuthController.cs          [Login endpoint, user info]
│   ├── UsersController.cs         [User CRUD, role assignment]
│   ├── RolesController.cs         [Role CRUD]
│   └── PermissionController.cs    [Permission checks]
│
├── Models/
│   ├── BaseEntity.cs              [Base class with audit fields]
│   ├── SystemUser.cs              [User entity]
│   ├── SystemRoles.cs             [Role entity]
│   ├── SystemUserRoles.cs         [User-Role mapping]
│   ├── SystemObject.cs            [Module/feature entity]
│   ├── SystemPermission.cs        [Permission entity]
│   ├── SystemUserMenu.cs          [Menu entity]
│   └── DTOs/
│       └── AuthDtos.cs            [DTO classes]
│
├── Data/
│   ├── AllVisionDbContext.cs      [EF Core DbContext]
│   └── SeedData.cs                [Initial data seeding]
│
├── Services/
│   ├── AuthenticationService.cs   [Login, JWT generation]
│   └── AuthorizationService.cs    [Permission checking]
│
├── Program.cs                     [App configuration]
├── appsettings.json               [Configuration]
├── appsettings.Development.json   [Dev configuration]
├── AllVision.Api.csproj          [Project file]
│
└── Documentation/
	├── README.md                  [Complete documentation]
	├── QUICK_REFERENCE.md         [Quick start guide]
	├── TESTING_GUIDE.md           [Testing procedures]
	├── DEPLOYMENT_CHECKLIST.md    [Deployment guide]
	├── PROJECT_SUMMARY.md         [Project overview]
	├── COMPLETION_SUMMARY.md      [Completion details]
	├── MAUI_INTEGRATION_EXAMPLE.cs [Integration code]
	├── MIGRATIONS.txt             [Migration commands]
	└── This file                  [Architecture overview]
```

---

## Component Interaction Diagram

```
┌─────────────────────────────────────────────────────────┐
│                   HttpClient/Web Browser                 │
│                   (MAUI or Postman)                      │
└──────────────────────┬──────────────────────────────────┘
					   │
		┌──────────────┴──────────────┐
		│  HTTP Request               │  HTTP Response
		▼                             ▼
	 ┌────────────────────────────────────────────────┐
	 │              ASP.NET Core App                  │
	 │  ┌──────────────────────────────────────────┐ │
	 │  │  Routing & Middleware                    │ │
	 │  │  • Authentication                        │ │
	 │  │  • Authorization                         │ │
	 │  │  • Logging                               │ │
	 │  └──────────────────────────────────────────┘ │
	 │                      ▲                         │
	 │                      │                         │
	 │  ┌───────────────────▼──────────────────────┐ │
	 │  │          Controllers                      │ │
	 │  │  • Parse requests                        │ │
	 │  │  • Validate inputs                       │ │
	 │  │  • Call services                         │ │
	 │  │  • Return responses                      │ │
	 │  └───────────────────┬──────────────────────┘ │
	 │                      │                         │
	 │  ┌───────────────────▼──────────────────────┐ │
	 │  │          Services                        │ │
	 │  │  • Authentication (login, tokens)        │ │
	 │  │  • Authorization (permissions)           │ │
	 │  │  • Business logic                        │ │
	 │  └───────────────────┬──────────────────────┘ │
	 │                      │                         │
	 │  ┌───────────────────▼──────────────────────┐ │
	 │  │        Entity Framework                   │ │
	 │  │  • DbContext                             │ │
	 │  │  • DbSets                                │ │
	 │  │  • Query translation                     │ │
	 │  │  • Change tracking                       │ │
	 │  └───────────────────┬──────────────────────┘ │
	 │                      │                         │
	 └──────────────────────┼─────────────────────────┘
						   │
					SQL Queries
						   │
		┌──────────────────┴──────────────────┐
		│  Database Commands               │
		▼                                    ▼
   ┌─────────────────────────────────────────────┐
   │     SQL Server 2019+ Database               │
   │                                             │
   │  Tables:                                    │
   │  • SystemUsers (Rows: 6)                   │
   │  • SystemRoles (Rows: 11)                  │
   │  • SystemPermissions (Rows: 50+)           │
   │  • SystemObjects (Rows: 10)                │
   │  • SystemUserRoles (Rows: 6+)              │
   │  • SystemUserMenus (Rows: N)               │
   │                                             │
   │  Indexes:                                   │
   │  • Primary Keys                             │
   │  • Foreign Keys                             │
   │  • Unique Constraints                       │
   └─────────────────────────────────────────────┘
```

---

## Dependency Injection Container

```
MauiApp.CreateBuilder()
		.UseMauiApp<App>()

Configuration
		↓
╔════════════════════════════════════════╗
║   Service Registration (Program.cs)    ║
╠════════════════════════════════════════╣
║                                        ║
║  Singleton Services:                   ║
║  ├─ AllVisionDbContext                 ║
║  ├─ IAuthenticationService             ║
║  └─ IAuthorizationService              ║
║                                        ║
║  Framework Services:                   ║
║  ├─ Authentication (JWT)               ║
║  ├─ Authorization (Policy)             ║
║  ├─ CORS                               ║
║  ├─ Logging                            ║
║  └─ Configuration                      ║
║                                        ║
╚════════════════════════════════════════╝
		↓
   Injected into:
   • Controllers
   • Services
   • MAUI ViewModels
```

---

## Security Layers

```
┌─────────────────────────────────────────┐
│         Layer 1: Transport               │
│         HTTPS/TLS Encryption             │
└──────────────────┬──────────────────────┘
				   │
┌──────────────────▼──────────────────────┐
│      Layer 2: Authentication            │
│      JWT Bearer Token Validation         │
│      Token Claims Verification          │
└──────────────────┬──────────────────────┘
				   │
┌──────────────────▼──────────────────────┐
│      Layer 3: Authorization             │
│      [Authorize] Attribute              │
│      [Authorize(Roles="ADMIN")] Check   │
└──────────────────┬──────────────────────┘
				   │
┌──────────────────▼──────────────────────┐
│   Layer 4: Permission Checking          │
│   Fine-grained object+action checks     │
│   Via AuthorizationService              │
└──────────────────┬──────────────────────┘
				   │
┌──────────────────▼──────────────────────┐
│    Layer 5: Data Access                 │
│    Entity Framework Core                │
│    Parameterized Queries                │
│    SQL Injection Prevention             │
└─────────────────────────────────────────┘
```

---

## Configuration & Environment

```
┌─────────────────────────────────────────┐
│      appsettings.json                   │
│  (Shared Configuration)                 │
├─────────────────────────────────────────┤
│ • JWT Settings                          │
│ • Connection Strings                    │
│ • Logging                               │
│ • CORS                                  │
└─────────────────────────────────────────┘
			▲         ▲
			│         │
	  Development  Production
			│         │
			▼         ▼
┌───────────────────────────────────────┐
│ appsettings.Development.json  |  Env │
│ (Overrides for Dev)           Vars   │
└───────────────────────────────────────┘
			▼
	   Runtime Configuration
			▼
	   ApplicationBuilder
			▼
	   Running Application
```

---

## Token Lifecycle

```
1. User Provides Credentials
		│
		▼
   Login Endpoint
		│
		▼
   Validate & Hash Check
		│
		▼
   Generate JWT Token
   ├─ Header: {alg: HS256, typ: JWT}
   ├─ Payload: {claims, exp, iss, aud}
   └─ Signature: HMAC(secret, header.payload)
		│
		▼
   Send to Client
		│
		▼
   Client Stores Token
   (Secure Storage in MAUI)
		│
		▼
   Client Includes in Headers
   Authorization: Bearer <token>
		│
		▼
   Server Validates Token
   ├─ Signature verification
   ├─ Expiration check
   ├─ Claims validation
   └─ Role extraction
		│
		▼
   Process Request
   ├─ Authentication OK
   ├─ Authorization OK
   └─ Execute action
		│
		▼
   Return Response
		│
		▼
   Client Processes
		│
		▼
   Token Expires After 24 Hours
   └─ User must login again
```

---

## Scaling Considerations

```
Current: Single Instance
		│
		├─ API Server (1)
		├─ Database (1)
		└─ Perfect for: Development & small deployments

Future: Load Balanced
		│
		├─ API Server 1
		├─ API Server 2
		├─ API Server 3 (N instances)
		├─ Load Balancer
		├─ Database (Replicated)
		└─ Cache (Redis for permissions)

Monitoring & Logging
		│
		├─ Application Insights
		├─ Log Analytics
		├─ Performance Counters
		└─ Security Events
```

---

This architecture is designed to be:
- **Scalable** - Easy to add more API instances
- **Maintainable** - Clear separation of concerns
- **Secure** - Multiple security layers
- **Performant** - Optimized for common operations
- **Extensible** - Easy to add new features

---

**Last Updated**: 2024
**Architecture Version**: 1.0
**Status**: Production Ready ✅
