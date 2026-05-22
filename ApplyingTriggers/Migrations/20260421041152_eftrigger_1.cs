using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApplyingTriggers.Migrations
{
    /// <inheritdoc />
    public partial class eftrigger_1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CourseDetails",
                columns: table => new
                {
                    CourseCode = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                    CourseName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(6,2)", nullable: false),
                    DurationInWeeks = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseDetails", x => x.CourseCode);
                });

            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CourseCode = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FeePending = table.Column<decimal>(type: "decimal(8,2)", nullable: false),
                    CourseDetailsCourseCode = table.Column<string>(type: "nvarchar(8)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.StudentId);
                    table.ForeignKey(
                        name: "FK_Students_CourseDetails_CourseCode",
                        column: x => x.CourseCode,
                        principalTable: "CourseDetails",
                        principalColumn: "CourseCode",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Students_CourseDetails_CourseDetailsCourseCode",
                        column: x => x.CourseDetailsCourseCode,
                        principalTable: "CourseDetails",
                        principalColumn: "CourseCode");
                });

            migrationBuilder.CreateTable(
                name: "FeeTransactions",
                columns: table => new
                {
                    TransactionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    TransactionDate = table.Column<DateTime>(type: "date", nullable: false),
                    PaymentMode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PaymentAmount = table.Column<decimal>(type: "decimal(8,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeeTransactions", x => x.TransactionId);
                    table.ForeignKey(
                        name: "FK_FeeTransactions_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FeeTransactions_StudentId",
                table: "FeeTransactions",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_Students_CourseCode",
                table: "Students",
                column: "CourseCode");

            migrationBuilder.CreateIndex(
                name: "IX_Students_CourseDetailsCourseCode",
                table: "Students",
                column: "CourseDetailsCourseCode");

            migrationBuilder.Sql(@"
                    Create trigger trg_updateFeePending
                    On FeeTransactions
                    AFTER INSERT
                    AS
                    Begin
                      set nocount on;
                      update s
                      set s.FeePending = s.FeePending - i.PaymentAmount
                      from Students s
                      inner join inserted i ON s.StudentId = i.StudentId;
                    END
                ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FeeTransactions");

            migrationBuilder.DropTable(
                name: "Students");

            migrationBuilder.DropTable(
                name: "CourseDetails");
        }
    }
}
