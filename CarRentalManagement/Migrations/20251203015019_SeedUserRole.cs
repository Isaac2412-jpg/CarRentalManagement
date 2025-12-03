using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarRentalManagement.Migrations
{
    /// <inheritdoc />
    public partial class SeedUserRole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FirstName",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastName",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 9, 50, 18, 967, DateTimeKind.Local).AddTicks(9523), new DateTime(2025, 12, 3, 9, 50, 18, 967, DateTimeKind.Local).AddTicks(9539) });

            migrationBuilder.UpdateData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 9, 50, 18, 967, DateTimeKind.Local).AddTicks(9542), new DateTime(2025, 12, 3, 9, 50, 18, 967, DateTimeKind.Local).AddTicks(9543) });

            migrationBuilder.UpdateData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 9, 50, 18, 967, DateTimeKind.Local).AddTicks(9775), new DateTime(2025, 12, 3, 9, 50, 18, 967, DateTimeKind.Local).AddTicks(9775) });

            migrationBuilder.UpdateData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 9, 50, 18, 967, DateTimeKind.Local).AddTicks(9777), new DateTime(2025, 12, 3, 9, 50, 18, 967, DateTimeKind.Local).AddTicks(9778) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 9, 50, 18, 967, DateTimeKind.Local).AddTicks(9909), new DateTime(2025, 12, 3, 9, 50, 18, 967, DateTimeKind.Local).AddTicks(9910) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 9, 50, 18, 967, DateTimeKind.Local).AddTicks(9911), new DateTime(2025, 12, 3, 9, 50, 18, 967, DateTimeKind.Local).AddTicks(9912) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 9, 50, 18, 967, DateTimeKind.Local).AddTicks(9913), new DateTime(2025, 12, 3, 9, 50, 18, 967, DateTimeKind.Local).AddTicks(9914) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 9, 50, 18, 967, DateTimeKind.Local).AddTicks(9915), new DateTime(2025, 12, 3, 9, 50, 18, 967, DateTimeKind.Local).AddTicks(9916) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FirstName",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "LastName",
                table: "AspNetUsers");

            migrationBuilder.UpdateData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 9, 42, 29, 662, DateTimeKind.Local).AddTicks(159), new DateTime(2025, 12, 3, 9, 42, 29, 662, DateTimeKind.Local).AddTicks(175) });

            migrationBuilder.UpdateData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 9, 42, 29, 662, DateTimeKind.Local).AddTicks(179), new DateTime(2025, 12, 3, 9, 42, 29, 662, DateTimeKind.Local).AddTicks(180) });

            migrationBuilder.UpdateData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 9, 42, 29, 662, DateTimeKind.Local).AddTicks(488), new DateTime(2025, 12, 3, 9, 42, 29, 662, DateTimeKind.Local).AddTicks(489) });

            migrationBuilder.UpdateData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 9, 42, 29, 662, DateTimeKind.Local).AddTicks(493), new DateTime(2025, 12, 3, 9, 42, 29, 662, DateTimeKind.Local).AddTicks(494) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 9, 42, 29, 662, DateTimeKind.Local).AddTicks(617), new DateTime(2025, 12, 3, 9, 42, 29, 662, DateTimeKind.Local).AddTicks(619) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 9, 42, 29, 662, DateTimeKind.Local).AddTicks(622), new DateTime(2025, 12, 3, 9, 42, 29, 662, DateTimeKind.Local).AddTicks(623) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 9, 42, 29, 662, DateTimeKind.Local).AddTicks(625), new DateTime(2025, 12, 3, 9, 42, 29, 662, DateTimeKind.Local).AddTicks(626) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 9, 42, 29, 662, DateTimeKind.Local).AddTicks(628), new DateTime(2025, 12, 3, 9, 42, 29, 662, DateTimeKind.Local).AddTicks(629) });
        }
    }
}
