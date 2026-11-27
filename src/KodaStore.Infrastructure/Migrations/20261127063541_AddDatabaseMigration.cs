using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KodaStore.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDatabaseMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ExpiredAtUtc",
                schema: "dbo",
                table: "RefreshTokens",
                newName: "ExpiresAtUtc");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ExpiresAtUtc",
                schema: "dbo",
                table: "RefreshTokens",
                newName: "ExpiredAtUtc");
        }
    }
}
