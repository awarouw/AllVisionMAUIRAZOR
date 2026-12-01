using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AllVision.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SystemObjects",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ObjectId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ObjectType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ObjectDesc = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ObjectIcon = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ObjectSystemName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ObjectSystemArg = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ObjectSystemImageFileName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UrlObjectName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    RowStatus = table.Column<short>(type: "smallint", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemObjects", x => x.Id);
                    table.UniqueConstraint("AK_SystemObjects_ObjectId", x => x.ObjectId);
                });

            migrationBuilder.CreateTable(
                name: "SystemRoles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Descriptions = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    RowStatus = table.Column<short>(type: "smallint", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemRoles", x => x.Id);
                    table.UniqueConstraint("AK_SystemRoles_RoleId", x => x.RoleId);
                });

            migrationBuilder.CreateTable(
                name: "SystemUsers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    UserPassword = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AllowPostingFrom = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AllowPostingTo = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RegisterTime = table.Column<short>(type: "smallint", nullable: false),
                    SalespersPurchCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ApproverID = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SalesAmountApprovalLimit = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PurchaseAmountApprovalLimit = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    UnlimitedSalesApproval = table.Column<short>(type: "smallint", nullable: false),
                    UnlimitedPurchaseApproval = table.Column<short>(type: "smallint", nullable: false),
                    Substitute = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EMailAddress = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    RequestAmountApprovalLimit = table.Column<int>(type: "int", nullable: false),
                    UnlimitedRequestApproval = table.Column<short>(type: "smallint", nullable: false),
                    AllowFAPostingFrom = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AllowFAPostingTo = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SalesRespCtrFilter = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PurchaseRespCtrFilter = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ServiceRespCtr_Filter = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DepartmentCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LocationCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Blocked = table.Column<short>(type: "smallint", nullable: false),
                    MustChangePassword = table.Column<short>(type: "smallint", nullable: false),
                    RowStatus = table.Column<short>(type: "smallint", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemUsers", x => x.Id);
                    table.UniqueConstraint("AK_SystemUsers_UserId", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "SystemPermissions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ObjectId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ReadData = table.Column<short>(type: "smallint", nullable: false),
                    InsertData = table.Column<short>(type: "smallint", nullable: false),
                    ModifyData = table.Column<short>(type: "smallint", nullable: false),
                    DeleteData = table.Column<short>(type: "smallint", nullable: false),
                    ExecuteData = table.Column<short>(type: "smallint", nullable: false),
                    ValueData = table.Column<short>(type: "smallint", nullable: false),
                    RowStatus = table.Column<short>(type: "smallint", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemPermissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SystemPermissions_SystemObjects_ObjectId",
                        column: x => x.ObjectId,
                        principalTable: "SystemObjects",
                        principalColumn: "ObjectId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SystemPermissions_SystemRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "SystemRoles",
                        principalColumn: "RoleId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SystemUserMenus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ParentId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ChildId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SeqNo = table.Column<int>(type: "int", nullable: false),
                    RowStatus = table.Column<short>(type: "smallint", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemUserMenus", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SystemUserMenus_SystemRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "SystemRoles",
                        principalColumn: "RoleId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SystemUserRoles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    RowStatus = table.Column<short>(type: "smallint", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemUserRoles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SystemUserRoles_SystemRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "SystemRoles",
                        principalColumn: "RoleId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SystemUserRoles_SystemUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "SystemUsers",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SystemPermissions_ObjectId",
                table: "SystemPermissions",
                column: "ObjectId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemPermissions_RoleId_ObjectId",
                table: "SystemPermissions",
                columns: new[] { "RoleId", "ObjectId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SystemUserMenus_RoleId",
                table: "SystemUserMenus",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemUserRoles_RoleId",
                table: "SystemUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemUserRoles_UserId_RoleId",
                table: "SystemUserRoles",
                columns: new[] { "UserId", "RoleId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SystemPermissions");

            migrationBuilder.DropTable(
                name: "SystemUserMenus");

            migrationBuilder.DropTable(
                name: "SystemUserRoles");

            migrationBuilder.DropTable(
                name: "SystemObjects");

            migrationBuilder.DropTable(
                name: "SystemRoles");

            migrationBuilder.DropTable(
                name: "SystemUsers");
        }
    }
}
