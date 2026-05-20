using CinamaDataAccessLayer.Models;
using CinemaBusinessLayer;
using Hangfire;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using static clsSeatData;

namespace CinemaApi.Controllers
{
    [Route("api/Seat")]
    [ApiController]
    public class SeatController : ControllerBase
    {
        private readonly IEmailSender _emailSender;

        public SeatController(IEmailSender emailSender )
        {
            this._emailSender = emailSender;

        }

        [HttpGet("GetSeatByID/{SeatID}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public ActionResult<SeatDTO> GetSeatByID(short SeatID)
        {
            clsSeat Seat = clsSeat.Find(SeatID);
            if (Seat == null) return NotFound("Cannot find seat");
            else return Ok(Seat.DTO);

        }


        [HttpGet("GetSeatByName/{SeatName}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public ActionResult<SeatDTO> GetSeatByID(string  SeatName)
        {
            clsSeat Seat = clsSeat.Find(SeatName);
            if (Seat == null) return NotFound("Cannot find seat");
            else return Ok(Seat.DTO);
        }


        [HttpGet("ListSeats")]
        [ProducesResponseType(StatusCodes.Status200OK)]

        public ActionResult<List<SeatDTO>> ListSeats()
        {
            return Ok(clsSeat.List());

        }


        [Authorize(Roles ="Admin,Staff")]
        [Authorize(Policy ="IsActive")]
        [HttpPut ("UpdateSeatType/{SeatID}/{SeatType}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]


        public ActionResult UpdateSeatType(short SeatID , byte SeatType)
        {
            bool IsUpdated = clsSeat.UpdateSeatType(SeatID, SeatType);
            if (IsUpdated) return Ok();
            else
            {
                if (clsSeat.Find(SeatID) != null) return BadRequest("Cannot update seat");
                else return NotFound("Cannot find seat");
            }
        }

        [Authorize(Roles = "Admin,Staff")]
        [Authorize(Policy = "IsActive")]
        [HttpPut("UpdateSeatAvailability/{SeatID}/{IsLocked}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]


        public ActionResult UpdateSeatAvailability(short SeatID, byte IsLocked)
        {

            bool IsUpdated = clsSeat.UpdateSeatAvailability(SeatID, (clsSeat.enIsLocked)IsLocked);
            if (IsUpdated) return Ok();
            else
            {
                if (clsSeat.Find(SeatID) != null) return BadRequest("Cannot update seat");
                else return NotFound("Cannot find seat");
            }
        }

        public class UrgentSeatLockRequest
        {
            public short SeatID;
            public DateTime DateFrom;
            public DateTime DateTo;
        }

        [HttpPut("UrgentSeatLock")]
        [Authorize(Roles ="Admin")]
        [Authorize(Policy ="IsActive")]

        async public Task<ActionResult> UrgentSeatLock(UrgentSeatLockRequest request)
        {
            var Result = await clsSeat.UrgentLock(request.SeatID, request.DateFrom, request.DateTo);
            if (Result == null)
                return BadRequest("Can't get bookings that will be stopped");
            foreach(var Booking in Result)
            {
                string Message = $"For movie: {Booking.MovieName}\n";
                 Message += $"The seat you've booked currently in maintenance\n";
                Message += $"So unfortunately we'd to close this booking for now\n";
                Message += $"You can either move the booking to another seats or another time or refund the booking\n";
                Message += $"Enter the application -> profile -> MyBookings to do the action";

                 BackgroundJob.Enqueue(() => _emailSender.SendEmailAsync(Booking.Email, "Seat in maintenance", Message));
                BackgroundJob.Schedule<clsMovieBooking>((b) => b.RefundStoppedBooking(Booking.ID)
                , Booking.Start.Subtract(DateTime.Now));
            }

            string AdminEmail = User.FindFirstValue(ClaimTypes.Email);
            if(!string .IsNullOrEmpty(AdminEmail))
            {
                BackgroundJob.Schedule<IEmailSender>((emailsender) =>
                emailsender.SendEmailAsync(AdminEmail, "Seat is unlocked", $"Seat {request.SeatID} is unlocked")
                , request.DateTo-DateTime.Now);
                BackgroundJob.Schedule
                    ( ()=> clsSeat.UpdateSeatAvailability(request.SeatID, clsSeat.enIsLocked.Available),
                    request.DateTo - DateTime.Now);
            }




            return Ok("Seat locked successfully , and emails send to anyone who booked this seat");
        }


    }
}
