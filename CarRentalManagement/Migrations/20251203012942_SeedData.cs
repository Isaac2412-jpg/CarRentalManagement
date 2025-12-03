using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CarRentalManagement.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Colour",
                columns: new[] { "Id", "CreatedBy", "DateCreated", "DateUpdated", "Name", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, "System", new DateTime(2025, 12, 3, 9, 29, 41, 332, DateTimeKind.Local).AddTicks(3349), new DateTime(2025, 12, 3, 9, 29, 41, 332, DateTimeKind.Local).AddTicks(3374), "Black", "System" },
                    { 2, "System", new DateTime(2025, 12, 3, 9, 29, 41, 332, DateTimeKind.Local).AddTicks(3380), new DateTime(2025, 12, 3, 9, 29, 41, 332, DateTimeKind.Local).AddTicks(3382), "Blue", "System" }
                });

            migrationBuilder.InsertData(
                table: "Make",
                columns: new[] { "Id", "CreatedBy", "DateCreated", "DateUpdated", "Name", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, "System", new DateTime(2025, 12, 3, 9, 29, 41, 332, DateTimeKind.Local).AddTicks(3873), new DateTime(2025, 12, 3, 9, 29, 41, 332, DateTimeKind.Local).AddTicks(3875), "BMW", "System" },
                    { 2, "System", new DateTime(2025, 12, 3, 9, 29, 41, 332, DateTimeKind.Local).AddTicks(3879), new DateTime(2025, 12, 3, 9, 29, 41, 332, DateTimeKind.Local).AddTicks(3881), "Toyota", "System" }
                });

            migrationBuilder.InsertData(
                table: "Model",
                columns: new[] { "Id", "CreatedBy", "DateCreated", "DateUpdated", "Name", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, "System", new DateTime(2025, 12, 3, 9, 29, 41, 332, DateTimeKind.Local).AddTicks(4087), new DateTime(2025, 12, 3, 9, 29, 41, 332, DateTimeKind.Local).AddTicks(4088), "i4", "System" },
                    { 2, "System", new DateTime(2025, 12, 3, 9, 29, 41, 332, DateTimeKind.Local).AddTicks(4094), new DateTime(2025, 12, 3, 9, 29, 41, 332, DateTimeKind.Local).AddTicks(4095), "X5", "System" },
                    { 3, "System", new DateTime(2025, 12, 3, 9, 29, 41, 332, DateTimeKind.Local).AddTicks(4098), new DateTime(2025, 12, 3, 9, 29, 41, 332, DateTimeKind.Local).AddTicks(4100), "Prius", "System" },
                    { 4, "System", new DateTime(2025, 12, 3, 9, 29, 41, 332, DateTimeKind.Local).AddTicks(4103), new DateTime(2025, 12, 3, 9, 29, 41, 332, DateTimeKind.Local).AddTicks(4105), "C-HR", "System" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
