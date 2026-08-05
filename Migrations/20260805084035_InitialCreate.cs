using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PaginationSolution.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "dbo");

            migrationBuilder.CreateTable(
                name: "TaxiTrips",
                schema: "dbo",
                columns: table => new
                {
                    Medallion = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    HackLicense = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PickupDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DropoffDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TripTimeInSecs = table.Column<int>(type: "int", nullable: true),
                    TripDistance = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PickupLongitude = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PickupLatitude = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DropoffLongitude = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DropoffLatitude = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PaymentType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FareAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Surcharge = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MtaTax = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TipAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TollsAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaxiTrips", x => x.Medallion);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TaxiTrips",
                schema: "dbo");
        }
    }
}
