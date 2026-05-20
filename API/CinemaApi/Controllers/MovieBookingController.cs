using CinamaDataAccessLayer.Data;
using CinamaDataAccessLayer.Models;
using CinemaBusinessLayer;
using CinemaBusinessLayer.Services;
using Hangfire;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Utility;
using static clsSeatData;

namespace CinemaApi.Controllers
{
    [Route("api/MovieBooking")]
    [ApiController]
    public class MovieBookingController : ControllerBase
    {
        private readonly clsMovieBooking _movieBookingBusiness;
        private readonly UserManager<Customer> _customerBusiness;
        private readonly IEmailSender _emailSender;

        public MovieBookingController(clsMovieBooking movieBookingBusiness, UserManager<Customer>
            customerBusiness, IEmailSender emailSender)
        {
            this._movieBookingBusiness = movieBookingBusiness;
            this._customerBusiness = customerBusiness;
            this._emailSender = emailSender;
        }

        [HttpPost("InitBooking")]
        [Authorize(Roles = "Customer")]

        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        async public Task<ActionResult<MovieBookingDTO>> InitBooking([FromBody] short ShowTimeID)
        {
            int? CustomerID = CustomerService.GetCustomerID(User);
            if (CustomerID == null) return Unauthorized();

            var Result = await _movieBookingBusiness.InitBooking(CustomerID.Value, ShowTimeID);
            if (Result.Result.Succeeded)
            {
                BackgroundJob.Schedule<clsMovieBooking>(x => x.TimeoutPendingBooking(Result.movieBooking.Id)
                , TimeSpan.FromMinutes(10));
                return CreatedAtRoute("GetBookingByID"
                    , new { ID = Result.movieBooking.Id }, Result.movieBooking);
            }
            else return BadRequest(Result.Result.Errors.Select(e => e.Description).FirstOrDefault());
        }


        [HttpGet("GetBookingByID/{ID}", Name = "GetBookingByID")]

        [Authorize(Roles = "Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        async public Task<ActionResult<MovieBookingDTO>> GetBookingByID(long ID, [FromServices]
        IAuthorizationService authorizationService)
        {
            var authResult = await authorizationService.AuthorizeAsync
                (User, ID, "MovieBookingOwnedByCustomer");
            if (!authResult.Succeeded) return Forbid();
            var Booking = await _movieBookingBusiness.GetBookingByID(ID);
            if (Booking == null)
                return NotFound("Can't find booking");


            else return Ok(Booking);
        }

        public class AddSeatToBookingRequest
        {
            public long BookingID { get; set; }
            public short SeatID { get; set; }
        }
        [HttpPost("AddSeatToBooking")]
        [Authorize(Roles = "Customer")]

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]

        async public Task<ActionResult> AddSeatToBooking(AddSeatToBookingRequest request, [FromServices]
        IAuthorizationService authorizationService)
        {

            var authResult = await authorizationService.AuthorizeAsync
                (User, request.BookingID, "MovieBookingOwnedByCustomer");
            if (!authResult.Succeeded) return Forbid();
            int? CustomerID = CustomerService.GetCustomerID(User);
            if (CustomerID == null)
                return Unauthorized();

            var Result = await _movieBookingBusiness.AddSeatToBooking(
                CustomerID.Value, request.BookingID, request.SeatID);
            if (Result.Succeeded) return Ok();
            else return BadRequest(Result.Errors.Select(e => e.Description).FirstOrDefault());
        }


        [HttpGet("ListShowTimeSeats/{ShowTimeID}")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]

        async public Task<ActionResult<List<ShowTimeSeatDTO>>> ListShowTimeSeats(long ShowTimeID)
        {
            var Seats = await _movieBookingBusiness.ListShowTimeSeats(ShowTimeID);
            if (Seats.Result.Succeeded)
                return Ok(Seats.Seats);
            else
                return BadRequest(Seats.Result.Errors.Select(e => e.Description).FirstOrDefault());
        }

