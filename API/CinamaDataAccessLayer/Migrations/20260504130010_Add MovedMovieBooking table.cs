using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CinamaDataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class AddMovedMovieBookingtable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MovedMovieBookings",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PrevBookingID = table.Column<long>(type: "bigint", nullable: false),
                    NewBookingID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovedMovieBookings", x => x.ID);
                    table.ForeignKey(
                        name: "FK_MovedMovieBookings_MovieBookings_NewBookingID",
                        column: x => x.NewBookingID,
                        principalTable: "MovieBookings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MovedMovieBookings_MovieBookings_PrevBookingID",
                        column: x => x.PrevBookingID,
                        principalTable: "MovieBookings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MovedMovieBookings_NewBookingID",
                table: "MovedMovieBookings",
                column: "NewBookingID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MovedMovieBookings_PrevBookingID",
                table: "MovedMovieBookings",
                column: "PrevBookingID",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MovedMovieBookings");
        }
    }
}
