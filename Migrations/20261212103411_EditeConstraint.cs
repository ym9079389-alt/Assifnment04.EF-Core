using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Assifnment04.EF_Core.Migrations
{
    /// <inheritdoc />
    public partial class EditeConstraint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddCheckConstraint(
                name: "CK_Customers_Email",
                table: "Customers",
                sql: "[Email] LIKE '_%@_%._%' ");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Customers_PhoneNumber",
                table: "Customers",
                sql: "[PhoneNumber] LIKE '01_________'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Customers_Email",
                table: "Customers");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Customers_PhoneNumber",
                table: "Customers");
        }
    }
}
