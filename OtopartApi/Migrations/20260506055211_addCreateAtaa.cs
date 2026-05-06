using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OtopartApi.Migrations
{
    /// <inheritdoc />
    public partial class addCreateAtaa : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 6, 5, 46, 53, 980, DateTimeKind.Utc).AddTicks(2071));
        }
    }
}
