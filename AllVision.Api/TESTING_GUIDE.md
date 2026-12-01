# AllVision API - Testing Guide

## Quick Start Testing

### 1. Login with ADMIN Account
```bash
POST /api/auth/login
Content-Type: application/json

{
  "userId": "ADMIN",
  "password": "Admin@123"
}
```

**Response:**
```json
{
  "success": true,
  "message": "Login successful",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiIxIiwibmFtZSI6IkFETUlOIiwiYWRtaW4iOnRydWUsImlhdCI6MTUxNjIzOTAyMn0.SflKxwRJSMeKKF2QT4fwpMeJf36POk6yJV_adQssw5c",
  "user": {
	"id": 1,
	"userId": "ADMIN",
	"userName": "System Administrator",
	"eMailAddress": "admin@allvision.com",
	"roles": ["ADMINISTRATOR"],
	"permissions": [
	  {
		"objectId": "SALES",
		"objectDesc": "Sales Management",
		"canRead": true,
		"canInsert": true,
		"canModify": true,
		"canDelete": true,
		"canExecute": true
	  },
	  // ... more permissions
	]
  }
}
```

### 2. Use Token in Requests
Add the token to the Authorization header:
```
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

### 3. Test Different User Roles

#### Sales Manager
```bash
POST /api/auth/login
{
  "userId": "SALES001",
  "password": "Sales@123"
}
```
Permissions: Sales module full access, Invoices read/write, Inventory read-only

#### Purchase Manager
```bash
POST /api/auth/login
{
  "userId": "PURCH001",
  "password": "Purchase@123"
}
```
Permissions: Purchase module full access, Inventory write

#### Inventory Manager
```bash
POST /api/auth/login
{
  "userId": "INV001",
  "password": "Inventory@123"
}
```
Permissions: Inventory full access, Sales/Purchase read-only

## Postman Collection Template

```json
{
  "info": {
	"name": "AllVision API",
	"schema": "https://schema.getpostman.com/json/collection/v2.1.0/collection.json"
  },
  "item": [
	{
	  "name": "Authentication",
	  "item": [
		{
		  "name": "Login",
		  "request": {
			"method": "POST",
			"header": [
			  {
				"key": "Content-Type",
				"value": "application/json"
			  }
			],
			"body": {
			  "mode": "raw",
			  "raw": "{\"userId\":\"ADMIN\",\"password\":\"Admin@123\"}"
			},
			"url": {
			  "raw": "{{baseUrl}}/api/auth/login",
			  "host": ["{{baseUrl}}"],
			  "path": ["api", "auth", "login"]
			}
		  }
		},
		{
		  "name": "Get User Info",
		  "request": {
			"method": "GET",
			"header": [
			  {
				"key": "Authorization",
				"value": "Bearer {{token}}"
			  }
			],
			"url": {
			  "raw": "{{baseUrl}}/api/auth/user/ADMIN",
			  "host": ["{{baseUrl}}"],
			  "path": ["api", "auth", "user", "ADMIN"]
			}
		  }
		}
	  ]
	},
	{
	  "name": "Users",
	  "item": [
		{
		  "name": "Get All Users",
		  "request": {
			"method": "GET",
			"header": [
			  {
				"key": "Authorization",
				"value": "Bearer {{token}}"
			  }
			],
			"url": {
			  "raw": "{{baseUrl}}/api/users",
			  "host": ["{{baseUrl}}"],
			  "path": ["api", "users"]
			}
		  }
		},
		{
		  "name": "Get User By ID",
		  "request": {
			"method": "GET",
			"header": [
			  {
				"key": "Authorization",
				"value": "Bearer {{token}}"
			  }
			],
			"url": {
			  "raw": "{{baseUrl}}/api/users/SALES001",
			  "host": ["{{baseUrl}}"],
			  "path": ["api", "users", "SALES001"]
			}
		  }
		},
		{
		  "name": "Create User",
		  "request": {
			"method": "POST",
			"header": [
			  {
				"key": "Authorization",
				"value": "Bearer {{token}}"
			  },
			  {
				"key": "Content-Type",
				"value": "application/json"
			  }
			],
			"body": {
			  "mode": "raw",
			  "raw": "{\"userId\":\"NEW001\",\"userName\":\"New User\",\"userPassword\":\"Pass@123\",\"eMailAddress\":\"new@example.com\"}"
			},
			"url": {
			  "raw": "{{baseUrl}}/api/users",
			  "host": ["{{baseUrl}}"],
			  "path": ["api", "users"]
			}
		  }
		},
		{
		  "name": "Change Password",
		  "request": {
			"method": "PUT",
			"header": [
			  {
				"key": "Authorization",
				"value": "Bearer {{token}}"
			  },
			  {
				"key": "Content-Type",
				"value": "application/json"
			  }
			],
			"body": {
			  "mode": "raw",
			  "raw": "{\"oldPassword\":\"Admin@123\",\"newPassword\":\"NewPass@456\"}"
			},
			"url": {
			  "raw": "{{baseUrl}}/api/users/ADMIN/change-password",
			  "host": ["{{baseUrl}}"],
			  "path": ["api", "users", "ADMIN", "change-password"]
			}
		  }
		},
		{
		  "name": "Assign Role",
		  "request": {
			"method": "POST",
			"header": [
			  {
				"key": "Authorization",
				"value": "Bearer {{token}}"
			  }
			],
			"url": {
			  "raw": "{{baseUrl}}/api/users/NEW001/roles/VIEWER",
			  "host": ["{{baseUrl}}"],
			  "path": ["api", "users", "NEW001", "roles", "VIEWER"]
			}
		  }
		},
		{
		  "name": "Remove Role",
		  "request": {
			"method": "DELETE",
			"header": [
			  {
				"key": "Authorization",
				"value": "Bearer {{token}}"
			  }
			],
			"url": {
			  "raw": "{{baseUrl}}/api/users/NEW001/roles/VIEWER",
			  "host": ["{{baseUrl}}"],
			  "path": ["api", "users", "NEW001", "roles", "VIEWER"]
			}
		  }
		}
	  ]
	},
	{
	  "name": "Roles",
	  "item": [
		{
		  "name": "Get All Roles",
		  "request": {
			"method": "GET",
			"url": {
			  "raw": "{{baseUrl}}/api/roles",
			  "host": ["{{baseUrl}}"],
			  "path": ["api", "roles"]
			}
		  }
		},
		{
		  "name": "Get Role",
		  "request": {
			"method": "GET",
			"url": {
			  "raw": "{{baseUrl}}/api/roles/ADMINISTRATOR",
			  "host": ["{{baseUrl}}"],
			  "path": ["api", "roles", "ADMINISTRATOR"]
			}
		  }
		}
	  ]
	},
	{
	  "name": "Permissions",
	  "item": [
		{
		  "name": "Get User Permissions",
		  "request": {
			"method": "GET",
			"header": [
			  {
				"key": "Authorization",
				"value": "Bearer {{token}}"
			  }
			],
			"url": {
			  "raw": "{{baseUrl}}/api/permission/user/ADMIN",
			  "host": ["{{baseUrl}}"],
			  "path": ["api", "permission", "user", "ADMIN"]
			}
		  }
		},
		{
		  "name": "Check Permission",
		  "request": {
			"method": "GET",
			"header": [
			  {
				"key": "Authorization",
				"value": "Bearer {{token}}"
			  }
			],
			"url": {
			  "raw": "{{baseUrl}}/api/permission/check/ADMIN/SALES/READ",
			  "host": ["{{baseUrl}}"],
			  "path": ["api", "permission", "check", "ADMIN", "SALES", "READ"]
			}
		  }
		}
	  ]
	}
  ],
  "variable": [
	{
	  "key": "baseUrl",
	  "value": "http://localhost:5000"
	},
	{
	  "key": "token",
	  "value": ""
	}
  ]
}
```

## Test Scenarios

### Scenario 1: Sales Manager Workflow
1. Login as SALES001 (Sales Manager)
2. Get user permissions
3. Check if can READ SALES module ✓
4. Check if can MODIFY SALESORDER ✓
5. Check if can DELETE INVOICE ✗

### Scenario 2: Permission Denied Test
1. Login as VIEWER
2. Try to access POST /api/users (should fail)
3. Try to access GET /api/roles ✓
4. Try to modify role (should fail)

### Scenario 3: User Management
1. Login as ADMIN
2. Create new user: TESTUSER
3. Assign role: SALESPERSON
4. Verify permissions match role
5. Change user password
6. Login with new credentials
7. Verify user has correct permissions

### Scenario 4: Password Validation
1. Try login with wrong password ✗
2. Try change password with wrong old password ✗
3. Try change password with correct old password ✓
4. Verify new password works

### Scenario 5: Account Blocking
1. Update user Blocked = 1
2. Try login ✗
3. Set Blocked = 0
4. Try login ✓

## Unit Test Examples

### Authentication Service Tests
```csharp
[TestClass]
public class AuthenticationServiceTests
{
	[TestMethod]
	public async Task LoginAsync_ValidCredentials_ReturnsToken()
	{
		// Arrange
		var request = new LoginRequest { UserId = "ADMIN", Password = "Admin@123" };

		// Act
		var result = await _authService.LoginAsync(request);

		// Assert
		Assert.IsTrue(result.Success);
		Assert.IsNotNull(result.Token);
	}

