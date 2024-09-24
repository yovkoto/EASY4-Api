using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Light.Easy.Migrations.Booking.Migrations
{
    /// <inheritdoc />
    public partial class ownershipStatusBookingInstallationSiteColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OwnershipStatus",
                schema: "booking",
                table: "InstallationSite",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OwnershipStatus",
                schema: "booking",
                table: "InstallationSite");
        }
    }
}
