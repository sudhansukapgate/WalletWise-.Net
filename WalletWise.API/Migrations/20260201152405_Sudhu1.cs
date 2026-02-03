using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WalletWise.API.Migrations
{
    
    public partial class Sudhu1 : Migration
    {
        
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UserOnboardingStatuses_UserId",
                table: "UserOnboardingStatuses");

            migrationBuilder.DropColumn(
                name: "InvestmentSelected",
                table: "UserOnboardingStatuses");

            migrationBuilder.AlterColumn<int>(
                name: "SelectedInvestmentType",
                table: "UserOnboardingStatuses",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserOnboardingStatuses_UserId",
                table: "UserOnboardingStatuses",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UserOnboardingStatuses_UserId",
                table: "UserOnboardingStatuses");

            migrationBuilder.AlterColumn<int>(
                name: "SelectedInvestmentType",
                table: "UserOnboardingStatuses",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<bool>(
                name: "InvestmentSelected",
                table: "UserOnboardingStatuses",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_UserOnboardingStatuses_UserId",
                table: "UserOnboardingStatuses",
                column: "UserId",
                unique: true);
        }
    }
}
