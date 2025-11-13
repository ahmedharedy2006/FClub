using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FClub.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Course_Event : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AgeGroup",
                table: "Events");

            migrationBuilder.DropColumn(
                name: "EventDuration",
                table: "Events");

            migrationBuilder.DropColumn(
                name: "FileUploadDate",
                table: "Events");

            migrationBuilder.DropColumn(
                name: "Location",
                table: "Events");

            migrationBuilder.DropColumn(
                name: "CourseTitle",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "Location",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "Specialization",
                table: "Courses");

            migrationBuilder.AddColumn<string>(
                name: "AgeGroup",
                table: "EventTranslations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Location",
                table: "EventTranslations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "EndDate",
                table: "Events",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Location",
                table: "CourseTranslations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Specialization",
                table: "CourseTranslations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CoverImageUrl",
                table: "Courses",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "ContactUs",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 9, 55, 32, 831, DateTimeKind.Utc).AddTicks(121));

            migrationBuilder.UpdateData(
                table: "Media",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 9, 55, 32, 831, DateTimeKind.Utc).AddTicks(92));

            migrationBuilder.UpdateData(
                table: "Media",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 9, 55, 32, 831, DateTimeKind.Utc).AddTicks(95));

            migrationBuilder.UpdateData(
                table: "MediaAlbums",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AlbumDate", "CreatedAt" },
                values: new object[] { new DateTime(2025, 11, 5, 9, 55, 32, 830, DateTimeKind.Utc).AddTicks(9946), new DateTime(2025, 11, 5, 9, 55, 32, 830, DateTimeKind.Utc).AddTicks(9949) });

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 9, 55, 32, 831, DateTimeKind.Utc).AddTicks(156));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 9, 55, 32, 831, DateTimeKind.Utc).AddTicks(158));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 9, 55, 32, 831, DateTimeKind.Utc).AddTicks(159));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 9, 55, 32, 831, DateTimeKind.Utc).AddTicks(161));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 9, 55, 32, 831, DateTimeKind.Utc).AddTicks(162));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 9, 55, 32, 831, DateTimeKind.Utc).AddTicks(164));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 9, 55, 32, 831, DateTimeKind.Utc).AddTicks(165));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 9, 55, 32, 831, DateTimeKind.Utc).AddTicks(166));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AgeGroup",
                table: "EventTranslations");

            migrationBuilder.DropColumn(
                name: "Location",
                table: "EventTranslations");

            migrationBuilder.DropColumn(
                name: "EndDate",
                table: "Events");

            migrationBuilder.DropColumn(
                name: "Location",
                table: "CourseTranslations");

            migrationBuilder.DropColumn(
                name: "Specialization",
                table: "CourseTranslations");

            migrationBuilder.DropColumn(
                name: "CoverImageUrl",
                table: "Courses");

            migrationBuilder.AddColumn<string>(
                name: "AgeGroup",
                table: "Events",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "EventDuration",
                table: "Events",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "FileUploadDate",
                table: "Events",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Location",
                table: "Events",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CourseTitle",
                table: "Courses",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Location",
                table: "Courses",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Specialization",
                table: "Courses",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "ContactUs",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 13, 48, 20, 643, DateTimeKind.Utc).AddTicks(1770));

            migrationBuilder.UpdateData(
                table: "Media",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 13, 48, 20, 643, DateTimeKind.Utc).AddTicks(1742));

            migrationBuilder.UpdateData(
                table: "Media",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 13, 48, 20, 643, DateTimeKind.Utc).AddTicks(1745));

            migrationBuilder.UpdateData(
                table: "MediaAlbums",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AlbumDate", "CreatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 13, 48, 20, 643, DateTimeKind.Utc).AddTicks(1559), new DateTime(2025, 11, 2, 13, 48, 20, 643, DateTimeKind.Utc).AddTicks(1565) });

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 13, 48, 20, 643, DateTimeKind.Utc).AddTicks(1805));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 13, 48, 20, 643, DateTimeKind.Utc).AddTicks(1808));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 13, 48, 20, 643, DateTimeKind.Utc).AddTicks(1809));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 13, 48, 20, 643, DateTimeKind.Utc).AddTicks(1810));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 13, 48, 20, 643, DateTimeKind.Utc).AddTicks(1812));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 13, 48, 20, 643, DateTimeKind.Utc).AddTicks(1813));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 13, 48, 20, 643, DateTimeKind.Utc).AddTicks(1815));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 13, 48, 20, 643, DateTimeKind.Utc).AddTicks(1817));
        }
    }
}
