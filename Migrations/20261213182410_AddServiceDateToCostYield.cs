using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarCRM.Migrations
{
    /// <inheritdoc />
    public partial class AddServiceDateToCostYield : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ServiceDate",
                table: "CostYields",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.Sql(
                """
                UPDATE "CostYields"
                SET "ServiceDate" = (
                    SELECT "ServiceDate"
                    FROM "ServiceRecords"
                    WHERE "ServiceRecords"."Id" = "CostYields"."ServiceRecordId"
                )
                WHERE EXISTS (
                    SELECT 1
                    FROM "ServiceRecords"
                    WHERE "ServiceRecords"."Id" = "CostYields"."ServiceRecordId"
                );
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ServiceDate",
                table: "CostYields");
        }
    }
}
