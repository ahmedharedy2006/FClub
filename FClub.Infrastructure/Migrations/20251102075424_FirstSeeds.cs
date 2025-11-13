using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FClub.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FirstSeeds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Caption",
                table: "Media",
                newName: "CaptionEn");

            migrationBuilder.AddColumn<string>(
                name: "CaptionAr",
                table: "Media",
                type: "nvarchar(max)",
                nullable: true);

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
                columns: new[] { "CaptionAr", "CaptionEn", "CreatedAt" },
                values: new object[] { "صورة السلايدر الأولى", "dasdasd", new DateTime(2025, 11, 2, 7, 54, 20, 427, DateTimeKind.Utc).AddTicks(2581) });

            migrationBuilder.UpdateData(
                table: "Media",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CaptionAr", "CaptionEn", "CreatedAt" },
                values: new object[] { "صورة السلايدر الثانية", "sadasdasd", new DateTime(2025, 11, 2, 7, 54, 20, 427, DateTimeKind.Utc).AddTicks(2584) });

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CaptionAr",
                table: "Media");

            migrationBuilder.RenameColumn(
                name: "CaptionEn",
                table: "Media",
                newName: "Caption");

            migrationBuilder.UpdateData(
                table: "ContactUs",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 29, 14, 5, 21, 499, DateTimeKind.Utc).AddTicks(9537));

            migrationBuilder.UpdateData(
                table: "Media",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Caption", "CreatedAt" },
                values: new object[] { "صورة السلايدر الأولى", new DateTime(2025, 10, 29, 14, 5, 21, 499, DateTimeKind.Utc).AddTicks(9511) });

            migrationBuilder.UpdateData(
                table: "Media",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Caption", "CreatedAt" },
                values: new object[] { "صورة السلايدر الثانية", new DateTime(2025, 10, 29, 14, 5, 21, 499, DateTimeKind.Utc).AddTicks(9514) });

            migrationBuilder.UpdateData(
                table: "MediaAlbums",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AlbumDate", "CreatedAt" },
                values: new object[] { new DateTime(2025, 10, 29, 14, 5, 21, 499, DateTimeKind.Utc).AddTicks(9318), new DateTime(2025, 10, 29, 14, 5, 21, 499, DateTimeKind.Utc).AddTicks(9322) });

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 29, 14, 5, 21, 499, DateTimeKind.Utc).AddTicks(9573));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 29, 14, 5, 21, 499, DateTimeKind.Utc).AddTicks(9575));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 29, 14, 5, 21, 499, DateTimeKind.Utc).AddTicks(9577));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 29, 14, 5, 21, 499, DateTimeKind.Utc).AddTicks(9578));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 29, 14, 5, 21, 499, DateTimeKind.Utc).AddTicks(9579));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 29, 14, 5, 21, 499, DateTimeKind.Utc).AddTicks(9581));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 29, 14, 5, 21, 499, DateTimeKind.Utc).AddTicks(9582));

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 29, 14, 5, 21, 499, DateTimeKind.Utc).AddTicks(9584));
        }
    }
}
