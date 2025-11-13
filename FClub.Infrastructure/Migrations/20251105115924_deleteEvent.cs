using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FClub.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class deleteEvent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MediaAlbums_Events_EventId",
                table: "MediaAlbums");

            migrationBuilder.UpdateData(
                table: "ContactUs",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 11, 59, 20, 506, DateTimeKind.Utc).AddTicks(6003));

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

            migrationBuilder.AddForeignKey(
                name: "FK_MediaAlbums_Events_EventId",
                table: "MediaAlbums",
                column: "EventId",
                principalTable: "Events",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MediaAlbums_Events_EventId",
                table: "MediaAlbums");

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

            migrationBuilder.AddForeignKey(
                name: "FK_MediaAlbums_Events_EventId",
                table: "MediaAlbums",
                column: "EventId",
                principalTable: "Events",
                principalColumn: "Id");
        }
    }
}
