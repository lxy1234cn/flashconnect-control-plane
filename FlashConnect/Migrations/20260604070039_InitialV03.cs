using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FlashConnect.Migrations
{
    /// <inheritdoc />
    public partial class InitialV03 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AccountMappingCaptchaTable",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AccountId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ResetPasswordCaptcha = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChangeAccountNameCaptcha = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CaptchaExpirationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    isDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountMappingCaptchaTable", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "AccountTable",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    accountName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    passwordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    role = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RegisterTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    isDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountTable", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "AccountTopUpTable",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AllCost = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PackageId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExpireDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    isDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountTopUpTable", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "PackageCategoryTable",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PackageName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PackageType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PackageDescription = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    PackagePrice = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    isDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PackageCategoryTable", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "TopUpOrderRecordsTable",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AccountId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TopUpAmount = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PackageId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TopUpTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    isDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TopUpOrderRecordsTable", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "VpsServerTable",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ServerName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Country = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Host = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    SshPort = table.Column<int>(type: "int", nullable: false),
                    SshUser = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SshPassword = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    WireGuardInterface = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ServerPublicKey = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ServerPrivateKey = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Endpoint = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Port = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Subnet = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DNS = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AllowedIPs = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsOnline = table.Column<bool>(type: "bit", nullable: false),
                    isDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VpsServerTable", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "VpsServerPackageCategoryTable",
                columns: table => new
                {
                    PackageCategoriesid = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    VpsServersid = table.Column<string>(type: "nvarchar(50)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VpsServerPackageCategoryTable", x => new { x.PackageCategoriesid, x.VpsServersid });
                    table.ForeignKey(
                        name: "FK_VpsServerPackageCategoryTable_PackageCategoryTable_PackageCategoriesid",
                        column: x => x.PackageCategoriesid,
                        principalTable: "PackageCategoryTable",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VpsServerPackageCategoryTable_VpsServerTable_VpsServersid",
                        column: x => x.VpsServersid,
                        principalTable: "VpsServerTable",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WireGuardSlotTable",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    VpsServerId = table.Column<string>(type: "nvarchar(50)", nullable: true),
                    PrivateKey = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    PublicKey = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ClientIP = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    AssignedUserId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AssignedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastHeartbeat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    isDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WireGuardSlotTable", x => x.id);
                    table.ForeignKey(
                        name: "FK_WireGuardSlotTable_VpsServerTable_VpsServerId",
                        column: x => x.VpsServerId,
                        principalTable: "VpsServerTable",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_VpsServerPackageCategoryTable_VpsServersid",
                table: "VpsServerPackageCategoryTable",
                column: "VpsServersid");

            migrationBuilder.CreateIndex(
                name: "IX_WireGuardSlotTable_VpsServerId_ClientIP",
                table: "WireGuardSlotTable",
                columns: new[] { "VpsServerId", "ClientIP" },
                unique: true,
                filter: "[isDelete] = 0 AND [VpsServerId] IS NOT NULL AND [ClientIP] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AccountMappingCaptchaTable");

            migrationBuilder.DropTable(
                name: "AccountTable");

            migrationBuilder.DropTable(
                name: "AccountTopUpTable");

            migrationBuilder.DropTable(
                name: "TopUpOrderRecordsTable");

            migrationBuilder.DropTable(
                name: "VpsServerPackageCategoryTable");

            migrationBuilder.DropTable(
                name: "WireGuardSlotTable");

            migrationBuilder.DropTable(
                name: "PackageCategoryTable");

            migrationBuilder.DropTable(
                name: "VpsServerTable");
        }
    }
}
