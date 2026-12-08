using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Clinica.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class TenantIsolation_GlobalFilters_CompositeIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Payments_Ref",
                table: "Payments");

            migrationBuilder.DropIndex(
                name: "IX_Orders_Ref",
                table: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_Offers_ClinicId",
                table: "Offers");

            migrationBuilder.DropIndex(
                name: "IX_Offers_Code",
                table: "Offers");

            migrationBuilder.DropIndex(
                name: "IX_Employees_ClinicId",
                table: "Employees");

            migrationBuilder.DropIndex(
                name: "IX_Employees_Email",
                table: "Employees");

            migrationBuilder.DropIndex(
                name: "IX_Bookings_Ref",
                table: "Bookings");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_ClinicId_Ref",
                table: "Payments",
                columns: new[] { "ClinicId", "Ref" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Orders_ClinicId_Ref",
                table: "Orders",
                columns: new[] { "ClinicId", "Ref" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Offers_ClinicId_Code",
                table: "Offers",
                columns: new[] { "ClinicId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Employees_ClinicId_Email",
                table: "Employees",
                columns: new[] { "ClinicId", "Email" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_ClinicId_Ref",
                table: "Bookings",
                columns: new[] { "ClinicId", "Ref" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Payments_ClinicId_Ref",
                table: "Payments");

            migrationBuilder.DropIndex(
                name: "IX_Orders_ClinicId_Ref",
                table: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_Offers_ClinicId_Code",
                table: "Offers");

            migrationBuilder.DropIndex(
                name: "IX_Employees_ClinicId_Email",
                table: "Employees");

            migrationBuilder.DropIndex(
                name: "IX_Bookings_ClinicId_Ref",
                table: "Bookings");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_Ref",
                table: "Payments",
                column: "Ref",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Orders_Ref",
                table: "Orders",
                column: "Ref",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Offers_ClinicId",
                table: "Offers",
                column: "ClinicId");

            migrationBuilder.CreateIndex(
                name: "IX_Offers_Code",
                table: "Offers",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Employees_ClinicId",
                table: "Employees",
                column: "ClinicId");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_Email",
                table: "Employees",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_Ref",
                table: "Bookings",
                column: "Ref",
                unique: true);
        }
    }
}
