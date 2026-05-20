using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CinamaDataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class AddBookingRefundTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MovieBookingRefunds",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookingId = table.Column<long>(type: "bigint", nullable: false),
                    Refund = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovieBookingRefunds", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MovieBookingRefunds_MovieBookings_BookingId",
                        column: x => x.BookingId,
                        principalTable: "MovieBookings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MovieBookingRefunds_BookingId",
                table: "MovieBookingRefunds",
                column: "BookingId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MovieBookingRefunds");
        }
    }
}
