using System;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using SemiconductorTestAnalysis.Api.Data;

#nullable disable

namespace SemiconductorTestAnalysis.Api.Migrations
{
    [DbContext(typeof(AppDbContext))]
    [Migration("20250130000000_InitialCreate")]
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Companies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Code = table.Column<string>(type: "TEXT", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table => table.PrimaryKey("PK_Companies", x => x.Id));

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserName = table.Column<string>(type: "TEXT", nullable: false),
                    Email = table.Column<string>(type: "TEXT", nullable: true),
                    DisplayName = table.Column<string>(type: "TEXT", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table => table.PrimaryKey("PK_Users", x => x.Id));

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CompanyId = table.Column<int>(type: "INTEGER", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    PartNumber = table.Column<string>(type: "TEXT", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Lots",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ProductId = table.Column<int>(type: "INTEGER", nullable: false),
                    UploadedByUserId = table.Column<int>(type: "INTEGER", nullable: true),
                    LotId = table.Column<string>(type: "TEXT", nullable: false),
                    FabLotId = table.Column<string>(type: "TEXT", nullable: true),
                    TestDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lots", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Lots_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Lots_Users_UploadedByUserId",
                        column: x => x.UploadedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Wafers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    LotId = table.Column<int>(type: "INTEGER", nullable: false),
                    WaferId = table.Column<string>(type: "TEXT", nullable: false),
                    WaferIndex = table.Column<int>(type: "INTEGER", nullable: false),
                    DieWidth = table.Column<int>(type: "INTEGER", nullable: true),
                    DieHeight = table.Column<int>(type: "INTEGER", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Wafers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Wafers_Lots_LotId",
                        column: x => x.LotId,
                        principalTable: "Lots",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Dies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    WaferId = table.Column<int>(type: "INTEGER", nullable: false),
                    X = table.Column<int>(type: "INTEGER", nullable: false),
                    Y = table.Column<int>(type: "INTEGER", nullable: false),
                    DieIndex = table.Column<int>(type: "INTEGER", nullable: false),
                    Pass = table.Column<bool>(type: "INTEGER", nullable: false),
                    HardBin = table.Column<byte>(type: "INTEGER", nullable: true),
                    SoftBin = table.Column<byte>(type: "INTEGER", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Dies_Wafers_WaferId",
                        column: x => x.WaferId,
                        principalTable: "Wafers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TestSuites",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    WaferId = table.Column<int>(type: "INTEGER", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Sequence = table.Column<int>(type: "INTEGER", nullable: false),
                    ExecVersion = table.Column<string>(type: "TEXT", nullable: true),
                    StartTime = table.Column<DateTime>(type: "TEXT", nullable: true),
                    EndTime = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestSuites", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TestSuites_Wafers_WaferId",
                        column: x => x.WaferId,
                        principalTable: "Wafers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TestItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TestSuiteId = table.Column<int>(type: "INTEGER", nullable: false),
                    TestNumber = table.Column<int>(type: "INTEGER", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Units = table.Column<string>(type: "TEXT", nullable: true),
                    ResultScale = table.Column<string>(type: "TEXT", nullable: true),
                    LowLimit = table.Column<double>(type: "REAL", nullable: true),
                    HighLimit = table.Column<double>(type: "REAL", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TestItems_TestSuites_TestSuiteId",
                        column: x => x.TestSuiteId,
                        principalTable: "TestSuites",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TestItemResults",
                columns: table => new
                {
                    Id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DieId = table.Column<int>(type: "INTEGER", nullable: false),
                    TestItemId = table.Column<int>(type: "INTEGER", nullable: false),
                    ResultValue = table.Column<double>(type: "REAL", nullable: true),
                    ResultText = table.Column<string>(type: "TEXT", nullable: true),
                    PassFail = table.Column<byte>(type: "INTEGER", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestItemResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TestItemResults_Dies_DieId",
                        column: x => x.DieId,
                        principalTable: "Dies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TestItemResults_TestItems_TestItemId",
                        column: x => x.TestItemId,
                        principalTable: "TestItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(name: "IX_Companies_Code", table: "Companies", column: "Code");
            migrationBuilder.CreateIndex(name: "IX_Products_CompanyId_PartNumber", table: "Products", columns: new[] { "CompanyId", "PartNumber" });
            migrationBuilder.CreateIndex(name: "IX_Lots_ProductId_LotId", table: "Lots", columns: new[] { "ProductId", "LotId" }, unique: true);
            migrationBuilder.CreateIndex(name: "IX_Wafers_LotId_WaferIndex", table: "Wafers", columns: new[] { "LotId", "WaferIndex" });
            migrationBuilder.CreateIndex(name: "IX_Wafers_LotId_WaferId", table: "Wafers", columns: new[] { "LotId", "WaferId" });
            migrationBuilder.CreateIndex(name: "IX_Dies_WaferId_X_Y", table: "Dies", columns: new[] { "WaferId", "X", "Y" }, unique: true);
            migrationBuilder.CreateIndex(name: "IX_Dies_WaferId", table: "Dies", column: "WaferId");
            migrationBuilder.CreateIndex(name: "IX_TestSuites_WaferId", table: "TestSuites", column: "WaferId");
            migrationBuilder.CreateIndex(name: "IX_TestSuites_WaferId_Sequence", table: "TestSuites", columns: new[] { "WaferId", "Sequence" });
            migrationBuilder.CreateIndex(name: "IX_TestItems_TestSuiteId", table: "TestItems", column: "TestSuiteId");
            migrationBuilder.CreateIndex(name: "IX_TestItems_TestSuiteId_TestNumber", table: "TestItems", columns: new[] { "TestSuiteId", "TestNumber" }, unique: true);
            migrationBuilder.CreateIndex(name: "IX_TestItems_TestSuiteId_Name", table: "TestItems", columns: new[] { "TestSuiteId", "Name" });
            migrationBuilder.CreateIndex(name: "IX_TestItemResults_DieId_TestItemId", table: "TestItemResults", columns: new[] { "DieId", "TestItemId" }, unique: true);
            migrationBuilder.CreateIndex(name: "IX_TestItemResults_TestItemId", table: "TestItemResults", column: "TestItemId");
            migrationBuilder.CreateIndex(name: "IX_TestItemResults_DieId", table: "TestItemResults", column: "DieId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "TestItemResults");
            migrationBuilder.DropTable(name: "TestItems");
            migrationBuilder.DropTable(name: "TestSuites");
            migrationBuilder.DropTable(name: "Dies");
            migrationBuilder.DropTable(name: "Wafers");
            migrationBuilder.DropTable(name: "Lots");
            migrationBuilder.DropTable(name: "Products");
            migrationBuilder.DropTable(name: "Companies");
            migrationBuilder.DropTable(name: "Users");
        }
    }
}
