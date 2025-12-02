using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChargeHubAPI.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddStatusFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsCarDetected",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "StatusIdentification",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "StatusPositionBool",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsCarDetected",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "StatusIdentification",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "StatusPositionBool",
                table: "Users");
        }
    }
}
