using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NedSwiss.Migrations
{
    /// <inheritdoc />
    public partial class AddRecommendedIndexes_V1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameIndex(
                name: "IX_Employees_ApplicationUserId",
                table: "Employees",
                newName: "IX_Employee_ApplicationUserId");

            migrationBuilder.AlterColumn<string>(
                name: "TaskStatus",
                table: "Task",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Responsible",
                table: "Task",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Priority",
                table: "Task",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "ClientName",
                table: "Revenues",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "SupplierName",
                table: "Expenses",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Employees",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Clients",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Date",
                table: "CashFlow",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Task_Deadline",
                table: "Task",
                column: "Deadline");

            migrationBuilder.CreateIndex(
                name: "IX_Task_DoneAt_NotNull",
                table: "Task",
                column: "DoneAt",
                filter: "[DoneAt] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Task_Priority",
                table: "Task",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_Task_Responsible",
                table: "Task",
                column: "Responsible");

            migrationBuilder.CreateIndex(
                name: "IX_Task_Responsible_Deadline",
                table: "Task",
                columns: new[] { "Responsible", "Deadline" });

            migrationBuilder.CreateIndex(
                name: "IX_Task_Status",
                table: "Task",
                column: "TaskStatus");

            migrationBuilder.CreateIndex(
                name: "IX_Task_Status_Deadline",
                table: "Task",
                columns: new[] { "TaskStatus", "Deadline" });

            migrationBuilder.CreateIndex(
                name: "IX_Revenue_ClientName",
                table: "Revenues",
                column: "ClientName");

            migrationBuilder.CreateIndex(
                name: "IX_Revenue_Date",
                table: "Revenues",
                column: "Date");

            migrationBuilder.CreateIndex(
                name: "IX_Revenue_PaymentMethod_Date",
                table: "Revenues",
                columns: new[] { "PaymentMethod", "Date" });

            migrationBuilder.CreateIndex(
                name: "IX_Revenue_Status_Date",
                table: "Revenues",
                columns: new[] { "Status", "Date" });

            migrationBuilder.CreateIndex(
                name: "IX_Expense_Date",
                table: "Expenses",
                column: "Date");

            migrationBuilder.CreateIndex(
                name: "IX_Expense_PaymentMethod_Date",
                table: "Expenses",
                columns: new[] { "PaymentMethod", "Date" });

            migrationBuilder.CreateIndex(
                name: "IX_Expense_Status_Date",
                table: "Expenses",
                columns: new[] { "Status", "Date" });

            migrationBuilder.CreateIndex(
                name: "IX_Expense_SupplierName",
                table: "Expenses",
                column: "SupplierName");

            migrationBuilder.CreateIndex(
                name: "IX_Employee_CreatedAt",
                table: "Employees",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Employee_IsActive_Name",
                table: "Employees",
                columns: new[] { "IsActive", "Name" });

            migrationBuilder.CreateIndex(
                name: "IX_Employee_Name",
                table: "Employees",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_Client_Category",
                table: "Clients",
                column: "Category");

            migrationBuilder.CreateIndex(
                name: "IX_Client_Category_Name",
                table: "Clients",
                columns: new[] { "Category", "Name" });

            migrationBuilder.CreateIndex(
                name: "IX_Client_CreatedAt",
                table: "Clients",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Client_Name",
                table: "Clients",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_CashFlow_Date",
                table: "CashFlow",
                column: "Date");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Task_Deadline",
                table: "Task");

            migrationBuilder.DropIndex(
                name: "IX_Task_DoneAt_NotNull",
                table: "Task");

            migrationBuilder.DropIndex(
                name: "IX_Task_Priority",
                table: "Task");

            migrationBuilder.DropIndex(
                name: "IX_Task_Responsible",
                table: "Task");

            migrationBuilder.DropIndex(
                name: "IX_Task_Responsible_Deadline",
                table: "Task");

            migrationBuilder.DropIndex(
                name: "IX_Task_Status",
                table: "Task");

            migrationBuilder.DropIndex(
                name: "IX_Task_Status_Deadline",
                table: "Task");

            migrationBuilder.DropIndex(
                name: "IX_Revenue_ClientName",
                table: "Revenues");

            migrationBuilder.DropIndex(
                name: "IX_Revenue_Date",
                table: "Revenues");

            migrationBuilder.DropIndex(
                name: "IX_Revenue_PaymentMethod_Date",
                table: "Revenues");

            migrationBuilder.DropIndex(
                name: "IX_Revenue_Status_Date",
                table: "Revenues");

            migrationBuilder.DropIndex(
                name: "IX_Expense_Date",
                table: "Expenses");

            migrationBuilder.DropIndex(
                name: "IX_Expense_PaymentMethod_Date",
                table: "Expenses");

            migrationBuilder.DropIndex(
                name: "IX_Expense_Status_Date",
                table: "Expenses");

            migrationBuilder.DropIndex(
                name: "IX_Expense_SupplierName",
                table: "Expenses");

            migrationBuilder.DropIndex(
                name: "IX_Employee_CreatedAt",
                table: "Employees");

            migrationBuilder.DropIndex(
                name: "IX_Employee_IsActive_Name",
                table: "Employees");

            migrationBuilder.DropIndex(
                name: "IX_Employee_Name",
                table: "Employees");

            migrationBuilder.DropIndex(
                name: "IX_Client_Category",
                table: "Clients");

            migrationBuilder.DropIndex(
                name: "IX_Client_Category_Name",
                table: "Clients");

            migrationBuilder.DropIndex(
                name: "IX_Client_CreatedAt",
                table: "Clients");

            migrationBuilder.DropIndex(
                name: "IX_Client_Name",
                table: "Clients");

            migrationBuilder.DropIndex(
                name: "IX_CashFlow_Date",
                table: "CashFlow");

            migrationBuilder.RenameIndex(
                name: "IX_Employee_ApplicationUserId",
                table: "Employees",
                newName: "IX_Employees_ApplicationUserId");

            migrationBuilder.AlterColumn<string>(
                name: "TaskStatus",
                table: "Task",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "Responsible",
                table: "Task",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "Priority",
                table: "Task",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "ClientName",
                table: "Revenues",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "SupplierName",
                table: "Expenses",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Employees",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Clients",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "Date",
                table: "CashFlow",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }
    }
}
