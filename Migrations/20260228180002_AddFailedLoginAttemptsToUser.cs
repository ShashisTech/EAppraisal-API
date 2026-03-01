using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EAppraisalAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddFailedLoginAttemptsToUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    DepartmentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Departme__B2079BEDDDA74B2B", x => x.DepartmentId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IsLocked = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Users__1788CC4CDE963003", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    EmployeeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    City = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PersonalPhone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Mobile = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    DateOfBirth = table.Column<DateOnly>(type: "date", nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    MaritalStatus = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    DateOfJoining = table.Column<DateOnly>(type: "date", nullable: true),
                    PassportNo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    PAN = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    WorkExperience = table.Column<int>(type: "int", nullable: true),
                    ReportsTo = table.Column<int>(type: "int", nullable: true),
                    DepartmentId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Employee__7AD04F116BE26034", x => x.EmployeeId);
                    table.ForeignKey(
                        name: "FK__Employees__Depar__2C3393D0",
                        column: x => x.DepartmentId,
                        principalTable: "Departments",
                        principalColumn: "DepartmentId");
                    table.ForeignKey(
                        name: "FK__Employees__Repor__2B3F6F97",
                        column: x => x.ReportsTo,
                        principalTable: "Employees",
                        principalColumn: "EmployeeId");
                    table.ForeignKey(
                        name: "FK__Employees__UserI__2A4B4B5E",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateTable(
                name: "Appraisals",
                columns: table => new
                {
                    AppraisalId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    ManagerId = table.Column<int>(type: "int", nullable: false),
                    HRId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    NextAppraisalDate = table.Column<DateOnly>(type: "date", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Appraisa__711680F6B6D75521", x => x.AppraisalId);
                    table.ForeignKey(
                        name: "FK__Appraisal__Emplo__2F10007B",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "EmployeeId");
                    table.ForeignKey(
                        name: "FK__Appraisal__Manag__300424B4",
                        column: x => x.ManagerId,
                        principalTable: "Employees",
                        principalColumn: "EmployeeId");
                    table.ForeignKey(
                        name: "FK__Appraisals__HRId__30F848ED",
                        column: x => x.HRId,
                        principalTable: "Users",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateTable(
                name: "CTCDetails",
                columns: table => new
                {
                    CTCDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AppraisalId = table.Column<int>(type: "int", nullable: false),
                    Promoted = table.Column<bool>(type: "bit", nullable: false),
                    BasicSalary = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DearnessAllowance = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    HouseRentAllowance = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    FoodAllowance = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ProvidentFund = table.Column<decimal>(type: "decimal(18,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__CTCDetai__71F44188CE5AB1A9", x => x.CTCDetailId);
                    table.ForeignKey(
                        name: "FK__CTCDetail__Appra__3C69FB99",
                        column: x => x.AppraisalId,
                        principalTable: "Appraisals",
                        principalColumn: "AppraisalId");
                });

            migrationBuilder.CreateTable(
                name: "EmployeeComments",
                columns: table => new
                {
                    EmployeeCommentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AppraisalId = table.Column<int>(type: "int", nullable: false),
                    Feedback = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Employee__5197AE9C734B0625", x => x.EmployeeCommentId);
                    table.ForeignKey(
                        name: "FK__EmployeeC__Appra__38996AB5",
                        column: x => x.AppraisalId,
                        principalTable: "Appraisals",
                        principalColumn: "AppraisalId");
                });

            migrationBuilder.CreateTable(
                name: "ManagerComments",
                columns: table => new
                {
                    ManagerCommentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AppraisalId = table.Column<int>(type: "int", nullable: false),
                    Achievements = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NotAchieved = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Suggestions = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__ManagerC__60EC38C540FEA6D1", x => x.ManagerCommentId);
                    table.ForeignKey(
                        name: "FK__ManagerCo__Appra__34C8D9D1",
                        column: x => x.AppraisalId,
                        principalTable: "Appraisals",
                        principalColumn: "AppraisalId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Appraisals_EmployeeId",
                table: "Appraisals",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_Appraisals_HRId",
                table: "Appraisals",
                column: "HRId");

            migrationBuilder.CreateIndex(
                name: "IX_Appraisals_ManagerId",
                table: "Appraisals",
                column: "ManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_CTCDetails_AppraisalId",
                table: "CTCDetails",
                column: "AppraisalId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeComments_AppraisalId",
                table: "EmployeeComments",
                column: "AppraisalId");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_DepartmentId",
                table: "Employees",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_ReportsTo",
                table: "Employees",
                column: "ReportsTo");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_UserId",
                table: "Employees",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ManagerComments_AppraisalId",
                table: "ManagerComments",
                column: "AppraisalId");

            migrationBuilder.CreateIndex(
                name: "UQ__Users__536C85E45A79E664",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CTCDetails");

            migrationBuilder.DropTable(
                name: "EmployeeComments");

            migrationBuilder.DropTable(
                name: "ManagerComments");

            migrationBuilder.DropTable(
                name: "Appraisals");

            migrationBuilder.DropTable(
                name: "Employees");

            migrationBuilder.DropTable(
                name: "Departments");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
