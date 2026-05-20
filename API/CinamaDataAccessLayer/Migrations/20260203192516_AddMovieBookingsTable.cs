using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CinamaDataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class AddMovieBookingsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MovieBookings",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerID = table.Column<int>(type: "int", nullable: false),
                    ShowTimeID = table.Column<long>(type: "bigint", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    BookingDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GetDate()"),
                    Cost = table.Column<double>(type: "float", nullable: true),
                    DiscountID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovieBookings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MovieBookings_Customers_CustomerID",
                        column: x => x.CustomerID,
                        principalTable: "Customers",
                        principalColumn: "CustomerID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MovieBookings_ShowTimes_ShowTimeID",
                        column: x => x.ShowTimeID,
                        principalTable: "ShowTimes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MovieBookingSeats",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MovieBookingID = table.Column<long>(type: "bigint", nullable: false),
                    SeatID = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovieBookingSeats", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MovieBookingSeats_MovieBookings_MovieBookingID",
                        column: x => x.MovieBookingID,
                        principalTable: "MovieBookings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MovieBookingSeats_Seats_SeatID",
                        column: x => x.SeatID,
                        principalTable: "Seats",
                        principalColumn: "SeatID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MovieBookings_CustomerID",
                table: "MovieBookings",
                column: "CustomerID");

            migrationBuilder.CreateIndex(
                name: "IX_MovieBookings_ShowTimeID",
                table: "MovieBookings",
                column: "ShowTimeID");

            migrationBuilder.CreateIndex(
                name: "IX_MovieBookingSeats_MovieBookingID",
                table: "MovieBookingSeats",
                column: "MovieBookingID");

            migrationBuilder.CreateIndex(
                name: "IX_MovieBookingSeats_SeatID_MovieBookingID",
                table: "MovieBookingSeats",
                columns: new[] { "SeatID", "MovieBookingID" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MovieBookingSeats");

            migrationBuilder.DropTable(
                name: "MovieBookings");
        }
    }
}
