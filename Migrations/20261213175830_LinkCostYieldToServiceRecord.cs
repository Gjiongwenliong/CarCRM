using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarCRM.Migrations
{
    /// <inheritdoc />
    public partial class LinkCostYieldToServiceRecord : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_CostYields_ServiceRecordId",
                table: "CostYields",
                column: "ServiceRecordId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_CostYields_ServiceRecords_ServiceRecordId",
                table: "CostYields",
                column: "ServiceRecordId",
                principalTable: "ServiceRecords",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CostYields_ServiceRecords_ServiceRecordId",
                table: "CostYields");

            migrationBuilder.DropIndex(
                name: "IX_CostYields_ServiceRecordId",
                table: "CostYields");
        }
    }
}
