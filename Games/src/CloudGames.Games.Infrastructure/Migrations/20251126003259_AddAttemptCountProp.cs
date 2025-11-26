using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CloudGames.Games.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAttemptCountProp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AttemptCount",
                table: "OutboxMessages",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AttemptCount",
                table: "OutboxMessages");
        }
    }
}