        [HttpGet("SendBookingConfirmationEmail/{BookingID}")]
        [Authorize(Roles = "Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]

        async public Task<ActionResult> SendBookingConfirmationEmail(long BookingID, [FromServices]
        IAuthorizationService authorizationService)
        {
            var authResult = await authorizationService.AuthorizeAsync
                        (User, BookingID, "MovieBookingOwnedByCustomer");
            if (!authResult.Succeeded) return Forbid();

            int? CustomerID = CustomerService.GetCustomerID(User);
            if (CustomerID == null) return Unauthorized();

            var customer = await _customerBusiness.FindByIdAsync(CustomerID.Value.ToString());
            if (customer == null) return Unauthorized();

            var Token = await _movieBookingBusiness.
                GenerateBookingConfirmationToken(BookingID);
            if (Token == null) return BadRequest("Can't generate link");

            var Movie = await _movieBookingBusiness.GetMovieByBookingID(BookingID);
            if (Movie == null) return BadRequest("Can't find movie");

            var Cost = await _movieBookingBusiness.GetBookingCost(BookingID);


            string Message = $"Movie: {Movie.Name}\n";
            Message += $"Cost = {Cost.Cost.Cost}\n";
            if (Cost.Cost.DiscountPercentage != null && Cost.Cost.DiscountPercentage != 0)
            {
                Message += $"Discount: {(int)(Cost.Cost.DiscountPercentage * 100)}%\n";
            }

            var Seats = await _movieBookingBusiness.ListBookingSeats(BookingID);
            Message += $"Seats: {string.Join(",", Seats.Select(s => $"{s.SeatRow}{s.SeatNumber}"))}\n";

            Message += $"if you want to confirm the booking please copy this token to the application: {Token}";



            BackgroundJob.Enqueue(() => _emailSender.SendEmailAsync(customer.Email,
                "Confirm movie booking", Message));


            return Ok("token send to your email");

        }


        public class ConfirmBookingRequestDTO
        {
            public string Token { get; set; }
            public long BookingID { get; set; }
        }
        [HttpPost("CreatePayment")]
        [Authorize(Roles = "Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        async public Task<ActionResult<PaymentOrder>> CreatePayment(ConfirmBookingRequestDTO request,
            [FromServices]
        IAuthorizationService authorizationService)
        {
            var authResult = await authorizationService.AuthorizeAsync
    (User, request.BookingID, "MovieBookingOwnedByCustomer");
            if (!authResult.Succeeded) return Forbid();

            var Result = await _movieBookingBusiness.CreatePayment(request.BookingID, request.Token);


            if (Result != null)
            {
                return Ok(Result);
            }
            else
            {
                return BadRequest("Can't create payment");
            }
        }


        [HttpPut("CapturePayment/{BookingID}")]
        [Authorize(Roles = "Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        async public Task<ActionResult> CapturePayment(long BookingID, [FromServices]
        IAuthorizationService authorizationService)
        {
            var authResult = await authorizationService.AuthorizeAsync
                    (User, BookingID, "MovieBookingOwnedByCustomer");
            if (!authResult.Succeeded) return Forbid();
            var Result = await _movieBookingBusiness.CapturePayment(BookingID);
            if (Result != null && Result.Succeeded)
            {
                return Ok();
            }
            else
            {
                var Error = Result.Errors.FirstOrDefault(e => e.Code == "404");
                if (Error != null) return NotFound(Error.Description);


                return BadRequest(Result.Errors.Select(e => e.Description).FirstOrDefault());
            }
        }

        [HttpGet("GetBookingCost/{BookingID}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        [Authorize(Roles = "Customer")]
        public async Task<ActionResult<MovieBookingCost>> GetBookingCost(long BookingID, [FromServices]
        IAuthorizationService authorizationService)
        {

            var authResult = await authorizationService.AuthorizeAsync
    (User, BookingID, "MovieBookingOwnedByCustomer");
            if (!authResult.Succeeded) return Forbid();
            var Result = await _movieBookingBusiness.GetBookingCost(BookingID);
            if (Result.Result.Succeeded)
                return Ok(Result.Cost);
            else
            {
                var Error = Result.Result.Errors.FirstOrDefault(e => e.Code == "404");
                if (Error != null) return NotFound(Error.Description);


                return BadRequest(Result.Result.Errors.Select(e => e.Description).FirstOrDefault());

            }
        }



        [HttpDelete("RemoveSeatFromBooking/{BookingID}/{SeatID}")]
        [Authorize(Roles = "Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult> RemoveSeatFromBooking(long BookingID, short SeatID,
            [FromServices]
        IAuthorizationService authorizationService)
        {
            var authResult = await authorizationService.AuthorizeAsync
    (User, BookingID, "MovieBookingOwnedByCustomer");
            if (!authResult.Succeeded) return Forbid();

            var Result = await _movieBookingBusiness.RemoveSeatFromBooking(BookingID, SeatID);
            if (Result.Succeeded) return Ok("Seat removed successfully");

            else
            {
                if (Result.Errors.Any(e => e.Code == "403"))
                    return Unauthorized();
                else return BadRequest(Result.Errors.Select(e => e.Description).FirstOrDefault());
            }

        }


        public class CancelBookingRequestDTO
        {
            public long BookingID { get; set; }
            public bool FullRefund { get; set; } = false;
            public string Token { get; set; } = "";
        }

        [HttpPut("CancelBooking")]
        [Authorize(Roles = "Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]

        public async Task<ActionResult> CancelBooking([FromBody] CancelBookingRequestDTO Request
            , [FromServices]
        IAuthorizationService authorizationService)
        {

            var authResult = await authorizationService.AuthorizeAsync
    (User, Request.BookingID, "MovieBookingOwnedByCustomer");
            if (!authResult.Succeeded) return Forbid();
            var Result = await _movieBookingBusiness.CancelBooking(Request.BookingID,
                Request.Token, Request.FullRefund);
            if (Result.Succeeded) return Ok("Booking canceled successfully");

            else
            {
                if (Result.Errors.Any(e => e.Code == "403"))
                    return Unauthorized();
                else return BadRequest(Result.Errors.Select(e => e.Description).FirstOrDefault());
            }
        }

        [HttpGet("GetCancellationBookingToken/{BookingID}")]
        [Authorize(Roles = "Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult> GetCancellationBookingToken(long BookingID, [FromServices]
        IAuthorizationService authorizationService, bool FullRefund = false)
        {

            var authResult = await authorizationService.AuthorizeAsync
                (User, BookingID, "MovieBookingOwnedByCustomer");
            if (!authResult.Succeeded) return Forbid();

            var Booking = await
               _movieBookingBusiness.GetFullMovieBookingByID(BookingID);
            if (Booking == null || (Booking.Booking.Status != MovieBooking.enStatus.Completed &&
                Booking.Booking.Status != MovieBooking.enStatus.Stopped))
                return BadRequest("Can't cancel booking");
            if (DateTime.Now > Booking.Start)
                return BadRequest("movie started , you can't cancel");

            int? CustomerID = CustomerService.GetCustomerID(User);
            if (CustomerID == null) return Unauthorized();
            Customer customer = await
                _customerBusiness.FindByIdAsync(CustomerID.Value.ToString());
            string Token = await
                 _movieBookingBusiness.GenerateCancelToken(BookingID);



            var RefundValue = await _movieBookingBusiness.GetRefundValueIfCancelBooking
                (BookingID, FullRefund);

            if (customer == null || string.IsNullOrEmpty(Token) || Booking == null)
                return BadRequest("Can't generate token!");



            string Message = $"Movie: {Booking.Movie.Name}\nSeats: {string.Join(",", Booking.Booking.Seats.Select(s => $"{s.SeatRow}{s.SeatNumber}"))}\n";
            Message += $"{Booking.Start.Date.ToString("yyyy-MM-dd")} From {Booking.Start.ToString("hh:mm tt")} To {Booking.End.ToString("hh:mm tt")} \n";
            Message += $"Paid: {Booking.Booking.Cost}\nRefund: {RefundValue}\n";
            Message += $"If you sure you want to cancel this booking enter this token to the application:\n";
            Message += Token;


            BackgroundJob.Enqueue(() => _emailSender.SendEmailAsync(customer.Email, "Confirm booking cancellation",
                Message));
            return Ok("Cancellation token sended to your email");






        }


        [HttpGet("ListCustoemrMovieBooking")]
        [Authorize(Roles = "Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<List<FullMovieBookingDTO>>>
            ListCustomerMovieBooking()
        {
            int? CustomerID = CustomerService.GetCustomerID(User);
            if (CustomerID == null) return Unauthorized();
            var Result = await _movieBookingBusiness.ListMovieBooking(CustomerID.Value);
            if (Result == null) return BadRequest("Can't list customer bookings");
            else return Ok(Result);
        }


        [HttpGet("GetRefundValueIfCancelBooking/{BookingID}/{FullRefund}")]
        [Authorize(Roles = "Customer")]

        public async Task<ActionResult<float?>>
            GetRefundValueIfCancelBooking(long BookingID, bool FullRefund, [FromServices]
        IAuthorizationService authorizationService)
        {
            var authResult = await authorizationService.AuthorizeAsync
    (User, BookingID, "MovieBookingOwnedByCustomer");
            if (!authResult.Succeeded) return Forbid();
            var Result = await _movieBookingBusiness.GetRefundValueIfCancelBooking
                (BookingID, FullRefund);
            if (Result != null) return Ok(Result);
            else return BadRequest("Can't get refund value");

        }

        [HttpGet("GetTicketsReport")]
        [Authorize(Roles = "Admin,Staff")]
        [Authorize(Policy = "IsActive")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        public async Task<ActionResult<ListContainer<TicketReportDTO>>> GetTicketReport(DateTime DateFrom, DateTime DateTo,
            string MovieName = null, short Page = 1)
        {
            var Result = await _movieBookingBusiness.GetTicketReport(DateFrom, DateTo, MovieName, Page);
            if (Result == null) return BadRequest("Can't get ticket report");

            if (Result.Results.Count == 0) return NoContent();
            else return Ok(Result);
        }

        [HttpGet("GetTicketsReportByPart")]
        [Authorize(Roles = "Admin,Staff")]
        [Authorize(Policy = "IsActive")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ListContainer<TicketReportDTO>>> GetTicketReport(clsMovieBookingData.enDatePart DatePart
             = clsMovieBookingData.enDatePart.Day,
            string MovieName = null, short Page = 1)
        {
            DateTime DateFrom = new DateTime();
            switch (DatePart)
            {
                case clsMovieBookingData.enDatePart.Day:
                    DateFrom = DateTime.Now.Date;
                    break;
                case clsMovieBookingData.enDatePart.Week:
                    byte DayOfWeek = ((byte)DateTime.Now.DayOfWeek);
                    DateFrom = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day - ((DayOfWeek == 6) ? 0 : DayOfWeek + 1));
                    break;
                case clsMovieBookingData.enDatePart.Month:
                    DateFrom = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                    break;
                case clsMovieBookingData.enDatePart.Year:
                    DateFrom = new DateTime(DateTime.Now.Year, 1, 1);
                    break;

            }
            var Result = await _movieBookingBusiness.GetTicketReport(DateFrom, DateTime.Now, MovieName, Page);
            if (Result == null) return BadRequest("Can't get ticket report");

            if (Result.Results.Count == 0) return NoContent();
            else return Ok(Result);
        }

        [HttpGet("GetCinemaReport")]
        [Authorize(Roles = "Admin,Staff")]
        [Authorize(Policy = "IsActive")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ReportDTO>> GetCinemaReport()
        {
            var Result = await _movieBookingBusiness.GetCinemaReport();
            if (Result == null) return BadRequest();
            else return Ok(Result);
        }

        public class InitMovedBookingReqeust
        {
            public long PrevBookingID { get; set; }
            public long ShowTimeID { get; set; } = -1;
        }
        [HttpPost("InitMovedBooking")]
        [Authorize(Roles = "Customer")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]


        public async Task<ActionResult<MovieBookingDTO>> InitBooking
            ([FromBody] InitMovedBookingReqeust reqeust
            , [FromServices]
        IAuthorizationService authorizationService)
        {
            var authResult = await authorizationService.AuthorizeAsync
                (User, reqeust.PrevBookingID, "MovieBookingOwnedByCustomer");
            if (!authResult.Succeeded) return Forbid();

            var Result = await _movieBookingBusiness.InitMovedBooking(reqeust.PrevBookingID, reqeust.ShowTimeID);
            if (Result.Result.Succeeded)
            {
                BackgroundJob.Schedule<clsMovieBooking>(b => b.TimeoutPendingBooking(Result.Booking.Id)
                , TimeSpan.FromMinutes(10));
                 return CreatedAtRoute("GetBookingByID"
                    , new { ID = Result.Booking.Id }, Result.Booking);

            }
            else return BadRequest(Result.Result.Errors.FirstOrDefault()?.Description);


        }

        [HttpGet("ListBookingSeats/{BookingID}")]
        [Authorize(Roles = "Customer")]


        public async Task<ActionResult<List<SeatDTO>>> ListBookingSeats(long BookingID
            , [FromServices]
        IAuthorizationService authorizationService)
        {
            var authResult = await authorizationService.AuthorizeAsync
                (User, BookingID, "MovieBookingOwnedByCustomer");
            if (!authResult.Succeeded) return Forbid();
            var Result = await _movieBookingBusiness.ListBookingSeats(BookingID);
            if (Result != null) return Ok(Result);
            else return BadRequest("Can't list seats");

        }


    }




}

