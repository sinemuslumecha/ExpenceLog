using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExpenceLog.Migrations
{
    /// <inheritdoc />
    public partial class AddUserToExpense : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AppUserId1",
                table: "Expenses",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Expenses_AppUserId1",
                table: "Expenses",
                column: "AppUserId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Expenses_AspNetUsers_AppUserId1",
                table: "Expenses",
                column: "AppUserId1",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Expenses_AspNetUsers_AppUserId1",
                table: "Expenses");

            migrationBuilder.DropIndex(
                name: "IX_Expenses_AppUserId1",
                table: "Expenses");

            migrationBuilder.DropColumn(
                name: "AppUserId1",
                table: "Expenses");
        }
    }
}
