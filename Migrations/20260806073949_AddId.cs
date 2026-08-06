using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PaginationSolution.Migrations
{
    /// <inheritdoc />
    public partial class AddId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
    IF EXISTS (
        SELECT 1 FROM sys.key_constraints 
        WHERE parent_object_id = OBJECT_ID('dbo.TaxiTrips') 
          AND name = 'PK_TaxiTrips'
    )
    BEGIN
        ALTER TABLE [dbo].[TaxiTrips] DROP CONSTRAINT [PK_TaxiTrips];
    END
");
            migrationBuilder.AlterColumn<string>(
                name: "Medallion",
                schema: "dbo",
                table: "TaxiTrips",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddColumn<int>(
                name: "Id",
                schema: "dbo",
                table: "TaxiTrips",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TaxiTrips",
                schema: "dbo",
                table: "TaxiTrips",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_TaxiTrips",
                schema: "dbo",
                table: "TaxiTrips");

            migrationBuilder.DropColumn(
                name: "Id",
                schema: "dbo",
                table: "TaxiTrips");

            migrationBuilder.AlterColumn<string>(
                name: "Medallion",
                schema: "dbo",
                table: "TaxiTrips",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TaxiTrips",
                schema: "dbo",
                table: "TaxiTrips",
                column: "Medallion");
        }
    }
}
