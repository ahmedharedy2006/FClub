using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FClub.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class aad : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ContactUs",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 11, 11, 50, 19, 570, DateTimeKind.Utc).AddTicks(7643));

            migrationBuilder.UpdateData(
                table: "Media",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 11, 11, 50, 19, 570, DateTimeKind.Utc).AddTicks(7614));

            migrationBuilder.UpdateData(
                table: "Media",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 11, 11, 50, 19, 570, DateTimeKind.Utc).AddTicks(7617));

            migrationBuilder.UpdateData(
                table: "MediaAlbums",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AlbumDate", "CreatedAt" },
                values: new object[] { new DateTime(2025, 11, 11, 11, 50, 19, 570, DateTimeKind.Utc).AddTicks(7453), new DateTime(2025, 11, 11, 11, 50, 19, 570, DateTimeKind.Utc).AddTicks(7457) });

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 11, 11, 50, 19, 570, DateTimeKind.Utc).AddTicks(7680));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 11, 11, 50, 19, 570, DateTimeKind.Utc).AddTicks(7682));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 11, 11, 50, 19, 570, DateTimeKind.Utc).AddTicks(7684));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 11, 11, 50, 19, 570, DateTimeKind.Utc).AddTicks(7685));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 11, 11, 50, 19, 570, DateTimeKind.Utc).AddTicks(7686));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 11, 11, 50, 19, 570, DateTimeKind.Utc).AddTicks(7688));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 11, 11, 50, 19, 570, DateTimeKind.Utc).AddTicks(7689));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 11, 11, 50, 19, 570, DateTimeKind.Utc).AddTicks(7690));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ContactUs",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 6, 12, 43, 10, 3, DateTimeKind.Utc).AddTicks(4245));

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
    }
}
