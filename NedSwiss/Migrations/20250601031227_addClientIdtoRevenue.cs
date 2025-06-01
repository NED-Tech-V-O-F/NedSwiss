using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NedSwiss.Migrations
{
    /// <inheritdoc />
    public partial class addClientIdtoRevenue : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Revenue_ClientName",
                table: "Revenues");

            migrationBuilder.DropColumn(
                name: "ClientName",
                table: "Revenues");

            migrationBuilder.AddColumn<int>(
                name: "ClientId",
                table: "Revenues",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Revenue_ClientId",
                table: "Revenues",
                column: "ClientId");

            migrationBuilder.AddForeignKey(
                name: "FK_Revenues_Clients_ClientId",
                table: "Revenues",
                column: "ClientId",
                principalTable: "Clients",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Revenues_Clients_ClientId",
                table: "Revenues");

            migrationBuilder.DropIndex(
                name: "IX_Revenue_ClientId",
                table: "Revenues");

            migrationBuilder.DropColumn(
                name: "ClientId",
                table: "Revenues");

            migrationBuilder.AddColumn<string>(
                name: "ClientName",
                table: "Revenues",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Revenue_ClientName",
                table: "Revenues",
                column: "ClientName");
        }
    }
}
