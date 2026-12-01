using AllVision.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AllVision.Api.Data;

public class SeedData
{
    public static void Initialize(AllVisionDbContext context)
    {
        // Check if data already exists
        if (context.SystemUsers.Any())
        {
            return;
        }

        // Seed System Objects (Modules/Features)
        var systemObjects = new List<SystemObject>
        {
            new SystemObject
            {
                ObjectId = "SALES",
                ObjectType = "Module",
                ObjectDesc = "Sales Management",
                ObjectIcon = "sales-icon",
                ObjectSystemName = "Sales",
                UrlObjectName = "api/sales",
                RowStatus = 0,
                CreatedBy = "SYSTEM",
                CreatedTime = DateTime.Now
            },
            new SystemObject
            {
                ObjectId = "PURCHASE",
                ObjectType = "Module",
                ObjectDesc = "Purchase Management",
                ObjectIcon = "purchase-icon",
                ObjectSystemName = "Purchase",
                UrlObjectName = "api/purchase",
                RowStatus = 0,
                CreatedBy = "SYSTEM",
                CreatedTime = DateTime.Now
            },
            new SystemObject
            {
                ObjectId = "INVENTORY",
                ObjectType = "Module",
                ObjectDesc = "Inventory Management",
                ObjectIcon = "inventory-icon",
                ObjectSystemName = "Inventory",
                UrlObjectName = "api/inventory",
                RowStatus = 0,
                CreatedBy = "SYSTEM",
                CreatedTime = DateTime.Now
            },
            new SystemObject
            {
                ObjectId = "FINANCE",
                ObjectType = "Module",
                ObjectDesc = "Financial Management",
                ObjectIcon = "finance-icon",
                ObjectSystemName = "Finance",
                UrlObjectName = "api/finance",
                RowStatus = 0,
                CreatedBy = "SYSTEM",
                CreatedTime = DateTime.Now
            },
            new SystemObject
            {
                ObjectId = "FIXEDASSET",
                ObjectType = "Module",
                ObjectDesc = "Fixed Assets Management",
                ObjectIcon = "asset-icon",
                ObjectSystemName = "FixedAsset",
                UrlObjectName = "api/fixedasset",
                RowStatus = 0,
                CreatedBy = "SYSTEM",
                CreatedTime = DateTime.Now
            },
            new SystemObject
            {
                ObjectId = "HR",
                ObjectType = "Module",
                ObjectDesc = "Human Resources",
                ObjectIcon = "hr-icon",
                ObjectSystemName = "HumanResource",
                UrlObjectName = "api/hr",
                RowStatus = 0,
                CreatedBy = "SYSTEM",
                CreatedTime = DateTime.Now
            },
            new SystemObject
            {
                ObjectId = "ADMINISTRATION",
                ObjectType = "Module",
                ObjectDesc = "System Administration",
                ObjectIcon = "admin-icon",
                ObjectSystemName = "Administration",
                UrlObjectName = "api/admin",
                RowStatus = 0,
                CreatedBy = "SYSTEM",
                CreatedTime = DateTime.Now
            },
            new SystemObject
            {
                ObjectId = "SALESORDER",
                ObjectType = "Document",
                ObjectDesc = "Sales Order",
                ObjectIcon = "document-icon",
                ObjectSystemName = "SalesOrder",
                UrlObjectName = "api/sales/orders",
                RowStatus = 0,
                CreatedBy = "SYSTEM",
                CreatedTime = DateTime.Now
            },
            new SystemObject
            {
                ObjectId = "INVOICE",
                ObjectType = "Document",
                ObjectDesc = "Sales Invoice",
                ObjectIcon = "document-icon",
                ObjectSystemName = "Invoice",
                UrlObjectName = "api/sales/invoices",
                RowStatus = 0,
                CreatedBy = "SYSTEM",
                CreatedTime = DateTime.Now
            },
            new SystemObject
            {
                ObjectId = "PURCHASEORDER",
                ObjectType = "Document",
                ObjectDesc = "Purchase Order",
                ObjectIcon = "document-icon",
                ObjectSystemName = "PurchaseOrder",
                UrlObjectName = "api/purchase/orders",
                RowStatus = 0,
                CreatedBy = "SYSTEM",
                CreatedTime = DateTime.Now
            }
        };

        context.SystemObjects.AddRange(systemObjects);
        context.SaveChanges();

        // Seed System Roles (ERP Standard Roles)
        var systemRoles = new List<SystemRoles>
        {
            new SystemRoles
            {
                RoleId = "ADMINISTRATOR",
                Descriptions = "System Administrator - Full system access",
                RowStatus = 0,
                CreatedBy = "SYSTEM",
                CreatedTime = DateTime.Now
            },
            new SystemRoles
            {
                RoleId = "SALESMANAGER",
                Descriptions = "Sales Manager - Manage sales operations and approvals",
                RowStatus = 0,
                CreatedBy = "SYSTEM",
                CreatedTime = DateTime.Now
            },
            new SystemRoles
            {
                RoleId = "SALESPERSON",
                Descriptions = "Sales Person - Create and manage sales orders",
                RowStatus = 0,
                CreatedBy = "SYSTEM",
                CreatedTime = DateTime.Now
            },
            new SystemRoles
            {
                RoleId = "PURCHASEMANAGER",
                Descriptions = "Purchase Manager - Manage purchase operations and approvals",
                RowStatus = 0,
                CreatedBy = "SYSTEM",
                CreatedTime = DateTime.Now
            },
            new SystemRoles
            {
                RoleId = "PURCHASEUSER",
                Descriptions = "Purchase User - Create and manage purchase orders",
                RowStatus = 0,
                CreatedBy = "SYSTEM",
                CreatedTime = DateTime.Now
            },
            new SystemRoles
            {
                RoleId = "INVENTORYMANAGER",
                Descriptions = "Inventory Manager - Manage inventory operations",
                RowStatus = 0,
                CreatedBy = "SYSTEM",
                CreatedTime = DateTime.Now
            },
            new SystemRoles
            {
                RoleId = "ACCOUNTANT",
                Descriptions = "Accountant - Manage financial records",
                RowStatus = 0,
                CreatedBy = "SYSTEM",
                CreatedTime = DateTime.Now
            },
            new SystemRoles
            {
                RoleId = "FINANCIALMANAGER",
                Descriptions = "Financial Manager - Manage financial operations and approvals",
                RowStatus = 0,
                CreatedBy = "SYSTEM",
                CreatedTime = DateTime.Now
            },
            new SystemRoles
            {
                RoleId = "FIXEDASSETMANAGER",
                Descriptions = "Fixed Asset Manager - Manage fixed assets",
                RowStatus = 0,
                CreatedBy = "SYSTEM",
                CreatedTime = DateTime.Now
            },
            new SystemRoles
            {
                RoleId = "HRMANAGER",
                Descriptions = "HR Manager - Manage human resources",
                RowStatus = 0,
                CreatedBy = "SYSTEM",
                CreatedTime = DateTime.Now
            },
            new SystemRoles
            {
                RoleId = "VIEWER",
                Descriptions = "Viewer - Read-only access to reports",
                RowStatus = 0,
                CreatedBy = "SYSTEM",
                CreatedTime = DateTime.Now
            }
        };

        context.SystemRoles.AddRange(systemRoles);
        context.SaveChanges();

        // Seed System Permissions
        var systemPermissions = new List<SystemPermission>();

        // Administrator has full access to all modules
        foreach (var obj in systemObjects)
        {
            systemPermissions.Add(new SystemPermission
            {
                RoleId = "ADMINISTRATOR",
                ObjectId = obj.ObjectId,
                ReadData = 1,
                InsertData = 1,
                ModifyData = 1,
                DeleteData = 1,
                ExecuteData = 1,
                ValueData = 1,
                RowStatus = 0,
                CreatedBy = "SYSTEM",
                CreatedTime = DateTime.Now
            });
        }

        // Sales Manager permissions
        systemPermissions.AddRange(new[]
        {
            new SystemPermission { RoleId = "SALESMANAGER", ObjectId = "SALES", ReadData = 1, InsertData = 1, ModifyData = 1, DeleteData = 0, ExecuteData = 1, ValueData = 1, RowStatus = 0, CreatedBy = "SYSTEM", CreatedTime = DateTime.Now },
            new SystemPermission { RoleId = "SALESMANAGER", ObjectId = "SALESORDER", ReadData = 1, InsertData = 1, ModifyData = 1, DeleteData = 0, ExecuteData = 1, ValueData = 1, RowStatus = 0, CreatedBy = "SYSTEM", CreatedTime = DateTime.Now },
            new SystemPermission { RoleId = "SALESMANAGER", ObjectId = "INVOICE", ReadData = 1, InsertData = 1, ModifyData = 1, DeleteData = 0, ExecuteData = 1, ValueData = 0, RowStatus = 0, CreatedBy = "SYSTEM", CreatedTime = DateTime.Now },
            new SystemPermission { RoleId = "SALESMANAGER", ObjectId = "INVENTORY", ReadData = 1, InsertData = 0, ModifyData = 0, DeleteData = 0, ExecuteData = 0, ValueData = 0, RowStatus = 0, CreatedBy = "SYSTEM", CreatedTime = DateTime.Now },
        });

        // Sales Person permissions
        systemPermissions.AddRange(new[]
        {
            new SystemPermission { RoleId = "SALESPERSON", ObjectId = "SALES", ReadData = 1, InsertData = 1, ModifyData = 1, DeleteData = 0, ExecuteData = 0, ValueData = 0, RowStatus = 0, CreatedBy = "SYSTEM", CreatedTime = DateTime.Now },
            new SystemPermission { RoleId = "SALESPERSON", ObjectId = "SALESORDER", ReadData = 1, InsertData = 1, ModifyData = 1, DeleteData = 0, ExecuteData = 0, ValueData = 0, RowStatus = 0, CreatedBy = "SYSTEM", CreatedTime = DateTime.Now },
            new SystemPermission { RoleId = "SALESPERSON", ObjectId = "INVOICE", ReadData = 1, InsertData = 0, ModifyData = 0, DeleteData = 0, ExecuteData = 0, ValueData = 0, RowStatus = 0, CreatedBy = "SYSTEM", CreatedTime = DateTime.Now },
            new SystemPermission { RoleId = "SALESPERSON", ObjectId = "INVENTORY", ReadData = 1, InsertData = 0, ModifyData = 0, DeleteData = 0, ExecuteData = 0, ValueData = 0, RowStatus = 0, CreatedBy = "SYSTEM", CreatedTime = DateTime.Now },
        });

        // Purchase Manager permissions
        systemPermissions.AddRange(new[]
        {
            new SystemPermission { RoleId = "PURCHASEMANAGER", ObjectId = "PURCHASE", ReadData = 1, InsertData = 1, ModifyData = 1, DeleteData = 0, ExecuteData = 1, ValueData = 1, RowStatus = 0, CreatedBy = "SYSTEM", CreatedTime = DateTime.Now },
            new SystemPermission { RoleId = "PURCHASEMANAGER", ObjectId = "PURCHASEORDER", ReadData = 1, InsertData = 1, ModifyData = 1, DeleteData = 0, ExecuteData = 1, ValueData = 1, RowStatus = 0, CreatedBy = "SYSTEM", CreatedTime = DateTime.Now },
            new SystemPermission { RoleId = "PURCHASEMANAGER", ObjectId = "INVENTORY", ReadData = 1, InsertData = 1, ModifyData = 1, DeleteData = 0, ExecuteData = 0, ValueData = 0, RowStatus = 0, CreatedBy = "SYSTEM", CreatedTime = DateTime.Now },
        });

        // Purchase User permissions
        systemPermissions.AddRange(new[]
        {
            new SystemPermission { RoleId = "PURCHASEUSER", ObjectId = "PURCHASE", ReadData = 1, InsertData = 1, ModifyData = 1, DeleteData = 0, ExecuteData = 0, ValueData = 0, RowStatus = 0, CreatedBy = "SYSTEM", CreatedTime = DateTime.Now },
            new SystemPermission { RoleId = "PURCHASEUSER", ObjectId = "PURCHASEORDER", ReadData = 1, InsertData = 1, ModifyData = 1, DeleteData = 0, ExecuteData = 0, ValueData = 0, RowStatus = 0, CreatedBy = "SYSTEM", CreatedTime = DateTime.Now },
            new SystemPermission { RoleId = "PURCHASEUSER", ObjectId = "INVENTORY", ReadData = 1, InsertData = 0, ModifyData = 0, DeleteData = 0, ExecuteData = 0, ValueData = 0, RowStatus = 0, CreatedBy = "SYSTEM", CreatedTime = DateTime.Now },
        });

        // Inventory Manager permissions
        systemPermissions.AddRange(new[]
        {
            new SystemPermission { RoleId = "INVENTORYMANAGER", ObjectId = "INVENTORY", ReadData = 1, InsertData = 1, ModifyData = 1, DeleteData = 0, ExecuteData = 1, ValueData = 1, RowStatus = 0, CreatedBy = "SYSTEM", CreatedTime = DateTime.Now },
            new SystemPermission { RoleId = "INVENTORYMANAGER", ObjectId = "SALES", ReadData = 1, InsertData = 0, ModifyData = 0, DeleteData = 0, ExecuteData = 0, ValueData = 0, RowStatus = 0, CreatedBy = "SYSTEM", CreatedTime = DateTime.Now },
            new SystemPermission { RoleId = "INVENTORYMANAGER", ObjectId = "PURCHASE", ReadData = 1, InsertData = 0, ModifyData = 0, DeleteData = 0, ExecuteData = 0, ValueData = 0, RowStatus = 0, CreatedBy = "SYSTEM", CreatedTime = DateTime.Now },
        });

        // Accountant permissions
        systemPermissions.AddRange(new[]
        {
            new SystemPermission { RoleId = "ACCOUNTANT", ObjectId = "FINANCE", ReadData = 1, InsertData = 1, ModifyData = 1, DeleteData = 0, ExecuteData = 0, ValueData = 0, RowStatus = 0, CreatedBy = "SYSTEM", CreatedTime = DateTime.Now },
            new SystemPermission { RoleId = "ACCOUNTANT", ObjectId = "INVOICE", ReadData = 1, InsertData = 0, ModifyData = 0, DeleteData = 0, ExecuteData = 0, ValueData = 0, RowStatus = 0, CreatedBy = "SYSTEM", CreatedTime = DateTime.Now },
        });

        // Financial Manager permissions
        systemPermissions.AddRange(new[]
        {
            new SystemPermission { RoleId = "FINANCIALMANAGER", ObjectId = "FINANCE", ReadData = 1, InsertData = 1, ModifyData = 1, DeleteData = 0, ExecuteData = 1, ValueData = 1, RowStatus = 0, CreatedBy = "SYSTEM", CreatedTime = DateTime.Now },
            new SystemPermission { RoleId = "FINANCIALMANAGER", ObjectId = "INVOICE", ReadData = 1, InsertData = 0, ModifyData = 0, DeleteData = 0, ExecuteData = 0, ValueData = 0, RowStatus = 0, CreatedBy = "SYSTEM", CreatedTime = DateTime.Now },
            new SystemPermission { RoleId = "FINANCIALMANAGER", ObjectId = "SALES", ReadData = 1, InsertData = 0, ModifyData = 0, DeleteData = 0, ExecuteData = 0, ValueData = 0, RowStatus = 0, CreatedBy = "SYSTEM", CreatedTime = DateTime.Now },
            new SystemPermission { RoleId = "FINANCIALMANAGER", ObjectId = "PURCHASE", ReadData = 1, InsertData = 0, ModifyData = 0, DeleteData = 0, ExecuteData = 0, ValueData = 0, RowStatus = 0, CreatedBy = "SYSTEM", CreatedTime = DateTime.Now },
        });

        // Fixed Asset Manager permissions
        systemPermissions.AddRange(new[]
        {
            new SystemPermission { RoleId = "FIXEDASSETMANAGER", ObjectId = "FIXEDASSET", ReadData = 1, InsertData = 1, ModifyData = 1, DeleteData = 0, ExecuteData = 1, ValueData = 1, RowStatus = 0, CreatedBy = "SYSTEM", CreatedTime = DateTime.Now },
            new SystemPermission { RoleId = "FIXEDASSETMANAGER", ObjectId = "FINANCE", ReadData = 1, InsertData = 0, ModifyData = 0, DeleteData = 0, ExecuteData = 0, ValueData = 0, RowStatus = 0, CreatedBy = "SYSTEM", CreatedTime = DateTime.Now },
        });

        // HR Manager permissions
        systemPermissions.AddRange(new[]
        {
            new SystemPermission { RoleId = "HRMANAGER", ObjectId = "HR", ReadData = 1, InsertData = 1, ModifyData = 1, DeleteData = 0, ExecuteData = 1, ValueData = 1, RowStatus = 0, CreatedBy = "SYSTEM", CreatedTime = DateTime.Now },
        });

        // Viewer permissions (read-only)
        systemPermissions.AddRange(new[]
        {
            new SystemPermission { RoleId = "VIEWER", ObjectId = "SALES", ReadData = 1, InsertData = 0, ModifyData = 0, DeleteData = 0, ExecuteData = 0, ValueData = 0, RowStatus = 0, CreatedBy = "SYSTEM", CreatedTime = DateTime.Now },
            new SystemPermission { RoleId = "VIEWER", ObjectId = "PURCHASE", ReadData = 1, InsertData = 0, ModifyData = 0, DeleteData = 0, ExecuteData = 0, ValueData = 0, RowStatus = 0, CreatedBy = "SYSTEM", CreatedTime = DateTime.Now },
            new SystemPermission { RoleId = "VIEWER", ObjectId = "INVENTORY", ReadData = 1, InsertData = 0, ModifyData = 0, DeleteData = 0, ExecuteData = 0, ValueData = 0, RowStatus = 0, CreatedBy = "SYSTEM", CreatedTime = DateTime.Now },
            new SystemPermission { RoleId = "VIEWER", ObjectId = "FINANCE", ReadData = 1, InsertData = 0, ModifyData = 0, DeleteData = 0, ExecuteData = 0, ValueData = 0, RowStatus = 0, CreatedBy = "SYSTEM", CreatedTime = DateTime.Now },
        });

        context.SystemPermissions.AddRange(systemPermissions);
        context.SaveChanges();

        // Seed System Users
        var systemUsers = new List<SystemUser>
        {
            new SystemUser
            {
                UserId = "ADMIN",
                UserName = "System Administrator",
                UserPassword = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                EMailAddress = "admin@allvision.com",
                AllowPostingFrom = DateTime.Now.AddYears(-1),
                AllowPostingTo = DateTime.Now.AddYears(1),
                RegisterTime = 0,
                Blocked = 0,
                MustChangePassword = 0,
                RowStatus = 0,
                CreatedBy = "SYSTEM",
                CreatedTime = DateTime.Now
            },
            new SystemUser
            {
                UserId = "SALES001",
                UserName = "John Sales Manager",
                UserPassword = BCrypt.Net.BCrypt.HashPassword("Sales@123"),
                EMailAddress = "john@allvision.com",
                AllowPostingFrom = DateTime.Now,
                AllowPostingTo = DateTime.Now.AddYears(1),
                RegisterTime = 0,
                SalesAmountApprovalLimit = 1000,
                UnlimitedSalesApproval = 0,
                Blocked = 0,
                MustChangePassword = 0,
                RowStatus = 0,
                CreatedBy = "SYSTEM",
                CreatedTime = DateTime.Now
            },
            new SystemUser
            {
                UserId = "SALES002",
                UserName = "Jane Sales Person",
                UserPassword = BCrypt.Net.BCrypt.HashPassword("Sales@456"),
                EMailAddress = "jane@allvision.com",
                AllowPostingFrom = DateTime.Now,
                AllowPostingTo = DateTime.Now.AddYears(1),
                RegisterTime = 0,
                SalesAmountApprovalLimit = 100,
                ApproverID = "SALES001",
                Blocked = 0,
                MustChangePassword = 0,
                RowStatus = 0,
                CreatedBy = "SYSTEM",
                CreatedTime = DateTime.Now
            },
            new SystemUser
            {
                UserId = "PURCH001",
                UserName = "Mike Purchase Manager",
                UserPassword = BCrypt.Net.BCrypt.HashPassword("Purchase@123"),
                EMailAddress = "mike@allvision.com",
                AllowPostingFrom = DateTime.Now,
                AllowPostingTo = DateTime.Now.AddYears(1),
                RegisterTime = 0,
                PurchaseAmountApprovalLimit = 1000,
                UnlimitedPurchaseApproval = 0,
                Blocked = 0,
                MustChangePassword = 0,
                RowStatus = 0,
                CreatedBy = "SYSTEM",
                CreatedTime = DateTime.Now
            },
            new SystemUser
            {
                UserId = "INV001",
                UserName = "Sarah Inventory Manager",
                UserPassword = BCrypt.Net.BCrypt.HashPassword("Inventory@123"),
                EMailAddress = "sarah@allvision.com",
                AllowPostingFrom = DateTime.Now,
                AllowPostingTo = DateTime.Now.AddYears(1),
                RegisterTime = 0,
                Blocked = 0,
                MustChangePassword = 0,
                RowStatus = 0,
                CreatedBy = "SYSTEM",
                CreatedTime = DateTime.Now
            },
            new SystemUser
            {
                UserId = "FIN001",
                UserName = "Robert Accountant",
                UserPassword = BCrypt.Net.BCrypt.HashPassword("Finance@123"),
                EMailAddress = "robert@allvision.com",
                AllowPostingFrom = DateTime.Now,
                AllowPostingTo = DateTime.Now.AddYears(1),
                RegisterTime = 0,
                Blocked = 0,
                MustChangePassword = 0,
                RowStatus = 0,
                CreatedBy = "SYSTEM",
                CreatedTime = DateTime.Now
            }
        };

        context.SystemUsers.AddRange(systemUsers);
        context.SaveChanges();

        // Seed User Roles
        var userRoles = new List<SystemUserRoles>
        {
            new SystemUserRoles { UserId = "ADMIN", RoleId = "ADMINISTRATOR", RowStatus = 0, CreatedBy = "SYSTEM", CreatedTime = DateTime.Now },
            new SystemUserRoles { UserId = "SALES001", RoleId = "SALESMANAGER", RowStatus = 0, CreatedBy = "SYSTEM", CreatedTime = DateTime.Now },
            new SystemUserRoles { UserId = "SALES002", RoleId = "SALESPERSON", RowStatus = 0, CreatedBy = "SYSTEM", CreatedTime = DateTime.Now },
            new SystemUserRoles { UserId = "PURCH001", RoleId = "PURCHASEMANAGER", RowStatus = 0, CreatedBy = "SYSTEM", CreatedTime = DateTime.Now },
            new SystemUserRoles { UserId = "INV001", RoleId = "INVENTORYMANAGER", RowStatus = 0, CreatedBy = "SYSTEM", CreatedTime = DateTime.Now },
            new SystemUserRoles { UserId = "FIN001", RoleId = "ACCOUNTANT", RowStatus = 0, CreatedBy = "SYSTEM", CreatedTime = DateTime.Now },
        };

        context.SystemUserRoles.AddRange(userRoles);
        context.SaveChanges();
    }
}
