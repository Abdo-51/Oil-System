using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Oil_System.Migrations
{
    /// <inheritdoc />
    public partial class AddOilPacketImage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImageFileName",
                table: "OilPackets",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ThumbnailFileName",
                table: "OilPackets",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageFileName",
                table: "OilPackets");

            migrationBuilder.DropColumn(
                name: "ThumbnailFileName",
                table: "OilPackets");
        }
    }
}