	[TestMethod]
	public async Task LoginAsync_InvalidPassword_ReturnsFail()
	{
		// Arrange
		var request = new LoginRequest { UserId = "ADMIN", Password = "WrongPassword" };

		// Act
		var result = await _authService.LoginAsync(request);

		// Assert
		Assert.IsFalse(result.Success);
		Assert.IsNull(result.Token);
	}
}
```

## Common Test Cases

| Test Case | Expected Result |
|-----------|-----------------|
| Valid credentials | Login successful, token returned |
| Invalid password | Login fails |
| Non-existent user | Login fails |
| Blocked user | Login fails |
| Expired posting period | Login fails |
| Admin creates user | User created successfully |
| Non-admin creates user | Access denied |
| Check admin read permission | Permission granted |
| Check viewer modify permission | Permission denied |
| Assign valid role | Role assigned |
| Assign duplicate role | Error returned |

## Performance Testing

### Load Testing Endpoints
```bash
# Using Apache Bench
ab -n 1000 -c 10 -H "Authorization: Bearer <token>" http://localhost:5000/api/users

# Using wrk
wrk -t4 -c100 -d30s -H "Authorization: Bearer <token>" http://localhost:5000/api/users
```

### Expected Response Times
- Login: < 500ms
- Get user: < 100ms
- Get permissions: < 200ms
- Create user: < 300ms

## Debugging Tips

1. **Enable Logging**: Check logs in console/debug output
2. **Check Token Validity**: Decode JWT at jwt.io
3. **Verify Roles**: Query SystemUserRoles table
4. **Check Permissions**: Query SystemPermission table
5. **Database Integrity**: Verify foreign keys are intact
