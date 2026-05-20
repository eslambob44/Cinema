using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CinamaDataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class Addpaymenttable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Payments",
                columns: table => new
                {
                    OrderID = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PaymentGateway = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    BookingID = table.Column<long>(type: "bigint", nullable: false),
                    CheckoutID = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Amount = table.Column<double>(type: "float", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => new { x.OrderID, x.PaymentGateway });
                    table.ForeignKey(
                        name: "FK_Payments_MovieBookings_BookingID",
                        column: x => x.BookingID,
                        principalTable: "MovieBookings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Payments_BookingID",
                table: "Payments",
                column: "BookingID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Payments_CheckoutID",
                table: "Payments",
                column: "CheckoutID",
                unique: true,
                filter: "[CheckoutID] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Payments");
        }
    }
}
