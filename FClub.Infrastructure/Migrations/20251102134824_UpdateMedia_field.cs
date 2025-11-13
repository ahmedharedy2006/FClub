using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FClub.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateMedia_field : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TitleAr",
                table: "Media",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TitleEn",
                table: "Media",
                type: "nvarchar(max)",
                nullable: true);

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
                columns: new[] { "CreatedAt", "TitleAr", "TitleEn" },
                values: new object[] { new DateTime(2025, 11, 2, 13, 48, 20, 643, DateTimeKind.Utc).AddTicks(1742), null, null });

            migrationBuilder.UpdateData(
                table: "Media",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "TitleAr", "TitleEn" },
                values: new object[] { new DateTime(2025, 11, 2, 13, 48, 20, 643, DateTimeKind.Utc).AddTicks(1745), null, null });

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TitleAr",
                table: "Media");

            migrationBuilder.DropColumn(
                name: "TitleEn",
                table: "Media");

            migrationBuilder.UpdateData(
                table: "ContactUs",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 7, 54, 20, 427, DateTimeKind.Utc).AddTicks(2610));

            migrationBuilder.UpdateData(
                table: "Media",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 7, 54, 20, 427, DateTimeKind.Utc).AddTicks(2581));

            migrationBuilder.UpdateData(
                table: "Media",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 7, 54, 20, 427, DateTimeKind.Utc).AddTicks(2584));

            migrationBuilder.UpdateData(
                table: "MediaAlbums",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AlbumDate", "CreatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 7, 54, 20, 427, DateTimeKind.Utc).AddTicks(2342), new DateTime(2025, 11, 2, 7, 54, 20, 427, DateTimeKind.Utc).AddTicks(2347) });

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 7, 54, 20, 427, DateTimeKind.Utc).AddTicks(2652));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 7, 54, 20, 427, DateTimeKind.Utc).AddTicks(2654));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 7, 54, 20, 427, DateTimeKind.Utc).AddTicks(2655));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 7, 54, 20, 427, DateTimeKind.Utc).AddTicks(2656));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 7, 54, 20, 427, DateTimeKind.Utc).AddTicks(2658));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 7, 54, 20, 427, DateTimeKind.Utc).AddTicks(2659));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 7, 54, 20, 427, DateTimeKind.Utc).AddTicks(2660));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 7, 54, 20, 427, DateTimeKind.Utc).AddTicks(2662));
        }
    }
}
