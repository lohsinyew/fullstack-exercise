using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Enrollment.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Courses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Courses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Majors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Majors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Statuses",
                columns: table => new
                {
                    Id = table.Column<byte>(type: "tinyint", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Statuses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MajorCourses",
                columns: table => new
                {
                    MajorId = table.Column<int>(type: "int", nullable: false),
                    CourseId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MajorCourses", x => new { x.MajorId, x.CourseId });
                    table.ForeignKey(
                        name: "FK_MajorCourses_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MajorCourses_Majors_MajorId",
                        column: x => x.MajorId,
                        principalTable: "Majors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    MajorId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Students_Majors_MajorId",
                        column: x => x.MajorId,
                        principalTable: "Majors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Enrollments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    CourseId = table.Column<int>(type: "int", nullable: false),
                    StatusId = table.Column<byte>(type: "tinyint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Enrollments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Enrollments_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Enrollments_Statuses_StatusId",
                        column: x => x.StatusId,
                        principalTable: "Statuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Enrollments_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "Id", "Code", "Title" },
                values: new object[,]
                {
                    { 1, "BIO101", "Cell Biology" },
                    { 2, "BIO210", "Genetics" },
                    { 3, "BIO305", "Ecology and Evolution" },
                    { 4, "CHEM101", "General Chemistry" },
                    { 5, "CHEM220", "Organic Chemistry" },
                    { 6, "CHEM310", "Physical Chemistry" },
                    { 7, "BUS101", "Principles of Management" },
                    { 8, "BUS210", "Financial Accounting" },
                    { 9, "BUS320", "Marketing Strategy" },
                    { 10, "ECON101", "Microeconomics" },
                    { 11, "ECON102", "Macroeconomics" },
                    { 12, "ECON310", "Econometrics" },
                    { 13, "CS101", "Introduction to Programming" },
                    { 14, "CS201", "Data Structures" },
                    { 15, "CS301", "Introduction to Algorithms" },
                    { 16, "CS340", "Database Systems" },
                    { 17, "CS410", "Operating Systems" },
                    { 18, "MATH101", "Calculus I" },
                    { 19, "MATH201", "Linear Algebra" },
                    { 20, "MATH310", "Probability and Statistics" },
                    { 21, "MATH420", "Real Analysis" },
                    { 22, "PHYS101", "Mechanics" },
                    { 23, "PHYS210", "Electromagnetism" },
                    { 24, "PHYS330", "Quantum Mechanics" },
                    { 25, "CE101", "Engineering Statics" },
                    { 26, "CE250", "Structural Engineering" },
                    { 27, "CE330", "Fluid Mechanics" },
                    { 28, "HIST101", "World History" },
                    { 29, "HIST220", "Modern European History" },
                    { 30, "HIST310", "History of the United States" },
                    { 31, "POLS101", "Introduction to Political Science" },
                    { 32, "POLS230", "Constitutional Law" },
                    { 33, "POLS340", "International Relations" },
                    { 34, "ENG101", "Introduction to Literature" },
                    { 35, "ENG220", "Shakespeare" },
                    { 36, "ENG315", "Creative Writing" },
                    { 37, "PSYC101", "Introduction to Psychology" },
                    { 38, "PSYC230", "Cognitive Psychology" },
                    { 39, "PSYC320", "Developmental Psychology" }
                });

            migrationBuilder.InsertData(
                table: "Majors",
                columns: new[] { "Id", "Code", "Name" },
                values: new object[,]
                {
                    { 1, "BIO", "Biology" },
                    { 2, "BUS", "Business Administration" },
                    { 3, "CHEM", "Chemistry" },
                    { 4, "CE", "Civil Engineering" },
                    { 5, "CS", "Computer Science" },
                    { 6, "ECON", "Economics" },
                    { 7, "ENG", "English Literature" },
                    { 8, "HIST", "History" },
                    { 9, "MATH", "Mathematics" },
                    { 10, "PHYS", "Physics" },
                    { 11, "POLS", "Political Science" },
                    { 12, "PSYC", "Psychology" }
                });

            migrationBuilder.InsertData(
                table: "Statuses",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { (byte)1, "Enrolled" },
                    { (byte)2, "Waitlisted" },
                    { (byte)3, "Dropped" }
                });

            migrationBuilder.InsertData(
                table: "MajorCourses",
                columns: new[] { "CourseId", "MajorId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 2, 1 },
                    { 3, 1 },
                    { 4, 1 },
                    { 5, 1 },
                    { 7, 2 },
                    { 8, 2 },
                    { 9, 2 },
                    { 10, 2 },
                    { 11, 2 },
                    { 4, 3 },
                    { 5, 3 },
                    { 6, 3 },
                    { 4, 4 },
                    { 18, 4 },
                    { 19, 4 },
                    { 22, 4 },
                    { 23, 4 },
                    { 25, 4 },
                    { 26, 4 },
                    { 27, 4 },
                    { 13, 5 },
                    { 14, 5 },
                    { 15, 5 },
                    { 16, 5 },
                    { 17, 5 },
                    { 18, 5 },
                    { 19, 5 },
                    { 20, 5 },
                    { 8, 6 },
                    { 10, 6 },
                    { 11, 6 },
                    { 12, 6 },
                    { 18, 6 },
                    { 20, 6 },
                    { 34, 7 },
                    { 35, 7 },
                    { 36, 7 },
                    { 28, 8 },
                    { 29, 8 },
                    { 30, 8 },
                    { 32, 8 },
                    { 13, 9 },
                    { 15, 9 },
                    { 18, 9 },
                    { 19, 9 },
                    { 20, 9 },
                    { 21, 9 },
                    { 6, 10 },
                    { 13, 10 },
                    { 18, 10 },
                    { 19, 10 },
                    { 22, 10 },
                    { 23, 10 },
                    { 24, 10 },
                    { 11, 11 },
                    { 28, 11 },
                    { 30, 11 },
                    { 31, 11 },
                    { 32, 11 },
                    { 33, 11 },
                    { 20, 12 },
                    { 37, 12 },
                    { 38, 12 },
                    { 39, 12 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Courses_Code",
                table: "Courses",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_CourseId",
                table: "Enrollments",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_CreatedDate",
                table: "Enrollments",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_StatusId",
                table: "Enrollments",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_StudentId_CourseId",
                table: "Enrollments",
                columns: new[] { "StudentId", "CourseId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MajorCourses_CourseId",
                table: "MajorCourses",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_Majors_Code",
                table: "Majors",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Majors_Name",
                table: "Majors",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Statuses_Name",
                table: "Statuses",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Students_Email",
                table: "Students",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Students_FullName",
                table: "Students",
                column: "FullName");

            migrationBuilder.CreateIndex(
                name: "IX_Students_MajorId",
                table: "Students",
                column: "MajorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Enrollments");

            migrationBuilder.DropTable(
                name: "MajorCourses");

            migrationBuilder.DropTable(
                name: "Statuses");

            migrationBuilder.DropTable(
                name: "Students");

            migrationBuilder.DropTable(
                name: "Courses");

            migrationBuilder.DropTable(
                name: "Majors");
        }
    }
}
