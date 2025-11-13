using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FClub.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Descrption : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Description",
                table: "ContactUs",
                newName: "DescriptionEn");

            migrationBuilder.AddColumn<string>(
                name: "DescriptionAr",
                table: "ContactUs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "ContactUs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "DescriptionAr", "DescriptionEn" },
                values: new object[] { new DateTime(2025, 11, 6, 12, 43, 10, 3, DateTimeKind.Utc).AddTicks(4245), "نادي الفجيرة الفني مؤسسة تُعنى بتطوير المواهب الفنية وتنظيم الفعاليات الثقافية والإبداعية.", "dasdasdasdsadasdknaslkdnkjabsjkd." });

            migrationBuilder.UpdateData(
                table: "Media",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 6, 12, 43, 10, 3, DateTimeKind.Utc).AddTicks(4215));

            migrationBuilder.UpdateData(
                table: "Media",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 6, 12, 43, 10, 3, DateTimeKind.Utc).AddTicks(4218));

            migrationBuilder.UpdateData(
                table: "MediaAlbums",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AlbumDate", "CreatedAt" },
                values: new object[] { new DateTime(2025, 11, 6, 12, 43, 10, 3, DateTimeKind.Utc).AddTicks(4062), new DateTime(2025, 11, 6, 12, 43, 10, 3, DateTimeKind.Utc).AddTicks(4065) });

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 6, 12, 43, 10, 3, DateTimeKind.Utc).AddTicks(4278));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 6, 12, 43, 10, 3, DateTimeKind.Utc).AddTicks(4284));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 6, 12, 43, 10, 3, DateTimeKind.Utc).AddTicks(4286));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 6, 12, 43, 10, 3, DateTimeKind.Utc).AddTicks(4287));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 6, 12, 43, 10, 3, DateTimeKind.Utc).AddTicks(4288));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 6, 12, 43, 10, 3, DateTimeKind.Utc).AddTicks(4290));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 6, 12, 43, 10, 3, DateTimeKind.Utc).AddTicks(4291));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 6, 12, 43, 10, 3, DateTimeKind.Utc).AddTicks(4292));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DescriptionAr",
                table: "ContactUs");

            migrationBuilder.RenameColumn(
                name: "DescriptionEn",
                table: "ContactUs",
                newName: "Description");

            migrationBuilder.UpdateData(
                table: "ContactUs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "Description" },
                values: new object[] { new DateTime(2025, 11, 5, 11, 59, 20, 506, DateTimeKind.Utc).AddTicks(6003), "نادي الفجيرة الفني مؤسسة تُعنى بتطوير المواهب الفنية وتنظيم الفعاليات الثقافية والإبداعية." });

            migrationBuilder.UpdateData(
                table: "Media",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 11, 59, 20, 506, DateTimeKind.Utc).AddTicks(5974));

            migrationBuilder.UpdateData(
                table: "Media",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 11, 59, 20, 506, DateTimeKind.Utc).AddTicks(5977));

            migrationBuilder.UpdateData(
                table: "MediaAlbums",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AlbumDate", "CreatedAt" },
                values: new object[] { new DateTime(2025, 11, 5, 11, 59, 20, 506, DateTimeKind.Utc).AddTicks(5798), new DateTime(2025, 11, 5, 11, 59, 20, 506, DateTimeKind.Utc).AddTicks(5802) });

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 11, 59, 20, 506, DateTimeKind.Utc).AddTicks(6126));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 11, 59, 20, 506, DateTimeKind.Utc).AddTicks(6128));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 11, 59, 20, 506, DateTimeKind.Utc).AddTicks(6129));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 11, 59, 20, 506, DateTimeKind.Utc).AddTicks(6131));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 11, 59, 20, 506, DateTimeKind.Utc).AddTicks(6132));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 11, 59, 20, 506, DateTimeKind.Utc).AddTicks(6133));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 11, 59, 20, 506, DateTimeKind.Utc).AddTicks(6135));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 11, 59, 20, 506, DateTimeKind.Utc).AddTicks(6136));
        }
    }
}
