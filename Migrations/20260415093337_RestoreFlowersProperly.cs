using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShopXS.Migrations
{
    /// <inheritdoc />
    public partial class RestoreFlowersProperly : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "Description", "Name" },
                values: new object[] { new DateTime(2026, 3, 27, 12, 0, 3, 0, DateTimeKind.Utc), "Beautiful flowers and floral arrangements", "Flowers" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "Description", "Name" },
                values: new object[] { new DateTime(2026, 3, 27, 12, 0, 2, 0, DateTimeKind.Utc), "Apparel and fashion items", "Clothing" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "Description", "Name" },
                values: new object[] { new DateTime(2026, 3, 27, 12, 0, 2, 0, DateTimeKind.Utc), "Apparel and fashion items", "Clothing" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "Description", "Name" },
                values: new object[] { new DateTime(2026, 3, 27, 12, 0, 3, 0, DateTimeKind.Utc), "Beautiful flowers and floral arrangements", "Flowers" });
        }
    }
}
